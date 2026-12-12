namespace HTMX.Application.Web.Pages.Components.Calendar;

using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Calendar page, at /components/calendar: a day chosen for an invented call back, from a calendar drawn by
/// <see cref="CalendarTagHelper"/>, which sits beside this page, so that the component is one folder. The month shown
/// and the day chosen are in the query string, so each is a view with its own address.
/// </summary>
/// <remarks>
/// Previous month, Next month and each day ask for the page at another month or day. HTMX asks for the card alone,
/// replaces it and pushes the address; the keyboard stays on the link pressed, which keeps its id, unless the link has
/// gone. Without HTMX the links load the whole page. A day can be chosen from today to the end of the eleventh month
/// after this one.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The query string name of the month shown, such as <c>2026-12</c>.
    /// </summary>
    public const string MonthKey = "month";

    /// <summary>
    /// The query string name of the day chosen, such as <c>2026-12-15</c>.
    /// </summary>
    public const string DayKey = "day";

    /// <summary>
    /// The partial view that draws the card with the calendar, alone in answer to HTMX or within the page.
    /// </summary>
    public const string CardPartial = "_CallBack";

    /// <summary>
    /// The id of the link to the month before.
    /// </summary>
    public const string PreviousId = "calendar-previous";

    /// <summary>
    /// The id of the link to the month after.
    /// </summary>
    public const string NextId = "calendar-next";

    /// <summary>
    /// How many months after this one can be shown.
    /// </summary>
    public const int MonthsAhead = 11;

    // How the month and the day are written in the query string, whatever the culture.
    private const string MonthFormat = "yyyy-MM";

    private const string DayFormat = "yyyy-MM-dd";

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
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself, and not when it asked for the card alone.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets today, by the server's clock.
    /// </summary>
    public DateOnly Today { get; private set; }

    /// <summary>
    /// Gets the first day of the month shown.
    /// </summary>
    public DateOnly Month { get; private set; }

    /// <summary>
    /// Gets the day chosen, or <see langword="null"/> when none is.
    /// </summary>
    public DateOnly? Chosen { get; private set; }

    /// <summary>
    /// Gets the days of the week in the order the calendar's columns show them, starting on the day the culture starts
    /// its week.
    /// </summary>
    public IReadOnlyList<DayOfWeek> Weekdays { get; } =
        CalendarWeeks.Weekdays(CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek);

    /// <summary>
    /// Gets the weeks of the month shown.
    /// </summary>
    public IReadOnlyList<CalendarWeek> Weeks { get; private set; } = [];

    /// <summary>
    /// Gets a value indicating whether there is a month before the one shown that can be shown: none before this one.
    /// </summary>
    public bool HasPrevious => this.Month > FirstOfMonth(this.Today);

    /// <summary>
    /// Gets a value indicating whether there is a month after the one shown that can be shown.
    /// </summary>
    public bool HasNext => this.Month < FirstOfMonth(this.Today).AddMonths(MonthsAhead);

    /// <summary>
    /// Gets the month shown in words, such as "December 2026".
    /// </summary>
    public string MonthName => this.Month.ToString("MMMM yyyy", CultureInfo.CurrentCulture);

    /// <summary>
    /// Gets the day chosen in words, or "Not set" when none is.
    /// </summary>
    public string ChosenName => this.Chosen is { } chosen ? DayName(chosen) : "Not set";

    /// <summary>
    /// Gets the id of the link that takes the keyboard when HTMX swaps the card in, or <see langword="null"/> when the
    /// link pressed is still there: Next month when Previous month has gone, and Previous month when Next month has.
    /// </summary>
    public string? FocusedId { get; private set; }

    /// <summary>
    /// Writes a day in words, as a calendar names it, such as "Tuesday 15 December 2026".
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The day in words.</returns>
    public static string DayName(DateOnly day)
    {
        return day.ToString("dddd d MMMM yyyy", CultureInfo.CurrentCulture);
    }

    /// <summary>
    /// Names a day's link, as a screen reader reads it: the day in words, and for today ", today" after it.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The name, such as "Saturday 12 December 2026, today".</returns>
    public static string DayLabel(CalendarDay day)
    {
        ArgumentNullException.ThrowIfNull(day);
        string name = DayName(day.Date);
        return day.IsToday ? name + ", today" : name;
    }

    /// <summary>
    /// Gives the id of a day's link, which stays the same when the calendar is drawn again, so that the keyboard stays
    /// on it.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The id, such as <c>day-2026-12-15</c>.</returns>
    public static string DayId(DateOnly day)
    {
        return "day-" + DayValue(day);
    }

    /// <summary>
    /// Writes a day as the query string and the script have it, such as <c>2026-12-15</c>.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The day, whatever the culture.</returns>
    public static string DayValue(DateOnly day)
    {
        return day.ToString(DayFormat, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Builds the query string of the view with a day chosen, which shows that day's month.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The query string's values.</returns>
    public static Dictionary<string, string> DayRouteValues(DateOnly day)
    {
        return new Dictionary<string, string> { [DayKey] = DayValue(day) };
    }

    /// <summary>
    /// Builds the query string of the view at another month, keeping the day chosen; the month is left out where the
    /// view would show it anyway.
    /// </summary>
    /// <param name="month">The month's first day.</param>
    /// <returns>The query string's values.</returns>
    public Dictionary<string, string> MonthRouteValues(DateOnly month)
    {
        Dictionary<string, string> values = this.Chosen is { } chosen ? DayRouteValues(chosen) : [];
        if (month != this.DefaultMonth())
        {
            values[MonthKey] = month.ToString(MonthFormat, CultureInfo.InvariantCulture);
        }

        return values;
    }

    /// <summary>
    /// Shows a month with a day chosen: the card alone when HTMX asked for it, and the whole page otherwise.
    /// </summary>
    /// <param name="month">The month, such as <c>2026-12</c>; one out of range is the nearest there is, and none, or
    /// one that is not a month, is the chosen day's month, or this one.</param>
    /// <param name="day">The day chosen, such as <c>2026-12-15</c>; one that cannot be chosen is none.</param>
    /// <returns>The card for HTMX; the whole page otherwise.</returns>
    public IActionResult OnGet([FromQuery(Name = MonthKey)] string? month, [FromQuery(Name = DayKey)] string? day)
    {
        this.Today = DateOnly.FromDateTime(this._clock.GetLocalNow().DateTime);
        this.Chosen = this.ChoosableDay(day);
        this.Month = this.ShownMonth(month);
        this.Weeks = CalendarWeeks.For(
            this.Month, CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek, this.Today, this.Chosen);

        // One URL answers with two different bodies, so a cache must keep them apart by the header that chooses.
        HtmxHeaders.VaryByRequestType(this.Response);
        if (HtmxHeaders.IsPartialRequest(this.Request))
        {
            this.FocusedId = this.NextFocus();
            return this.Partial(CardPartial, this);
        }

        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        return this.Page();
    }

    /// <summary>
    /// Gives the first day of a day's month.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The first of its month.</returns>
    private static DateOnly FirstOfMonth(DateOnly day)
    {
        return new DateOnly(day.Year, day.Month, 1);
    }

    /// <summary>
    /// Reads the day chosen from the query string, keeping it only when it can be chosen: from today to the end of
    /// the last month that can be shown.
    /// </summary>
    /// <param name="day">The query string's value.</param>
    /// <returns>The day, or <see langword="null"/>.</returns>
    private DateOnly? ChoosableDay(string? day)
    {
        if (!DateOnly.TryParseExact(
            day, DayFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date))
        {
            return null;
        }

        DateOnly end = FirstOfMonth(this.Today).AddMonths(MonthsAhead + 1);
        return date >= this.Today && date < end ? date : null;
    }

    /// <summary>
    /// Reads the month shown from the query string, the nearest that can be shown when it is out of range.
    /// </summary>
    /// <param name="month">The query string's value.</param>
    /// <returns>The month's first day.</returns>
    private DateOnly ShownMonth(string? month)
    {
        if (!DateOnly.TryParseExact(
            month, MonthFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly first))
        {
            return this.DefaultMonth();
        }

        DateOnly earliest = FirstOfMonth(this.Today);
        DateOnly latest = earliest.AddMonths(MonthsAhead);
        return DateOnly.FromDayNumber(Math.Clamp(first.DayNumber, earliest.DayNumber, latest.DayNumber));
    }

    /// <summary>
    /// Gives the month shown when the query string names none: the chosen day's, or this one.
    /// </summary>
    /// <returns>The month's first day.</returns>
    private DateOnly DefaultMonth()
    {
        return FirstOfMonth(this.Chosen ?? this.Today);
    }

    /// <summary>
    /// Picks the link that takes the keyboard once the card is swapped in, when the month link pressed has gone.
    /// </summary>
    /// <returns>The link's id, or <see langword="null"/> when the one pressed is still there.</returns>
    private string? NextFocus()
    {
        if (!this.HasPrevious && HtmxHeaders.IsSentBy(this.Request, PreviousId))
        {
            return NextId;
        }

        return !this.HasNext && HtmxHeaders.IsSentBy(this.Request, NextId) ? PreviousId : null;
    }
}
