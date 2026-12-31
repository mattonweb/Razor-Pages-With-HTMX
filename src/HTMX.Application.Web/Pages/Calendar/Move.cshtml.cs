namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Authentication;
using HTMX.Application.Web.Pages.Components.DateField;
using HTMX.Application.Web.Pages.Components.EventCalendar;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The form that moves an appointment to another day or time, at /calendar/{id}/move: a dialog over the page it was
/// opened from with HTMX, and a page without it. It changes nothing else, and the appointment keeps its length.
/// </summary>
/// <remarks>
/// A move goes back to where it was opened, as an edit does. The calendar stays on the month it was showing, and the
/// toast says where the appointment went, with a link to it there.
/// </remarks>
public sealed class MoveModel : PageModel
{
    /// <summary>
    /// The form's fields, which a refused move sends alone.
    /// </summary>
    public const string FieldsPartial = "_MoveFields";

    private const string InputName = "Input";
    private const string DayKey = InputName + "." + nameof(MoveInput.Day);
    private const string StartsKey = InputName + "." + nameof(MoveInput.StartsAt);
    private const string VersionKey = InputName + "." + nameof(MoveInput.Version);
    private const string DetailsPage = "./Details";

    private readonly IAppointmentService _appointments;
    private readonly TimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="MoveModel"/> class.
    /// </summary>
    /// <param name="appointments">Reads the appointment and saves when it is.</param>
    /// <param name="clock">The server's clock, whose local time is the office's.</param>
    public MoveModel(IAppointmentService appointments, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(appointments);
        ArgumentNullException.ThrowIfNull(clock);
        this._appointments = appointments;
        this._clock = clock;
    }

    /// <summary>
    /// Gets or sets the form's values.
    /// </summary>
    [BindProperty(Name = InputName)]
    public MoveInput Input { get; set; } = new MoveInput();

    /// <summary>
    /// Gets or sets the press in the day's calendar, if that is what sent the form.
    /// </summary>
    [BindProperty(Name = AppointmentDayField.CalendarName)]
    public DateFieldInput When { get; set; } = new DateFieldInput();

    /// <summary>
    /// Gets or sets the calendar's view the form was opened from, which its address keeps.
    /// </summary>
    [FromQuery]
    [BindProperty(SupportsGet = true)]
    public CalendarInput View { get; set; } = new CalendarInput();

    /// <summary>
    /// Gets the form, or <see langword="null"/> when no appointment has the identifier.
    /// </summary>
    public AppointmentFormShell? Shell { get; private set; }

    /// <summary>
    /// Gets the identifier from the route, and whether the heading takes the focus.
    /// </summary>
    public MissingRecord Missing { get; private set; } = new MissingRecord { Id = 0, HeadingFocused = false };

    // The view names the appointment only when the form was opened from the calendar's side panel.
    private bool IsFromCalendar => this.View.Appointment is not null;

    private PageAddress NextPage => this.IsFromCalendar
        ? CalendarPlaces.Back(this.View)
        : new PageAddress { Page = DetailsPage, Values = this.WithId([]) };

    /// <summary>
    /// Fills the form with when the appointment is now.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The dialog or the page; without such an appointment, the page that says so, with 404, which HTMX is
    /// asked to load.</returns>
    public async Task<IActionResult> OnGetAsync([FromRoute] long id, CancellationToken cancellationToken)
    {
        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        bool isDialog = HtmxHeaders.IsPartialRequest(this.Request);
        bool isLoadedByHtmx = !isDialog && HtmxHeaders.IsHtmxRequest(this.Request);
        this.Missing = new MissingRecord { Id = id, HeadingFocused = isLoadedByHtmx };
        AppointmentSingleResponse? appointment = await this.FindAsync(id, cancellationToken).ConfigureAwait(false);
        if (appointment is null)
        {
            if (isDialog)
            {
                return this.ShowGone();
            }

            this.Response.StatusCode = StatusCodes.Status404NotFound;
            return this.Page();
        }

        this.Input = new MoveInput
        {
            Day = AppointmentTimes.DayOf(appointment.Period),
            StartsAt = TimeOnly.FromDateTime(appointment.Period.Start.Value),
            Version = appointment.Version.Value,
        };
        AppointmentDayField day = this.CreateDayField(isButtonFocused: false, isInputFocused: isDialog);
        this.Shell = this.CreateShell(appointment, day, isOvertaken: false);
        return isDialog ? this.Partial(AppointmentFieldsModel.DialogPartial, this.Shell) : this.Page();
    }

    /// <summary>
    /// Moves the appointment, or turns the day's calendar when a button in it sent the form. A refused move answers 422
    /// when a value must change and 409 when another save reached the appointment first.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>Where to go next, or the form again; 400 for a version number that cannot be one.</returns>
    public async Task<IActionResult> OnPostAsync([FromRoute] long id, CancellationToken cancellationToken)
    {
        if (this.Input.Version < 1)
        {
            return this.BadRequest();
        }

        this.Missing = new MissingRecord { Id = id, HeadingFocused = false };
        AppointmentSingleResponse? appointment = await this.FindAsync(id, cancellationToken).ConfigureAwait(false);
        if (appointment is null)
        {
            return this.ShowGone();
        }

        if (this.When.Pick is not null || this.When.Month is not null)
        {
            return this.TurnCalendar(appointment);
        }

        OfficePeriod? period = this.ReadPeriod(appointment.Period);
        return period is OfficePeriod moved
            ? await this.MoveAsync(appointment, moved, cancellationToken).ConfigureAwait(false)
            : this.Refuse(appointment, StatusCodes.Status422UnprocessableEntity);
    }

    /// <summary>
    /// Reads the appointment.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The appointment, or <see langword="null"/> when none has the identifier.</returns>
    private Task<AppointmentSingleResponse?> FindAsync(long id, CancellationToken cancellationToken)
    {
        return this._appointments.FindAsync(new AppointmentId(id), cancellationToken);
    }

    /// <summary>
    /// Works out the period the form asks for, as long as the appointment is now, or marks what is wrong with it.
    /// </summary>
    /// <param name="now">When the appointment is now.</param>
    /// <returns>The period, or <see langword="null"/> when the form has something to correct.</returns>
    private OfficePeriod? ReadPeriod(OfficePeriod now)
    {
        TimeSpan length = now.End.Value - now.Start.Value;
        if (this.Input.StartsAt is TimeOnly time && time.ToTimeSpan() + length >= TimeSpan.FromDays(1))
        {
            string late = $"It lasts {AppointmentTimes.LengthOf(now)}. Start it early enough to end the same day.";
            this.ModelState.AddModelError(StartsKey, late);
        }

        if (this.Input.Day is DateOnly typed && !EventCalendarAddress.HasDay(typed))
        {
            this.ModelState.AddModelError(DayKey, AppointmentMessages.DayRefused);
        }

        bool isComplete = this.ModelState.IsValid;
        if (!isComplete || this.Input.Day is not DateOnly day || this.Input.StartsAt is not TimeOnly start)
        {
            return null;
        }

        DateTime begins = day.ToDateTime(start);
        return new OfficePeriod(new OfficeTime(begins), new OfficeTime(begins + length));
    }

    /// <summary>
    /// Saves the appointment at its new time, everything else as it is.
    /// </summary>
    /// <param name="appointment">The appointment as it is saved now.</param>
    /// <param name="period">When it is to be.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The next page, or the form with the reason.</returns>
    private async Task<IActionResult> MoveAsync(
        AppointmentSingleResponse appointment,
        OfficePeriod period,
        CancellationToken cancellationToken)
    {
        AppointmentUpdateRequest request = new AppointmentUpdateRequest
        {
            Id = appointment.Id,
            Version = new VersionNumber(this.Input.Version),
            Values = new AppointmentValues
            {
                Title = appointment.Title,
                Kind = appointment.Kind,
                Period = period,
                Organization = appointment.Organization.Id,
                Contact = appointment.Contact?.Id,
                Owner = appointment.Owner.Id,
            },
            ChangedBy = SignedInUser.Of(this.User),
        };
        AppointmentOutcome outcome = await this._appointments
            .UpdateAsync(request, cancellationToken)
            .ConfigureAwait(false);
        switch (outcome)
        {
            case AppointmentOutcome.Saved:
                await this.LeaveToastAsync(appointment, period, cancellationToken).ConfigureAwait(false);
                return HtmxAnswers.NextPage(this, this.NextPage.Page, this.NextPage.Values);
            case AppointmentOutcome.Unchanged:
                return HtmxAnswers.NextPage(this, this.NextPage.Page, this.NextPage.Values);
            case AppointmentOutcome.NotFound:
                return this.ShowGone();
            case AppointmentOutcome.Overtaken:
                return await this.RefuseOvertakenAsync(cancellationToken).ConfigureAwait(false);
            default:
                throw new InvalidOperationException($"A move changes only the time, and was refused as {outcome}.");
        }
    }

    /// <summary>
    /// Leaves a toast for the next page that says where the appointment went.
    /// </summary>
    /// <param name="appointment">The appointment.</param>
    /// <param name="period">When it is now.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>A task that completes when the toast waits.</returns>
    private async Task LeaveToastAsync(
        AppointmentSingleResponse appointment,
        OfficePeriod period,
        CancellationToken cancellationToken)
    {
        string? overlap = await AppointmentToasts
            .FindOverlapAsync(this._appointments, appointment.Id, period, appointment.Owner, cancellationToken)
            .ConfigureAwait(false);
        PageAddress shown = CalendarPlaces
            .Showing(this.View, appointment.Id, period, appointment.Organization.Id, appointment.Contact?.Id);
        string? address = this.IsFromCalendar ? this.AddressOf(shown.Page, shown.Values) : null;
        string message = AppointmentMessages.Moved(appointment.Title, period);
        TempDataToasts.Leave(this.TempData, AppointmentToasts.Create(message, overlap, address));
    }

    /// <summary>
    /// Says that another save reached the appointment first, and answers with the form, which says when the appointment
    /// is now and starts from the saved version, so that moving it again is on purpose. Nothing the other save changed
    /// is lost by it, since a move changes the time alone.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The form, with the status 409.</returns>
    private async Task<IActionResult> RefuseOvertakenAsync(CancellationToken cancellationToken)
    {
        AppointmentSingleResponse? saved = await this
            .FindAsync(this.Missing.Id, cancellationToken)
            .ConfigureAwait(false);
        if (saved is null)
        {
            return this.ShowGone();
        }

        this.ModelState.AddModelError(string.Empty, AppointmentMessages.MoveOvertaken(saved.LastModified.By));

        // A tag helper writes the value that was posted ahead of the model's, so the posted version is forgotten first.
        this.ModelState.Remove(VersionKey);
        this.Input.Version = saved.Version.Value;
        return this.Refuse(saved, StatusCodes.Status409Conflict);
    }

    /// <summary>
    /// Answers a refused move with the fields when HTMX sent it, and with the whole page otherwise.
    /// </summary>
    /// <param name="appointment">The appointment as it is saved now.</param>
    /// <param name="statusCode">The status that says why the move was refused.</param>
    /// <returns>The fields or the page.</returns>
    private IActionResult Refuse(AppointmentSingleResponse appointment, int statusCode)
    {
        this.Response.StatusCode = statusCode;
        AppointmentDayField day = this.CreateDayField(isButtonFocused: false, isInputFocused: false);
        this.Shell = this.CreateShell(appointment, day, statusCode == StatusCodes.Status409Conflict);
        return HtmxHeaders.IsPartialRequest(this.Request)
            ? this.Partial(FieldsPartial, this.Shell.Fields)
            : this.Page();
    }

    /// <summary>
    /// Answers a press in the day's calendar, which saves and checks nothing: another month keeps the calendar open, and
    /// a day chosen closes it, the keyboard going back to its button.
    /// </summary>
    /// <param name="appointment">The appointment as it is saved now.</param>
    /// <returns>The day's field when HTMX sent the press, and the whole page otherwise.</returns>
    private IActionResult TurnCalendar(AppointmentSingleResponse appointment)
    {
        bool isChosen = this.When.Pick is not null;
        bool isPartial = HtmxHeaders.IsPartialRequest(this.Request);
        this.Input.Day = this.When.Pick ?? this.Input.Day;
        this.ModelState.Clear();
        AppointmentDayField day = this.CreateDayField(isChosen || !isPartial, isInputFocused: false);
        if (isPartial)
        {
            return AppointmentFieldsModel.SwapDay(this, day, isChosen);
        }

        this.Shell = this.CreateShell(appointment, day, isOvertaken: false);
        return this.Page();
    }

    /// <summary>
    /// Makes the day's field.
    /// </summary>
    /// <param name="isButtonFocused">Whether the button that opens the calendar takes the keyboard.</param>
    /// <param name="isInputFocused">Whether the date itself takes the keyboard.</param>
    /// <returns>The field.</returns>
    private AppointmentDayField CreateDayField(bool isButtonFocused, bool isInputFocused)
    {
        DateOnly today = DateOnly.FromDateTime(this._clock.GetLocalNow().DateTime);
        DateOnly? day = this.Input.Day;
        return new AppointmentDayField
        {
            // The field is the other forms' too, and reads only the day.
            Input = new AppointmentInput { Day = day },
            Calendar = AppointmentDayField.MonthOf(this.When.Month ?? day ?? today, day, today),
            IsFocused = isButtonFocused,
            IsInputFocused = isInputFocused,
        };
    }

    /// <summary>
    /// Makes the form.
    /// </summary>
    /// <param name="appointment">The appointment as it is saved now.</param>
    /// <param name="day">The day's field.</param>
    /// <param name="isOvertaken">Whether another save reached the appointment first.</param>
    /// <returns>The form.</returns>
    private AppointmentFormShell CreateShell(
        AppointmentSingleResponse appointment,
        AppointmentDayField day,
        bool isOvertaken)
    {
        return new AppointmentFormShell
        {
            Heading = "Move appointment",
            CardHeading = "When",
            SaveLabel = "Move",
            FormAction = this.AddressOf("./Move", this.WithId(CalendarQuery.Keep(this.View))),
            CancelAction = this.AddressOf(this.NextPage.Page, this.NextPage.Values),
            FieldsPartial = FieldsPartial,
            Fields = new MoveForm
            {
                Input = this.Input,
                Appointment = appointment,
                Day = day,
                IsOvertaken = isOvertaken,
            },
        };
    }

    /// <summary>
    /// Goes to the page that says the appointment is not there.
    /// </summary>
    /// <returns>A redirect, or 204 with the request to load the page.</returns>
    private IActionResult ShowGone()
    {
        return HtmxAnswers.NextPage(this, DetailsPage, this.WithId([]));
    }

    /// <summary>
    /// Adds the appointment's identifier to an address's values.
    /// </summary>
    /// <param name="values">The other values.</param>
    /// <returns>The values.</returns>
    private Dictionary<string, string> WithId(Dictionary<string, string> values)
    {
        values["id"] = ListQuery.Number(this.Missing.Id);
        return values;
    }

    /// <summary>
    /// Writes a page's address.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="values">Its route and query string values.</param>
    /// <returns>The address.</returns>
    private string AddressOf(string page, Dictionary<string, string> values)
    {
        return this.Url.Page(page, values)
            ?? throw new InvalidOperationException($"The page {page} has no address.");
    }
}
