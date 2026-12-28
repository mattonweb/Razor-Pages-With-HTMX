namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.ComboBox;
using HTMX.Application.Web.Pages.Components.DateField;
using HTMX.Application.Web.Pages.Components.EventCalendar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// What the form that adds an appointment and the form that edits one draw: the fields, the organization's suggestions,
/// the organization's contacts and the day's calendar. Saving them is <see cref="AppointmentFormModel"/>'s.
/// </summary>
/// <remarks>
/// <para>
/// One address answers twice: with a page for the browser, and with the same form in a dialog for a link that HTMX sends
/// to swap part of the page.
/// </para>
/// <para>
/// The date field's calendar and the buttons that stand in for HTMX are submit buttons of the form, so what was typed
/// goes with each press. They save nothing, and nothing is checked.
/// </para>
/// </remarks>
public abstract class AppointmentFieldsModel : PageModel
{
    /// <summary>
    /// The form in a dialog, for the page HTMX already shows.
    /// </summary>
    public const string DialogPartial = "_AppointmentDialog";

    /// <summary>
    /// The form's fields, which a refused save replaces.
    /// </summary>
    public const string FieldsPartial = "_AppointmentFormFields";

    /// <summary>
    /// The day's field, which a press in its calendar replaces.
    /// </summary>
    public const string DayPartial = "_AppointmentDayField";

    /// <summary>
    /// The contact's field, which choosing another organization replaces.
    /// </summary>
    public const string ContactPartial = "_AppointmentContactField";

    /// <summary>
    /// The calendar, where a saved appointment goes unless a page says otherwise.
    /// </summary>
    protected const string CalendarPage = "./Index";

    /// <summary>
    /// The form's name for its values, which begins the name of each field.
    /// </summary>
    protected const string InputName = "Input";

    /// <summary>
    /// The organization's field, as ModelState keys it.
    /// </summary>
    protected const string OrganizationKey = InputName + "." + nameof(AppointmentInput.Organization);

    /// <summary>
    /// The contact's field, as ModelState keys it.
    /// </summary>
    protected const string ContactKey = InputName + "." + nameof(AppointmentInput.ContactId);

    private const string DayTarget = "#appointment-day-field";
    private const string OrganizationIdKey = InputName + "." + nameof(AppointmentInput.OrganizationId);

    private readonly TimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="AppointmentFieldsModel"/> class.
    /// </summary>
    /// <param name="appointments">Reads whom an appointment can name, and saves it.</param>
    /// <param name="clock">The server's clock, whose local time is the office's.</param>
    protected AppointmentFieldsModel(IAppointmentService appointments, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(appointments);
        ArgumentNullException.ThrowIfNull(clock);
        this.Appointments = appointments;
        this._clock = clock;
    }

    /// <summary>
    /// Gets or sets the form's values, as the browser posted them. Each of these names is given in full, since model
    /// binding would otherwise look for a value it does not find in the calendar's view, which the address holds.
    /// </summary>
    [BindProperty(Name = InputName)]
    public AppointmentInput Input { get; set; } = new AppointmentInput();

    /// <summary>
    /// Gets or sets what was pressed in the date field's calendar: a day or another month.
    /// </summary>
    [BindProperty(Name = AppointmentDayField.CalendarName)]
    public DateFieldInput When { get; set; } = new DateFieldInput();

    /// <summary>
    /// Gets or sets the organization pressed among those the typed text could mean, or <see langword="null"/>.
    /// </summary>
    [BindProperty(Name = nameof(PickOrganization))]
    public long? PickOrganization { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether the button that lists the organization's contacts was pressed, which
    /// shows only without HTMX.
    /// </summary>
    [BindProperty(Name = nameof(ShowContacts))]
    public bool ShowContacts { get; set; }

    /// <summary>
    /// Gets or sets the calendar's view the form was opened from, which its address keeps, so that a save and Cancel
    /// both lead back to it.
    /// </summary>
    [FromQuery]
    [BindProperty(SupportsGet = true)]
    public CalendarInput View { get; set; } = new CalendarInput();

    /// <summary>
    /// Gets the form's fields, ready to draw, or <see langword="null"/> when there is no appointment to edit.
    /// </summary>
    public AppointmentForm? Form { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, since HTMX moves
    /// the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets what the form is for, the page's heading and the dialog's title.
    /// </summary>
    public abstract string Heading { get; }

    /// <summary>
    /// Gets what the button that saves says.
    /// </summary>
    public abstract string SaveLabel { get; }

    /// <summary>
    /// Gets what surrounds the form's fields, once they are drawn.
    /// </summary>
    public AppointmentFormShell Shell => new AppointmentFormShell
    {
        Heading = this.Heading,
        SaveLabel = this.SaveLabel,
        FormAction = this.FormAction,
        CancelAction = this.CancelAction,
        FieldsPartial = FieldsPartial,
        Fields = this.Form ?? throw new InvalidOperationException("The form needs its fields."),
    };

    /// <summary>
    /// Gets the address the form posts to, which keeps the calendar's view.
    /// </summary>
    public string FormAction => this.AddressOf(this.PageName, this.WithId(CalendarQuery.Keep(this.View)));

    /// <summary>
    /// Gets the address Cancel leads to on a page, the one a save goes on to.
    /// </summary>
    public string CancelAction => this.AddressOf(this.NextPageName, this.NextPageValues);

    /// <summary>
    /// Gets or sets the appointment being edited, as it is saved now, or <see langword="null"/> for a new one.
    /// </summary>
    protected AppointmentSingleResponse? Current { get; set; }

    /// <summary>
    /// Gets the service the form reads and saves through.
    /// </summary>
    protected IAppointmentService Appointments { get; }

    /// <summary>
    /// Gets the form's page, such as <c>./Edit</c>.
    /// </summary>
    protected abstract string PageName { get; }

    /// <summary>
    /// Gets the page a save goes on to.
    /// </summary>
    protected abstract string NextPageName { get; }

    /// <summary>
    /// Gets that page's route and query string values.
    /// </summary>
    protected abstract Dictionary<string, string> NextPageValues { get; }

    /// <summary>
    /// Gets today, by the office's clock.
    /// </summary>
    protected DateOnly Today => DateOnly.FromDateTime(this._clock.GetLocalNow().DateTime);

    /// <summary>
    /// Answers a press in the day's calendar that HTMX sent with the day's field alone, wherever the form asked for its
    /// answer to go: morphed for another month, which keeps the calendar open, and replaced once a day is chosen.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="day">The day's field.</param>
    /// <param name="isChosen">Whether a day was chosen.</param>
    /// <returns>The field.</returns>
    public static IActionResult SwapDay(PageModel page, AppointmentDayField day, bool isChosen)
    {
        ArgumentNullException.ThrowIfNull(page);
        HtmxHeaders.SwapInto(page.Response, DayTarget);
        HtmxHeaders.SwapAs(page.Response, isChosen ? "outerHTML" : "outerMorph");
        return page.Partial(DayPartial, day);
    }

    /// <summary>
    /// Suggests organizations for what is typed: the active ones, by name or industry, and the one the appointment is
    /// already with.
    /// </summary>
    /// <param name="id">The appointment's identifier, from the route, or <see langword="null"/> for a new one.</param>
    /// <param name="organization">What is typed.</param>
    /// <param name="organizationId">The identifier of the suggestion chosen, if any.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The suggestions, for the panel under the input.</returns>
    public async Task<IActionResult> OnGetSuggestAsync(
        [FromRoute] long? id,
        [FromQuery(Name = OrganizationKey)] string? organization,
        [FromQuery(Name = OrganizationIdKey)] long? organizationId,
        CancellationToken cancellationToken)
    {
        await this.ReadCurrentAsync(id, cancellationToken).ConfigureAwait(false);
        AppointmentPartyChoicesResponse choices = await this.Appointments
            .ListPartyChoicesAsync(cancellationToken)
            .ConfigureAwait(false);
        ComboList list = AppointmentChoices.Organizations(choices.Organizations, this.Current);
        return this.Partial(IndexModel.SuggestionsPartial, ComboSearch.Suggest(list, organization, organizationId));
    }

    /// <summary>
    /// Answers HTMX with the contact's field for the organization the text names, once another is chosen.
    /// </summary>
    /// <param name="id">The appointment's identifier, from the route, or <see langword="null"/> for a new one.</param>
    /// <param name="organization">The organization, as typed.</param>
    /// <param name="organizationId">The identifier of the suggestion chosen, if any.</param>
    /// <param name="contactId">The contact chosen, who stays chosen when they are still offered.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The field.</returns>
    public async Task<IActionResult> OnGetContactsAsync(
        [FromRoute] long? id,
        [FromQuery(Name = OrganizationKey)] string? organization,
        [FromQuery(Name = OrganizationIdKey)] long? organizationId,
        [FromQuery(Name = ContactKey)] long? contactId,
        CancellationToken cancellationToken)
    {
        await this.ReadCurrentAsync(id, cancellationToken).ConfigureAwait(false);
        AppointmentPartyChoicesResponse choices = await this.Appointments
            .ListPartyChoicesAsync(cancellationToken)
            .ConfigureAwait(false);
        this.Input = new AppointmentInput { ContactId = contactId };
        ComboList list = AppointmentChoices.Organizations(choices.Organizations, this.Current);
        ComboMatch match = ComboSearch.Match(list, organization, organizationId);
        AppointmentContactField field = await this
            .CreateContactFieldAsync(match, saved: null, isFocused: false, cancellationToken)
            .ConfigureAwait(false);
        return this.Partial(ContactPartial, field);
    }

    /// <summary>
    /// Reads the appointment being edited, if the form edits one.
    /// </summary>
    /// <param name="id">The appointment's identifier, or <see langword="null"/> for a new one.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>A task that completes when it is read.</returns>
    protected async Task ReadCurrentAsync(long? id, CancellationToken cancellationToken)
    {
        this.Current = id is long edited
            ? await this.Appointments.FindAsync(new AppointmentId(edited), cancellationToken).ConfigureAwait(false)
            : null;
    }

    /// <summary>
    /// Shows the form as <see cref="Input"/> fills it: in a dialog when HTMX will swap it into the page it already
    /// shows, and as a page otherwise.
    /// </summary>
    /// <param name="choices">Whom an appointment can name.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The dialog or the page.</returns>
    protected async Task<IActionResult> ShowAsync(
        AppointmentPartyChoicesResponse choices,
        CancellationToken cancellationToken)
    {
        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        bool isDialog = HtmxHeaders.IsPartialRequest(this.Request);
        this.HeadingFocused = !isDialog && HtmxHeaders.IsHtmxRequest(this.Request);
        string? focused = isDialog ? nameof(AppointmentInput.Title) : null;
        await this.DrawAsync(choices, focused, overtaken: false, cancellationToken).ConfigureAwait(false);
        return isDialog ? this.Partial(DialogPartial, this.Shell) : this.Page();
    }

    /// <summary>
    /// Finds the organization the form's text names.
    /// </summary>
    /// <param name="choices">Whom an appointment can name.</param>
    /// <returns>The organization, or why there is none.</returns>
    protected ComboMatch MatchOrganization(AppointmentPartyChoicesResponse choices)
    {
        ComboList list = AppointmentChoices.Organizations(choices.Organizations, this.Current);
        return ComboSearch.Match(list, this.Input.Organization, this.Input.OrganizationId);
    }

    /// <summary>
    /// Answers a press that saves nothing with the form as it was sent. Nothing is checked, so the messages from model
    /// binding go.
    /// </summary>
    /// <param name="choices">Whom an appointment can name.</param>
    /// <param name="focused">The field that takes the keyboard.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The fields or the page.</returns>
    protected async Task<IActionResult> RedrawAsync(
        AppointmentPartyChoicesResponse choices,
        string focused,
        CancellationToken cancellationToken)
    {
        this.ModelState.Clear();
        AppointmentForm form = await this
            .DrawAsync(choices, focused, overtaken: false, cancellationToken)
            .ConfigureAwait(false);
        return this.FieldsOrPage(form);
    }

    /// <summary>
    /// Answers a press in the date field's calendar. HTMX gets the day's field alone: morphed for another month, so that
    /// the calendar stays open, and replaced once a day is chosen, which closes it. Without HTMX the page comes back.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The field or the page.</returns>
    protected async Task<IActionResult> TurnCalendarAsync(CancellationToken cancellationToken)
    {
        bool isChosen = this.When.Pick is not null;
        this.Input.Day = this.When.Pick ?? this.Input.Day;
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            this.ModelState.Clear();
            return SwapDay(this, this.CreateDayField(saved: null, isFocused: isChosen), isChosen);
        }

        AppointmentPartyChoicesResponse choices = await this.Appointments
            .ListPartyChoicesAsync(cancellationToken)
            .ConfigureAwait(false);
        return await this.RedrawAsync(choices, nameof(AppointmentInput.Day), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Gives HTMX the fields, and the browser the page they are on.
    /// </summary>
    /// <param name="form">The fields.</param>
    /// <returns>The fields or the page.</returns>
    protected IActionResult FieldsOrPage(AppointmentForm form)
    {
        return HtmxHeaders.IsPartialRequest(this.Request) ? this.Partial(FieldsPartial, form) : this.Page();
    }

    /// <summary>
    /// Makes the form's fields from its values, and keeps them for the page to draw.
    /// </summary>
    /// <param name="choices">Whom an appointment can name.</param>
    /// <param name="focused">The field that takes the keyboard, or <see langword="null"/> for none.</param>
    /// <param name="overtaken">Whether another save overtook this one, so that the saved values show beside the ones
    /// being edited.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The fields.</returns>
    protected async Task<AppointmentForm> DrawAsync(
        AppointmentPartyChoicesResponse choices,
        string? focused,
        bool overtaken,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(choices);
        ComboMatch organization = this.MatchOrganization(choices);
        AppointmentSingleResponse? saved = overtaken ? this.Current : null;
        AppointmentContactField contact = await this
            .CreateContactFieldAsync(
                organization, saved, focused == nameof(AppointmentInput.ContactId), cancellationToken)
            .ConfigureAwait(false);
        this.Form = new AppointmentForm
        {
            Input = this.Input,
            Day = this.CreateDayField(saved, focused == nameof(AppointmentInput.Day)),
            Organization = organization,
            Contact = contact,
            Owners = AppointmentChoices.Owners(choices.Owners, this.Current),
            Saved = saved,
            Focused = focused,
            SuggestAction = this.HandlerAddress("Suggest"),
            ContactsAction = this.HandlerAddress("Contacts"),
        };
        return this.Form;
    }

    /// <summary>
    /// Writes a page's address.
    /// </summary>
    /// <param name="page">The page, such as <c>./Index</c>.</param>
    /// <param name="values">Its route and query string values.</param>
    /// <returns>The address.</returns>
    protected string AddressOf(string page, Dictionary<string, string> values)
    {
        return this.Url.Page(page, values)
            ?? throw new InvalidOperationException($"The page {page} has no address.");
    }

    /// <summary>
    /// Makes the day's field from the form's values, its calendar on the month asked for, else on the day's own, else on
    /// this one.
    /// </summary>
    /// <param name="saved">The appointment as another save left it, or <see langword="null"/>.</param>
    /// <param name="isFocused">Whether the button that opens the calendar takes the keyboard.</param>
    /// <returns>The field.</returns>
    private AppointmentDayField CreateDayField(AppointmentSingleResponse? saved, bool isFocused)
    {
        DateOnly today = this.Today;
        DateOnly? day = this.Input.Day;
        DateOnly? savedDay = saved is null ? null : AppointmentTimes.DayOf(saved.Period);
        return new AppointmentDayField
        {
            Input = this.Input,
            Calendar = AppointmentDayField.MonthOf(this.When.Month ?? day ?? today, day, today),
            IsFocused = isFocused,
            Saved = savedDay is DateOnly other && other != day ? EventCalendarMonth.DayName(other) : null,
        };
    }

    /// <summary>
    /// Makes the contact's field, with the contacts of the organization the text names.
    /// </summary>
    /// <param name="organization">What the organization's text came to.</param>
    /// <param name="saved">The appointment as another save left it, or <see langword="null"/>.</param>
    /// <param name="isFocused">Whether the select takes the keyboard.</param>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The field.</returns>
    private async Task<AppointmentContactField> CreateContactFieldAsync(
        ComboMatch organization,
        AppointmentSingleResponse? saved,
        bool isFocused,
        CancellationToken cancellationToken)
    {
        ComboOption? chosen = organization.Chosen;
        ContactReference[] contacts = chosen is null
            ? []
            : await this.Appointments
                .ListContactChoicesAsync(new OrganizationId(chosen.Id), cancellationToken)
                .ConfigureAwait(false);
        bool differs = saved is not null && saved.Contact?.Id.Value != this.Input.ContactId;
        return new AppointmentContactField
        {
            Input = this.Input,
            Organization = chosen?.Name,
            Contacts = chosen is null ? [] : AppointmentChoices.Contacts(contacts, chosen.Id, this.Current),
            IsFocused = isFocused,
            Saved = differs ? saved?.Contact?.Name.Value ?? "no one in particular" : null,
        };
    }

    /// <summary>
    /// Adds the identifier of the appointment being edited, which the form page's address holds.
    /// </summary>
    /// <param name="values">The other values.</param>
    /// <returns>The values, unchanged for a new appointment.</returns>
    private Dictionary<string, string> WithId(Dictionary<string, string> values)
    {
        if (this.Current is AppointmentSingleResponse edited)
        {
            values["id"] = ListQuery.Number(edited.Id.Value);
        }

        return values;
    }

    /// <summary>
    /// Writes the address of one of the form's own handlers.
    /// </summary>
    /// <param name="handler">The handler, such as <c>Suggest</c>.</param>
    /// <returns>The address.</returns>
    private string HandlerAddress(string handler)
    {
        return this.Url.Page(this.PageName, handler, this.WithId([]))
            ?? throw new InvalidOperationException($"The handler {handler} has no address.");
    }
}
