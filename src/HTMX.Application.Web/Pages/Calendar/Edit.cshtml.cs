namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// One appointment's edit form, at /calendar/{id}/edit: a dialog over the page it was opened from with HTMX, and a page
/// without it. A save goes back to the calendar when the form was opened from the side panel there, and otherwise to
/// the appointment's own page. What it shares with the form for a new one is <see cref="AppointmentFormModel"/>'s.
/// </summary>
public sealed class EditModel : AppointmentFormModel
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EditModel"/> class.
    /// </summary>
    /// <param name="appointments">Reads the appointment and saves the changes.</param>
    /// <param name="clock">The server's clock, whose local time is the office's.</param>
    public EditModel(IAppointmentService appointments, TimeProvider clock)
        : base(appointments, clock)
    {
    }

    /// <inheritdoc/>
    public override string Heading => "Edit appointment";

    /// <inheritdoc/>
    public override string SaveLabel => "Save changes";

    /// <summary>
    /// Gets the identifier from the route, and whether the heading takes the focus, for the page that says no
    /// appointment has it.
    /// </summary>
    public MissingRecord Missing { get; private set; } = new MissingRecord { Id = 0, HeadingFocused = false };

    /// <summary>
    /// Gets the appointment as it is saved now, or <see langword="null"/> when none has the identifier.
    /// </summary>
    public AppointmentSingleResponse? Appointment => this.Current;

    /// <inheritdoc/>
    protected override string PageName => "./Edit";

    /// <inheritdoc/>
    protected override string NextPageName => this.IsFromCalendar ? CalendarPage : "./Details";

    /// <inheritdoc/>
    protected override Dictionary<string, string> NextPageValues => this.IsFromCalendar
        ? CalendarQuery.Keep(this.View)
        : new Dictionary<string, string> { ["id"] = ListQuery.Number(this.Missing.Id) };

    // The calendar's view in the address has the appointment open in the side panel only when it was opened from there.
    private bool IsFromCalendar => this.View.Appointment is not null;

    /// <summary>
    /// Fills the form from the appointment the route names.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The dialog or the page; without such an appointment, the page that says so, with 404, which HTMX is
    /// asked to load.</returns>
    public async Task<IActionResult> OnGetAsync([FromRoute] long id, CancellationToken cancellationToken)
    {
        await this.ReadCurrentAsync(id, cancellationToken).ConfigureAwait(false);
        this.Missing = new MissingRecord
        {
            Id = id,
            HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request),
        };
        if (this.Current is not AppointmentSingleResponse appointment)
        {
            if (HtmxHeaders.IsPartialRequest(this.Request))
            {
                return this.ShowGone(id);
            }

            this.Response.StatusCode = StatusCodes.Status404NotFound;
            return this.Page();
        }

        this.Input = CreateInput(appointment);
        AppointmentPartyChoicesResponse choices = await this.Appointments
            .ListPartyChoicesAsync(cancellationToken)
            .ConfigureAwait(false);
        return await this.ShowAsync(choices, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Saves the form. A refused save answers 422 when a value must change and 409 when another save reached the
    /// appointment first, with the form and the reason.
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

        await this.ReadCurrentAsync(id, cancellationToken).ConfigureAwait(false);
        this.Missing = new MissingRecord { Id = id, HeadingFocused = false };
        if (this.Current is null)
        {
            return this.ShowGone(id);
        }

        return await this.AnswerAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc/>
    protected override async Task<AppointmentCreateResponse> SaveAsync(
        AppointmentValues values,
        CancellationToken cancellationToken)
    {
        AppointmentId id = new AppointmentId(this.Missing.Id);
        AppointmentUpdateRequest request = new AppointmentUpdateRequest
        {
            Id = id,
            Version = new VersionNumber(this.Input.Version),
            Values = values,
            ChangedBy = SignedInUser.Of(this.User),
        };
        AppointmentOutcome outcome = await this.Appointments
            .UpdateAsync(request, cancellationToken)
            .ConfigureAwait(false);
        return new AppointmentCreateResponse { Outcome = outcome, Id = id };
    }

    /// <summary>
    /// Fills the form from the appointment as it is saved.
    /// </summary>
    /// <param name="appointment">The appointment.</param>
    /// <returns>The form's values.</returns>
    private static AppointmentInput CreateInput(AppointmentSingleResponse appointment)
    {
        OfficePeriod period = appointment.Period;
        return new AppointmentInput
        {
            Version = appointment.Version.Value,
            Title = appointment.Title.Value,
            Kind = appointment.Kind,
            Day = AppointmentTimes.DayOf(period),
            StartsAt = TimeOnly.FromDateTime(period.Start.Value),
            EndsAt = TimeOnly.FromDateTime(period.End.Value),
            Organization = appointment.Organization.Name.Value,
            OrganizationId = appointment.Organization.Id.Value,
            ContactId = appointment.Contact?.Id.Value,
            OwnerId = appointment.Owner.Id.Value,
        };
    }
}
