namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.Calendar;
using HTMX.Application.Web.Pages.Components.ComboBox;
using HTMX.Application.Web.Pages.Components.EventCalendar;
using HTMX.Application.Web.Pages.Organizations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The calendar, at /calendar: a month of appointments, narrowed by kind, owner and organization. The month, the
/// filters and what the side panel shows are all in the query string, so every view has its own address and the page
/// works without HTMX. The query string's names, and how a view is written to it, are <see cref="CalendarQuery"/>'s.
/// </summary>
/// <remarks>
/// The side panel shows one appointment, or the whole list of a day with more than the month has lines for. An
/// appointment's line is a link to its own page, which works without script; HTMX asks instead for the calendar with
/// that appointment in the panel.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The id of the link that clears the filters, by which the page knows that the link sent a request.
    /// </summary>
    public const string ClearFiltersId = "calendar-clear-filters";

    /// <summary>
    /// The calendar's card, alone in answer to HTMX or within the page.
    /// </summary>
    public const string CalendarPartial = "_Calendar";

    /// <summary>
    /// What HTMX gets for another view: the calendar's card, and the page's actions, whose links keep the view.
    /// </summary>
    public const string ChangedPartial = "_CalendarChanged";

    /// <summary>
    /// The calendar's card, as HTMX targets it.
    /// </summary>
    public const string CalendarTarget = "#calendar";

    /// <summary>
    /// The combo box's suggestions, which are its component's.
    /// </summary>
    public const string SuggestionsPartial = "~/Pages/Components/ComboBox/_Suggestions.cshtml";

    private const string CalendarPage = "./Index";

    private readonly IAppointmentService _appointments;
    private readonly TimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="appointments">Reads the appointments.</param>
    /// <param name="clock">The server's clock, whose local time is the office's.</param>
    public IndexModel(IAppointmentService appointments, TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(appointments);
        ArgumentNullException.ThrowIfNull(clock);
        this._appointments = appointments;
        this._clock = clock;
    }

    /// <summary>
    /// Gets or sets the calendar's query string, as the browser sent it. Model binding writes it; the page only reads
    /// it.
    /// </summary>
    [BindProperty(SupportsGet = true)]
    public CalendarInput Input { get; set; } = new CalendarInput();

    /// <summary>
    /// Gets the view the page shows: the month, and what it is narrowed to.
    /// </summary>
    public CalendarView Shown { get; private set; } = new CalendarView { Month = EventCalendarAddress.FirstMonth };

    /// <summary>
    /// Gets the days of the month shown, whole weeks of them, with their appointments.
    /// </summary>
    public IReadOnlyList<AppointmentDay> Days { get; private set; } = [];

    /// <summary>
    /// Gets the owners the filter offers.
    /// </summary>
    public IReadOnlyList<UserReference> Owners { get; private set; } = [];

    /// <summary>
    /// Gets what the organization filter's text came to: the organization it names, or why it names none.
    /// </summary>
    public ComboMatch OrganizationMatch { get; private set; } = new ComboMatch();

    /// <summary>
    /// Gets the appointment the side panel shows, or <see langword="null"/> when it shows none, or the one the address
    /// names has gone.
    /// </summary>
    public AppointmentSingleResponse? Opened { get; private set; }

    /// <summary>
    /// Gets the day whose whole list the side panel shows, or <see langword="null"/> when it shows none.
    /// </summary>
    public AppointmentDay? OpenedDay { get; private set; }

    /// <summary>
    /// Gets the days of the week in the order the columns show them, starting on the day the culture starts its week.
    /// </summary>
    public IReadOnlyList<DayOfWeek> Weekdays { get; } = CalendarWeeks.Weekdays(FirstDay());

    /// <summary>
    /// Gets the toast a saved appointment left, or <see langword="null"/>.
    /// </summary>
    public Toast? Toast { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, since HTMX moves
    /// the keyboard nowhere itself, and not when it asked for the calendar alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the first filter takes the focus, as it does when HTMX sent Clear filters: the
    /// link is not in the calendar its answer draws.
    /// </summary>
    public bool FilterFocused { get; private set; }

    /// <summary>
    /// Gets a value indicating whether any filter is set, or was typed and refused, so that there is one to clear.
    /// </summary>
    public bool IsFiltered =>
        this.Shown is not { Kind: null, Owner: null, Organization: null } || this.OrganizationMatch.Refusal is not null;

    /// <summary>
    /// Gets how many appointments the month shown holds, those of the days beside it left out.
    /// </summary>
    public int Count => this.Days.Where(static day => day.IsInMonth).Sum(static day => day.Appointments.Count);

    // The month the calendar shows without being asked.
    private DateOnly ThisMonth => EventCalendarMonth.FirstOf(this.Today());

    /// <summary>
    /// Gives the id of an appointment's line on the calendar.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <returns>The id, such as <c>appointment-10001</c>.</returns>
    public static string LineId(AppointmentId id)
    {
        return "appointment-" + ListQuery.Number(id.Value);
    }

    /// <summary>
    /// Gives the id of the link to a day's whole list.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The id, such as <c>more-2026-12-28</c>.</returns>
    public static string MoreId(DateOnly day)
    {
        return "more-" + EventCalendarAddress.DayValue(day);
    }

    /// <summary>
    /// Gives the id of the link that adds an appointment on a day.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The id, such as <c>add-2026-12-28</c>.</returns>
    public static string AddId(DateOnly day)
    {
        return "add-" + EventCalendarAddress.DayValue(day);
    }

    /// <summary>
    /// Gives the ids of the links that may have opened the appointment in the side panel, the likeliest first: its
    /// line, and the link to its day's whole list, which stands for the line where the month has no room for it. The
    /// application's script gives the keyboard back to the first that is on the screen.
    /// </summary>
    /// <param name="opened">The appointment.</param>
    /// <returns>The ids, with a space between.</returns>
    public static string OpenersOf(AppointmentSingleResponse opened)
    {
        ArgumentNullException.ThrowIfNull(opened);
        return $"{LineId(opened.Id)} {MoreId(AppointmentTimes.DayOf(opened.Period))}";
    }

    /// <summary>
    /// Shows a month of appointments, with the side panel open when the address names an appointment or a day.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The calendar's card when HTMX asked for it, to swap into the page it already shows; the whole page
    /// otherwise.</returns>
    public async Task<IActionResult> OnGetAsync(CancellationToken cancellationToken)
    {
        AppointmentChoicesResponse choices = await this._appointments
            .ListChoicesAsync(cancellationToken)
            .ConfigureAwait(false);
        this.Owners = choices.Owners;
        this.OrganizationMatch = ComboSearch.Match(OrganizationList(choices), this.Input.Organization, chosenId: null);
        this.Shown = this.ReadView(choices);
        await this.ReadDaysAsync(cancellationToken).ConfigureAwait(false);
        await this.ReadPanelAsync(cancellationToken).ConfigureAwait(false);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            this.FilterFocused = HtmxHeaders.IsSentBy(this.Request, ClearFiltersId);
            return this.Partial(ChangedPartial, this);
        }

        this.Toast = TempDataToasts.Take(this.TempData, CalendarTarget);
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Suggests organizations for what is typed in the filter: those that appointments are with, by name or industry.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>The suggestions, for the panel under the input.</returns>
    public async Task<IActionResult> OnGetSuggestAsync(CancellationToken cancellationToken)
    {
        AppointmentChoicesResponse choices = await this._appointments
            .ListChoicesAsync(cancellationToken)
            .ConfigureAwait(false);
        ComboSuggestions suggestions =
            ComboSearch.Suggest(OrganizationList(choices), this.Input.Organization, chosenId: null);
        return this.Partial(SuggestionsPartial, suggestions);
    }

    /// <summary>
    /// Builds the query string of the view shown, with nothing in the side panel.
    /// </summary>
    /// <returns>The query string's values, leaving out every one that is the default.</returns>
    public Dictionary<string, string> RouteValues()
    {
        return CalendarQuery.Write(this.Shown, this.ThisMonth);
    }

    /// <summary>
    /// Builds the query string of another month, or of this one, narrowed as the view shown is.
    /// </summary>
    /// <param name="month">The month, or <see langword="null"/> for the one today is in.</param>
    /// <returns>The query string's values.</returns>
    public Dictionary<string, string> MonthRouteValues(DateOnly? month)
    {
        return CalendarQuery.Write(InMonth(this.Shown, month ?? this.ThisMonth), this.ThisMonth);
    }

    /// <summary>
    /// Builds the query string of the view shown with another kind kept.
    /// </summary>
    /// <param name="kind">The kind, or <see langword="null"/> for every kind.</param>
    /// <returns>The query string's values.</returns>
    public Dictionary<string, string> KindRouteValues(AppointmentKind? kind)
    {
        return CalendarQuery.Write(OfKind(this.Shown, kind), this.ThisMonth);
    }

    /// <summary>
    /// Builds the query string of the month shown, narrowed to nothing.
    /// </summary>
    /// <returns>The query string's values.</returns>
    public Dictionary<string, string> UnfilteredRouteValues()
    {
        return CalendarQuery.Write(new CalendarView { Month = this.Shown.Month }, this.ThisMonth);
    }

    /// <summary>
    /// Builds the query string of the view shown with another organization kept, for the matches a refused text offers.
    /// </summary>
    /// <param name="name">The organization's name.</param>
    /// <returns>The query string's values.</returns>
    public Dictionary<string, string> OrganizationRouteValues(string name)
    {
        Dictionary<string, string> values = this.RouteValues();
        values[CalendarQuery.OrganizationKey] = name;
        return values;
    }

    /// <summary>
    /// Builds the query string of the view shown with a day named: the day whose whole list the side panel shows, or the
    /// one a new appointment's form starts with.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The query string's values.</returns>
    public Dictionary<string, string> DayRouteValues(DateOnly day)
    {
        Dictionary<string, string> values = this.RouteValues();
        values[EventCalendarAddress.DayKey] = EventCalendarAddress.DayValue(day);
        return values;
    }

    /// <summary>
    /// Describes an appointment's line.
    /// </summary>
    /// <param name="appointment">The appointment.</param>
    /// <param name="prefix">What goes before the line's id where the appointment may have another line on the page, as
    /// in a day's whole list.</param>
    /// <returns>The line, for <c>_AppointmentLine</c>.</returns>
    public AppointmentLine LineFor(AppointmentSummary appointment, string prefix = "")
    {
        ArgumentNullException.ThrowIfNull(appointment);
        Dictionary<string, string> values = this.RouteValues();
        values[CalendarQuery.AppointmentKey] = ListQuery.Number(appointment.Id.Value);
        return new AppointmentLine
        {
            Appointment = appointment,
            Id = prefix + LineId(appointment.Id),
            PanelAddress = this.Url.Page(CalendarPage, values)
                ?? throw new InvalidOperationException("The calendar has no address."),
            IsCurrent = this.Opened?.Id == appointment.Id,
        };
    }

    /// <summary>
    /// Gives the day the culture starts its week.
    /// </summary>
    /// <returns>The day of the week.</returns>
    private static DayOfWeek FirstDay()
    {
        DateTimeFormatInfo format = CultureInfo.CurrentCulture.DateTimeFormat;
        return format.FirstDayOfWeek;
    }

    /// <summary>
    /// Makes the list the organization filter searches: those that appointments are with, each with its industry.
    /// </summary>
    /// <param name="choices">What the calendar can be narrowed to.</param>
    /// <returns>The list.</returns>
    private static ComboList OrganizationList(AppointmentChoicesResponse choices)
    {
        return new ComboList
        {
            Field = CalendarQuery.OrganizationKey,
            One = "organization",
            Several = "organizations",
            All =
            [
                .. choices.Organizations.Select(static choice => new ComboOption
                {
                    Id = choice.Organization.Id.Value,
                    Name = choice.Organization.Name.Value,
                    Detail = IndustryNames.Of(choice.Industry),
                }),
            ],
        };
    }

    /// <summary>
    /// Turns a view to another month.
    /// </summary>
    /// <param name="view">The view.</param>
    /// <param name="month">The month's first day.</param>
    /// <returns>The view of that month, narrowed as it was.</returns>
    private static CalendarView InMonth(CalendarView view, DateOnly month)
    {
        return view with { Month = month };
    }

    /// <summary>
    /// Keeps another kind in a view.
    /// </summary>
    /// <param name="view">The view.</param>
    /// <param name="kind">The kind, or <see langword="null"/> for every kind.</param>
    /// <returns>The view with that kind kept.</returns>
    private static CalendarView OfKind(CalendarView view, AppointmentKind? kind)
    {
        return view with { Kind = kind };
    }

    /// <summary>
    /// Gives the moment a day starts, by the office's clock.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>Its midnight.</returns>
    private static OfficeTime StartOf(DateOnly day)
    {
        return new OfficeTime(day.ToDateTime(TimeOnly.MinValue));
    }

    /// <summary>
    /// Gives today, by the office's clock.
    /// </summary>
    /// <returns>The day.</returns>
    private DateOnly Today()
    {
        return DateOnly.FromDateTime(this._clock.GetLocalNow().DateTime);
    }

    /// <summary>
    /// Turns the query string into a view. A value the page does not recognize narrows nothing, and without a month the
    /// calendar shows the one of the day whose list is open, or this one.
    /// </summary>
    /// <param name="choices">What the calendar can be narrowed to.</param>
    /// <returns>The view.</returns>
    private CalendarView ReadView(AppointmentChoicesResponse choices)
    {
        DateOnly day = EventCalendarAddress.ReadDay(this.Input.Day) ?? this.Today();
        bool isKind = Enum.TryParse(this.Input.Kind, ignoreCase: true, out AppointmentKind kind)
            && Enum.IsDefined(kind);
        long? chosen = this.OrganizationMatch.Chosen?.Id;
        return new CalendarView
        {
            Month = EventCalendarAddress.ReadMonth(this.Input.Month) ?? EventCalendarMonth.FirstOf(day),
            Kind = isKind ? kind : null,
            Owner = Array.Find(choices.Owners, owner => owner.Id.Value == this.Input.Owner),
            Organization = choices.Organizations
                .Select(static choice => choice.Organization)
                .FirstOrDefault(organization => organization.Id.Value == chosen),
        };
    }

    /// <summary>
    /// Reads the appointments of every day the month shows, those of the months beside it included, in one query, and
    /// puts each on its day.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>A task that completes when they are read.</returns>
    private async Task ReadDaysAsync(CancellationToken cancellationToken)
    {
        IReadOnlyList<DateOnly> days = EventCalendarMonth.Days(this.Shown.Month, FirstDay());
        AppointmentCollectionRequest request = new AppointmentCollectionRequest
        {
            Period = new OfficePeriod(StartOf(days[0]), StartOf(days[days.Count - 1].AddDays(1))),
            Kind = this.Shown.Kind,
            Organization = this.Shown.Organization?.Id,
            Owner = this.Shown.Owner?.Id,
        };
        AppointmentSummary[] found = await this._appointments
            .ListAsync(request, cancellationToken)
            .ConfigureAwait(false);

        // An appointment starts and ends on one day, so the day it starts is the only one it is on.
        ILookup<DateOnly, AppointmentSummary> byDay =
            found.ToLookup(static appointment => AppointmentTimes.DayOf(appointment.Period));
        DateOnly today = this.Today();
        this.Days =
        [
            .. days.Select(day => new AppointmentDay
            {
                Date = day,
                IsToday = day == today,
                IsInMonth = day.Month == this.Shown.Month.Month,
                Appointments = [.. byDay[day]],
            }),
        ];
    }

    /// <summary>
    /// Reads what the side panel shows, if the address names anything: an appointment, whatever the filters keep, or
    /// else a day that the month shows.
    /// </summary>
    /// <param name="cancellationToken">Signals that the browser has gone away.</param>
    /// <returns>A task that completes when it is read.</returns>
    private async Task ReadPanelAsync(CancellationToken cancellationToken)
    {
        if (this.Input.Appointment is long id)
        {
            this.Opened = await this._appointments
                .FindAsync(new AppointmentId(id), cancellationToken)
                .ConfigureAwait(false);
            return;
        }

        DateOnly? opened = EventCalendarAddress.ReadDay(this.Input.Day);
        this.OpenedDay = this.Days.FirstOrDefault(day => day.Date == opened);
    }
}
