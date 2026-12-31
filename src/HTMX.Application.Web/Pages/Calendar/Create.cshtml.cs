namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Authentication;
using HTMX.Application.Web.Pages.Components.ComboBox;
using HTMX.Application.Web.Pages.Components.EventCalendar;
using Microsoft.AspNetCore.Mvc;

/// <summary>
/// The form that adds an appointment, at /calendar/create: a dialog over the calendar with HTMX, and a page without it.
/// Opened from the calendar, or from a record's Calendar tab, it starts with the day pressed and with what the
/// calendar is narrowed to, and a save goes back to the same view. What it shares with the edit form is
/// <see cref="AppointmentFormModel"/>'s.
/// </summary>
public sealed class CreateModel : AppointmentFormModel
{
    // When a new appointment starts and ends until the user says otherwise.
    private static readonly TimeOnly UsualStart = new TimeOnly(9, 0);
    private static readonly TimeOnly UsualEnd = new TimeOnly(10, 0);

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateModel"/> class.
    /// </summary>
    /// <param name="appointments">Creates the appointment.</param>
    /// <param name="clock">The server's clock, whose local time is the office's.</param>
    public CreateModel(IAppointmentService appointments, TimeProvider clock)
        : base(appointments, clock)
    {
    }

    /// <inheritdoc/>
    public override string Heading => "New appointment";

    /// <inheritdoc/>
    public override string SaveLabel => "Add appointment";

    /// <inheritdoc/>
    protected override string PageName => "./Create";

    /// <inheritdoc/>
    protected override PageAddress NextPage => CalendarPlaces.Back(this.View);

    /// <summary>
    /// Starts a form for an hour on the day the calendar named, owned by the signed-in user unless the calendar is
    /// narrowed to someone else.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The dialog or the page.</returns>
    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        AppointmentPartyChoicesResponse choices = await this.Appointments
            .ListPartyChoicesAsync(cancellationToken)
            .ConfigureAwait(false);
        this.Input = this.StartInput(choices);
        return await this.ShowAsync(choices, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Adds the appointment. A form with something to correct comes back with 422 and the messages.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The calendar, or the form again.</returns>
    public Task<IActionResult> OnPostAsync(CancellationToken cancellationToken)
    {
        return this.AnswerAsync(cancellationToken);
    }

    /// <inheritdoc/>
    protected override Task<AppointmentCreateResponse> SaveAsync(
        AppointmentValues values,
        CancellationToken cancellationToken)
    {
        AppointmentCreateRequest request = new AppointmentCreateRequest
        {
            Values = values,
            CreatedBy = SignedInUser.Of(this.User),
        };
        return this.Appointments.CreateAsync(request, cancellationToken);
    }

    /// <summary>
    /// Fills the form from the calendar's view: its filters, or the organization or the contact whose tab it is on,
    /// where they name records that can still be chosen, and the day pressed, else today when the month shown holds it, else the month's
    /// first day.
    /// </summary>
    /// <param name="choices">Whom an appointment can name.</param>
    /// <returns>The form's values.</returns>
    private AppointmentInput StartInput(AppointmentPartyChoicesResponse choices)
    {
        CalendarInput view = this.View;
        DateOnly today = this.Today;
        DateOnly month = EventCalendarAddress.ReadMonth(view.Month) ?? EventCalendarMonth.FirstOf(today);
        bool isKind = Enum.TryParse(view.Kind, ignoreCase: true, out AppointmentKind kind) && Enum.IsDefined(kind);
        bool isOwner = choices.Owners.Any(user => user.Id.Value == view.Owner);
        ComboList organizations = AppointmentChoices.Organizations(choices.Organizations, current: null);
        ComboOption? organization = view.OrganizationTab is long tab
            ? organizations.All.FirstOrDefault(option => option.Id == tab)
            : ComboSearch.Match(organizations, view.Organization, chosenId: null).Chosen;
        return new AppointmentInput
        {
            Kind = isKind ? kind : AppointmentKind.Visit,
            Day = EventCalendarAddress.ReadDay(view.Day)
                ?? (month == EventCalendarMonth.FirstOf(today) ? today : month),
            StartsAt = UsualStart,
            EndsAt = UsualEnd,
            Organization = organization?.Name,
            OrganizationId = organization?.Id,
            ContactId = organization is null ? null : view.ContactTab,
            OwnerId = isOwner ? view.Owner : SignedInUser.Of(this.User).Value,
        };
    }
}
