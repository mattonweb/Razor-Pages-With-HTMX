namespace HTMX.Application.Web.Pages.Components.EventCalendar;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Calendar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Event calendar page, at /components/event-calendar: a month of what is on at an invented hall, drawn by
/// <see cref="EventCalendarTagHelper"/>, which sits beside this page, so that the component is one folder. The month
/// shown and the day whose list is open are in the query string, so each is a view with its own address.
/// </summary>
/// <remarks>
/// The application's own calendar, /calendar, is the component at work: its lines open appointments, and it filters.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The view of the sample's month, alone in answer to HTMX or within the page.
    /// </summary>
    public const string MonthPartial = "_MonthExample";

    private readonly TimeProvider _clock;

    /// <summary>
    /// Initializes a new instance of the <see cref="IndexModel"/> class.
    /// </summary>
    /// <param name="clock">The server's clock, which says what today is.</param>
    public IndexModel(TimeProvider clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        this._clock = clock;
    }

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, since HTMX moves
    /// the keyboard nowhere itself, and not when it asked for the sample alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the first day of the month shown.
    /// </summary>
    public DateOnly Month { get; private set; }

    /// <summary>
    /// Gets the days of the week in the order the columns show them, starting on the day the culture starts its week.
    /// </summary>
    public IReadOnlyList<DayOfWeek> Weekdays { get; } = CalendarWeeks.Weekdays(FirstDay());

    /// <summary>
    /// Gets the days of the month shown, whole weeks of them.
    /// </summary>
    public IReadOnlyList<EventCalendarSampleDay> Days { get; private set; } = [];

    /// <summary>
    /// Gets the day whose list is open, or <see langword="null"/> when none is.
    /// </summary>
    public EventCalendarSampleDay? Opened { get; private set; }

    /// <summary>
    /// Gets how many events the month holds.
    /// </summary>
    public int Count => this.Days.Where(static day => day.IsInMonth).Sum(static day => day.Events.Count);

    /// <summary>
    /// Gives the id of the link to a day's whole list, which takes the keyboard back when the list closes.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The id, such as <c>more-2026-12-12</c>.</returns>
    public static string MoreId(DateOnly day)
    {
        return "more-" + EventCalendarAddress.DayValue(day);
    }

    /// <summary>
    /// Builds the query string of a month with no list open.
    /// </summary>
    /// <param name="month">Any day of the month.</param>
    /// <returns>The query string's values.</returns>
    public static Dictionary<string, string> MonthRouteValues(DateOnly month)
    {
        return new Dictionary<string, string>
        {
            [EventCalendarAddress.MonthKey] = EventCalendarAddress.MonthValue(month),
        };
    }

    /// <summary>
    /// Builds the query string of the month shown with one day's list open.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The query string's values.</returns>
    public Dictionary<string, string> DayRouteValues(DateOnly day)
    {
        Dictionary<string, string> values = MonthRouteValues(this.Month);
        values[EventCalendarAddress.DayKey] = EventCalendarAddress.DayValue(day);
        return values;
    }

    /// <summary>
    /// Shows a month, with a day's list open when the address names one: the sample alone when HTMX asked for it, and
    /// the whole page otherwise.
    /// </summary>
    /// <param name="month">The month, such as <c>2026-12</c>; this one when it is not a month.</param>
    /// <param name="day">The day, such as <c>2026-12-12</c>; one the month does not show opens nothing.</param>
    /// <returns>The sample for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet(
        [FromQuery(Name = EventCalendarAddress.MonthKey)] string? month,
        [FromQuery(Name = EventCalendarAddress.DayKey)] string? day)
    {
        DateOnly today = DateOnly.FromDateTime(this._clock.GetLocalNow().DateTime);
        this.Month = EventCalendarAddress.ReadMonth(month) ?? EventCalendarMonth.FirstOf(today);
        this.Days = EventCalendarSamples.Month(this.Month, FirstDay(), today);
        DateOnly? opened = EventCalendarAddress.ReadDay(day);
        this.Opened = this.Days.FirstOrDefault(shown => shown.Date == opened);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            return this.Partial(MonthPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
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
}
