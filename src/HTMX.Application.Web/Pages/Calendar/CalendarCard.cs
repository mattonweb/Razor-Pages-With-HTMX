namespace HTMX.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.Calendar;
using HTMX.Application.Web.Pages.Components.ComboBox;
using HTMX.Application.Web.Pages.Components.EventCalendar;

/// <summary>
/// The calendar's card, as <c>_Calendar</c> draws it: a month of appointments, its filters and its side panel, with the
/// address each of its links leads to. The calendar's own page holds it, and so do the Calendar tabs of an
/// organization and of a contact, where it shows that record's appointments alone.
/// </summary>
public sealed class CalendarCard
{
    /// <summary>
    /// The id of the link that clears the filters, by which a page knows that the link sent a request.
    /// </summary>
    public const string ClearFiltersId = "calendar-clear-filters";

    /// <summary>
    /// Gets the Calendar tab that holds the card, or <see langword="null"/> on the calendar's own page.
    /// </summary>
    public CalendarTab? Tab { get; init; }

    /// <summary>
    /// Gets the view shown: the month, and what it is narrowed to.
    /// </summary>
    required public CalendarView Shown { get; init; }

    /// <summary>
    /// Gets the first day of the month the calendar shows without being asked.
    /// </summary>
    required public DateOnly ThisMonth { get; init; }

    /// <summary>
    /// Gets the days of the month shown, whole weeks of them, with their appointments.
    /// </summary>
    required public IReadOnlyList<AppointmentDay> Days { get; init; }

    /// <summary>
    /// Gets the owners the filter offers.
    /// </summary>
    required public IReadOnlyList<UserReference> Owners { get; init; }

    /// <summary>
    /// Gets what the organization filter's text came to: the organization it names, or why it names none.
    /// </summary>
    required public ComboMatch OrganizationMatch { get; init; }

    /// <summary>
    /// Gets what the organization filter shows: the name of the organization kept, or else what was typed.
    /// </summary>
    required public string OrganizationTyped { get; init; }

    /// <summary>
    /// Gets the appointment the side panel shows, or <see langword="null"/> when it shows none, or the one the address
    /// names has gone.
    /// </summary>
    public AppointmentSingleResponse? Opened { get; init; }

    /// <summary>
    /// Gets the day whose whole list the side panel shows, or <see langword="null"/> when it shows none.
    /// </summary>
    public AppointmentDay? OpenedDay { get; init; }

    /// <summary>
    /// Gets a value indicating whether the first filter takes the focus, as it does when HTMX sent Clear filters: the
    /// link is not in the calendar its answer draws.
    /// </summary>
    public bool FilterFocused { get; init; }

    /// <summary>
    /// Gets the days of the week in the order the columns show them, starting on the day the culture starts its week.
    /// </summary>
    public IReadOnlyList<DayOfWeek> Weekdays { get; } = CalendarWeeks.Weekdays(FirstWeekday());

    /// <summary>
    /// Gets the page that holds the card, which its links lead to.
    /// </summary>
    public string PageName => this.At([]).Page;

    /// <summary>
    /// Gets what HTMX replaces with its answer: the card itself or, on a tab, the tab's whole content, since the forms
    /// in the record's header post to the address and so must be drawn again whenever it changes.
    /// </summary>
    public string Target => this.Tab?.Target ?? "this";

    /// <summary>
    /// Gets a value indicating whether an appointment can be added: always, but on a tab whose record a new one
    /// cannot name.
    /// </summary>
    public bool CanAdd => this.Tab?.CanAdd ?? true;

    /// <summary>
    /// Gets a value indicating whether any filter is set, or was typed and refused, so that there is one to clear. A
    /// tab's record is not a filter.
    /// </summary>
    public bool IsFiltered =>
        this.Shown is not { Kind: null, Owner: null }
        || (this.Tab is null && this.Shown.Organization is not null)
        || this.OrganizationMatch.Refusal is not null;

    /// <summary>
    /// Gets how many appointments the month shown holds, those of the days beside it left out.
    /// </summary>
    public int Count => this.Days.Where(static day => day.IsInMonth).Sum(static day => day.Appointments.Count);

    /// <summary>
    /// Gives the day the culture starts its week.
    /// </summary>
    /// <returns>The day of the week.</returns>
    public static DayOfWeek FirstWeekday()
    {
        DateTimeFormatInfo format = CultureInfo.CurrentCulture.DateTimeFormat;
        return format.FirstDayOfWeek;
    }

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
    /// Builds the values of the page's address with no view in it, which the filters' form adds its own to.
    /// </summary>
    /// <returns>The values: none on the calendar's own page, and the record's identifier on a tab.</returns>
    public Dictionary<string, string> PageRouteValues()
    {
        return this.At([]).Values;
    }

    /// <summary>
    /// Builds the values of the view shown, with nothing in the side panel.
    /// </summary>
    /// <returns>The values, leaving out every one that is the default.</returns>
    public Dictionary<string, string> RouteValues()
    {
        return this.AddressOf(this.Shown);
    }

    /// <summary>
    /// Builds the values of another month, or of this one, narrowed as the view shown is.
    /// </summary>
    /// <param name="month">The month, or <see langword="null"/> for the one today is in.</param>
    /// <returns>The values.</returns>
    public Dictionary<string, string> MonthRouteValues(DateOnly? month)
    {
        return this.AddressOf(InMonth(this.Shown, month ?? this.ThisMonth));
    }

    /// <summary>
    /// Builds the values of the view shown with another kind kept.
    /// </summary>
    /// <param name="kind">The kind, or <see langword="null"/> for every kind.</param>
    /// <returns>The values.</returns>
    public Dictionary<string, string> KindRouteValues(AppointmentKind? kind)
    {
        return this.AddressOf(OfKind(this.Shown, kind));
    }

    /// <summary>
    /// Builds the values of the month shown, narrowed to nothing.
    /// </summary>
    /// <returns>The values.</returns>
    public Dictionary<string, string> UnfilteredRouteValues()
    {
        return this.AddressOf(new CalendarView { Month = this.Shown.Month });
    }

    /// <summary>
    /// Builds the values of the view shown with another organization kept, for the matches a refused text offers.
    /// </summary>
    /// <param name="name">The organization's name.</param>
    /// <returns>The values.</returns>
    public Dictionary<string, string> OrganizationRouteValues(string name)
    {
        return With(this.RouteValues(), CalendarQuery.OrganizationKey, name);
    }

    /// <summary>
    /// Builds the values of the view shown with a day's whole list in the side panel.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The values.</returns>
    public Dictionary<string, string> DayRouteValues(DateOnly day)
    {
        return With(this.RouteValues(), EventCalendarAddress.DayKey, EventCalendarAddress.DayValue(day));
    }

    /// <summary>
    /// Builds the values of the form for a new appointment, which keeps the view it starts from and goes back to.
    /// From a contact's tab it also names their organization, which the form starts with as it does with a filter's.
    /// </summary>
    /// <param name="day">The day it starts with, or <see langword="null"/> for no day in particular.</param>
    /// <returns>The values.</returns>
    public Dictionary<string, string> NewRouteValues(DateOnly? day)
    {
        Dictionary<string, string> values = this.FormValues();
        if (this.Tab is { Contact: not null } tab)
        {
            values[CalendarQuery.OrganizationKey] = tab.Organization.Name.Value;
        }

        return day is DateOnly chosen
            ? With(values, EventCalendarAddress.DayKey, EventCalendarAddress.DayValue(chosen))
            : values;
    }

    /// <summary>
    /// Builds the values of an action on the appointment in the side panel. The view they keep has the appointment open
    /// in it, which is how the action knows to come back here.
    /// </summary>
    /// <param name="opened">The appointment.</param>
    /// <returns>The values.</returns>
    public Dictionary<string, string> ActionRouteValues(AppointmentSingleResponse opened)
    {
        ArgumentNullException.ThrowIfNull(opened);
        string id = ListQuery.Number(opened.Id.Value);
        return With(With(this.FormValues(), CalendarQuery.AppointmentKey, id), "id", id);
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
        string id = ListQuery.Number(appointment.Id.Value);
        return new AppointmentLine
        {
            Appointment = appointment,
            Id = prefix + LineId(appointment.Id),
            Panel = new PageAddress
            {
                Page = this.PageName,
                Values = With(this.RouteValues(), CalendarQuery.AppointmentKey, id),
            },
            IsCurrent = this.Opened?.Id == appointment.Id,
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
    /// Adds a value to an address's.
    /// </summary>
    /// <param name="values">The address's values.</param>
    /// <param name="key">The value's name.</param>
    /// <param name="value">The value.</param>
    /// <returns>The values with it, as a copy.</returns>
    private static Dictionary<string, string> With(Dictionary<string, string> values, string key, string value)
    {
        return new Dictionary<string, string>(values) { [key] = value };
    }

    /// <summary>
    /// Builds the values that a form or an action opened from the card keeps the view in. On a tab they name the
    /// record as whose tab it is, since the form's own route may name an appointment.
    /// </summary>
    /// <returns>The values.</returns>
    private Dictionary<string, string> FormValues()
    {
        Dictionary<string, string> values = CalendarQuery.Write(this.Shown, this.ThisMonth);
        if (this.Tab?.Id is CalendarTabId tab)
        {
            values.Remove(CalendarQuery.OrganizationKey);
            values[tab.Key] = ListQuery.Number(tab.Record);
        }

        return values;
    }

    /// <summary>
    /// Builds the values of a view on the page that holds the card.
    /// </summary>
    /// <param name="view">The view.</param>
    /// <returns>The values.</returns>
    private Dictionary<string, string> AddressOf(CalendarView view)
    {
        return this.At(CalendarQuery.Write(view, this.ThisMonth)).Values;
    }

    /// <summary>
    /// Gives the address of the page that holds the card, with a view in it.
    /// </summary>
    /// <param name="view">The view's values.</param>
    /// <returns>The address.</returns>
    private PageAddress At(Dictionary<string, string> view)
    {
        return CalendarPlaces.At(this.Tab?.Id, view);
    }
}
