namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// One appointment's own page, at /calendar/10001: where its line on the calendar leads without script, and where the
/// side panel's Open full record goes. It shows the same fields as the panel.
/// </summary>
/// <remarks>
/// Its address also deletes the appointment, for this page and for the side panel, and brings it back for the toast's
/// Undo. Either goes on to the calendar, since a deleted appointment has no page: to the view the request's address
/// keeps, which may be a record's Calendar tab, or from this page to the appointment's month.
/// </remarks>
public sealed class DetailsModel : PageModel
{
    private const string DetailsPage = "./Details";

    private readonly IAppointmentService _appointments;

    /// <summary>
    /// Initializes a new instance of the <see cref="DetailsModel"/> class.
    /// </summary>
    /// <param name="appointments">Reads the appointment, deletes it and brings it back.</param>
    public DetailsModel(IAppointmentService appointments)
    {
        ArgumentNullException.ThrowIfNull(appointments);
        this._appointments = appointments;
    }

    /// <summary>
    /// Gets or sets the calendar's view a delete was sent from, which its Undo keeps too. This page sends none.
    /// </summary>
    [FromQuery]
    [BindProperty(SupportsGet = true)]
    public CalendarInput View { get; set; } = new CalendarInput();

    /// <summary>
    /// Gets the identifier from the route, and whether the heading takes the focus, for the page that says no
    /// appointment has it.
    /// </summary>
    public MissingRecord Missing { get; private set; } = new MissingRecord { Id = 0, HeadingFocused = false };

    /// <summary>
    /// Gets the appointment, or <see langword="null"/> when none has the identifier or it has been deleted.
    /// </summary>
    public AppointmentSingleResponse? Appointment { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, since HTMX moves
    /// the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the toast an edit, a move or a refused delete left, or <see langword="null"/>.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Builds the query string of the calendar with an appointment open in its side panel, in its own month.
    /// </summary>
    /// <param name="appointment">The appointment.</param>
    /// <returns>The query string's values.</returns>
    public static Dictionary<string, string> CalendarRouteValues(AppointmentSingleResponse appointment)
    {
        ArgumentNullException.ThrowIfNull(appointment);
        return CalendarQuery.Opening(appointment.Id, appointment.Period);
    }

    /// <summary>
    /// Shows the appointment the route names.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The page, with 404 Not Found when there is no such appointment.</returns>
    public async Task<IActionResult> OnGetAsync([FromRoute] long id, CancellationToken cancellationToken)
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        this.Toast = TempDataToasts.Take(this.TempData, IndexModel.CalendarTarget);
        this.Missing = new MissingRecord { Id = id, HeadingFocused = this.HeadingFocused };
        this.Appointment = await this._appointments
            .FindAsync(new AppointmentId(id), cancellationToken)
            .ConfigureAwait(false);
        if (this.Appointment is null)
        {
            this.Response.StatusCode = StatusCodes.Status404NotFound;
        }

        return this.Page();
    }

    /// <summary>
    /// Deletes the appointment at once, and leaves a toast with Undo. One that has changed since the page was shown is
    /// not deleted: the page or the panel that showed it comes back, with what it holds now.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="version">The version the page showed.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>Where to go next; 400 for a version number that cannot be one.</returns>
    public async Task<IActionResult> OnPostDeleteAsync(
        [FromRoute] long id,
        [FromForm] int version,
        CancellationToken cancellationToken)
    {
        if (version < 1)
        {
            return this.BadRequest();
        }

        AppointmentSingleResponse? appointment = await this._appointments
            .FindAsync(new AppointmentId(id), cancellationToken)
            .ConfigureAwait(false);
        if (appointment is null)
        {
            TempDataToasts.Leave(this.TempData, new Toast { Message = AppointmentMessages.AlreadyDeleted });
            return this.GoTo(CalendarPlaces.BackClosed(this.View));
        }

        AppointmentDeleteRequest request = new AppointmentDeleteRequest
        {
            Id = appointment.Id,
            Version = new VersionNumber(version),
            DeletedBy = SignedInUser.Of(this.User),
        };
        AppointmentOutcome outcome = await this._appointments
            .DeleteAsync(request, cancellationToken)
            .ConfigureAwait(false);
        bool isFromCalendar = this.View.Appointment is not null;
        string message = AppointmentMessages.Deleted(outcome, appointment.Title);
        if (outcome == AppointmentOutcome.Overtaken)
        {
            TempDataToasts.Leave(this.TempData, new Toast { Message = message, Tone = ToastTone.Danger });
            return isFromCalendar
                ? this.GoTo(CalendarPlaces.Back(this.View))
                : HtmxAnswers.NextPage(this, DetailsPage, new { id });
        }

        Dictionary<string, string> view = isFromCalendar
            ? CalendarQuery.KeepClosed(this.View)
            : CalendarQuery.InMonthOf(appointment.Period);
        Toast toast = new Toast
        {
            Message = message,
            UndoAction = outcome == AppointmentOutcome.Saved ? this.UndoAddress(id, view) : null,
            UndoTarget = IndexModel.CalendarTarget,
        };
        TempDataToasts.Leave(this.TempData, toast);
        return isFromCalendar
            ? this.GoTo(CalendarPlaces.BackClosed(this.View))
            : this.GoTo(CalendarPlaces.At(tab: null, view));
    }

    /// <summary>
    /// Brings a deleted appointment back, as the toast's Undo asks, and says when it is, with a link to it, since the
    /// calendar may leave it out.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The calendar, as it was when the appointment was deleted.</returns>
    public async Task<IActionResult> OnPostRestoreAsync([FromRoute] long id, CancellationToken cancellationToken)
    {
        AppointmentRestoreRequest request = new AppointmentRestoreRequest
        {
            Id = new AppointmentId(id),
            RestoredBy = SignedInUser.Of(this.User),
        };
        AppointmentOutcome outcome = await this._appointments
            .RestoreAsync(request, cancellationToken)
            .ConfigureAwait(false);
        AppointmentSingleResponse? appointment = await this._appointments
            .FindAsync(request.Id, cancellationToken)
            .ConfigureAwait(false);
        PageAddress? shown = appointment is null
            ? null
            : CalendarPlaces.Showing(
                this.View,
                appointment.Id,
                appointment.Period,
                appointment.Organization.Id,
                appointment.Contact?.Id);
        Toast toast = new Toast
        {
            Message = AppointmentMessages.Restored(outcome, appointment),
            Tone = appointment is null ? ToastTone.Danger : ToastTone.Neutral,
            LinkText = shown is null ? null : "Show it",
            LinkAddress = shown is null ? null : this.Url.Page(shown.Page, shown.Values),
        };
        TempDataToasts.Leave(this.TempData, toast);
        return this.GoTo(CalendarPlaces.BackClosed(this.View));
    }

    /// <summary>
    /// Goes on to a page.
    /// </summary>
    /// <param name="next">The page.</param>
    /// <returns>A redirect, or 204 with the request to load the page.</returns>
    private IActionResult GoTo(PageAddress next)
    {
        return HtmxAnswers.NextPage(this, next.Page, next.Values);
    }

    /// <summary>
    /// Writes the address the toast's Undo posts to, which keeps the view the calendar comes back in.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="view">The view's values.</param>
    /// <returns>The address.</returns>
    private string UndoAddress(long id, Dictionary<string, string> view)
    {
        Dictionary<string, string> values = new Dictionary<string, string>(view)
        {
            ["id"] = ListQuery.Number(id),
        };
        return this.Url.Page(DetailsPage, "Restore", values)
            ?? throw new InvalidOperationException("The appointment's page has no address.");
    }
}
