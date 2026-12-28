namespace HTMX.Application.Web.Pages.Components.EventCalendar;

using System;
using System.Globalization;

/// <summary>
/// How an event calendar's month and day are written in the query string, and read from it. A value that is not one, or
/// is outside the years a calendar shows, is as good as none, so a mistyped address still shows a calendar.
/// </summary>
public static class EventCalendarAddress
{
    /// <summary>
    /// The query string name of the month shown, such as <c>2026-12</c>.
    /// </summary>
    public const string MonthKey = "month";

    /// <summary>
    /// The query string name of the day whose list is open, such as <c>2026-12-28</c>.
    /// </summary>
    public const string DayKey = "day";

    // The same whatever the culture.
    private const string MonthFormat = "yyyy-MM";
    private const string DayFormat = "yyyy-MM-dd";

    /// <summary>
    /// Gets the first month a calendar shows, so that Previous month comes to an end.
    /// </summary>
    public static DateOnly FirstMonth { get; } = new DateOnly(2000, 1, 1);

    /// <summary>
    /// Gets the last month a calendar shows.
    /// </summary>
    public static DateOnly LastMonth { get; } = new DateOnly(2099, 12, 1);

    /// <summary>
    /// Writes a month as the query string has it.
    /// </summary>
    /// <param name="month">Any day of the month.</param>
    /// <returns>The month, such as <c>2026-12</c>.</returns>
    public static string MonthValue(DateOnly month)
    {
        return month.ToString(MonthFormat, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Writes a day as the query string has it.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The day, such as <c>2026-12-28</c>.</returns>
    public static string DayValue(DateOnly day)
    {
        return day.ToString(DayFormat, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Says whether a day is in a month a calendar shows.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    public static bool HasDay(DateOnly day)
    {
        return day >= FirstMonth && day < LastMonth.AddMonths(1);
    }

    /// <summary>
    /// Reads a month from the query string.
    /// </summary>
    /// <param name="value">The value as sent, if any.</param>
    /// <returns>The month's first day, or <see langword="null"/>.</returns>
    public static DateOnly? ReadMonth(string? value)
    {
        return Read(value, MonthFormat);
    }

    /// <summary>
    /// Reads a day from the query string.
    /// </summary>
    /// <param name="value">The value as sent, if any.</param>
    /// <returns>The day, or <see langword="null"/>.</returns>
    public static DateOnly? ReadDay(string? value)
    {
        return Read(value, DayFormat);
    }

    /// <summary>
    /// Reads a date in one format, when it is in a month a calendar shows.
    /// </summary>
    /// <param name="value">The value as sent, if any.</param>
    /// <param name="format">The format.</param>
    /// <returns>The date, or <see langword="null"/>.</returns>
    private static DateOnly? Read(string? value, string format)
    {
        bool isDate = DateOnly.TryParseExact(
            value, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly date);
        return isDate && HasDay(date) ? date : null;
    }
}
