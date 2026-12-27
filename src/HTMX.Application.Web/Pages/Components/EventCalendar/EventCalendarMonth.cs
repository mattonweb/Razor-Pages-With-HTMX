namespace HTMX.Application.Web.Pages.Components.EventCalendar;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

/// <summary>
/// Lays out an event calendar's month: which days it shows, how many of a day's events have a line, and how a month and
/// a day are written in words. It knows nothing of the events themselves.
/// </summary>
public static class EventCalendarMonth
{
    /// <summary>
    /// The most lines a day has in the month. A day with more events shows one fewer, and "more" takes the last line.
    /// </summary>
    public const int MostLines = 3;

    // The days in a week.
    private const int Week = 7;

    /// <summary>
    /// Gives the first day of a day's month.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The first of its month.</returns>
    public static DateOnly FirstOf(DateOnly day)
    {
        return new DateOnly(day.Year, day.Month, 1);
    }

    /// <summary>
    /// Gives the days a month shows: whole weeks, so that the last days of the month before and the first of the month
    /// after fill the first and the last.
    /// </summary>
    /// <param name="month">Any day of the month.</param>
    /// <param name="firstDay">The day the week starts on.</param>
    /// <returns>The days, in order, seven to a week.</returns>
    public static IReadOnlyList<DateOnly> Days(DateOnly month, DayOfWeek firstDay)
    {
        DateOnly first = FirstOf(month);
        int before = ((int)first.DayOfWeek - (int)firstDay + Week) % Week;
        int length = DateTime.DaysInMonth(first.Year, first.Month);
        int days = (before + length + Week - 1) / Week * Week;
        return [.. Enumerable.Range(-before, days).Select(offset => first.AddDays(offset))];
    }

    /// <summary>
    /// Says how many of a day's events have a line of their own in the month.
    /// </summary>
    /// <param name="events">How many events the day has.</param>
    /// <returns>All of them when they fit; otherwise as many as leave a line for "more".</returns>
    public static int LinesFor(int events)
    {
        return events > MostLines ? MostLines - 1 : events;
    }

    /// <summary>
    /// Says which of the calendar's parts a day is: the list leaves out one with nothing on it, and one outside the
    /// month.
    /// </summary>
    /// <param name="isInMonth">Whether the day is in the month shown.</param>
    /// <param name="events">How many events the day has.</param>
    /// <returns>The part, as <see cref="EventCalendarTagHelper"/> names it.</returns>
    public static string PartFor(bool isInMonth, int events)
    {
        if (!isInMonth)
        {
            return "outside";
        }

        return events == 0 ? "empty" : "day";
    }

    /// <summary>
    /// Writes a month in words, such as "December 2026".
    /// </summary>
    /// <param name="month">Any day of the month.</param>
    /// <returns>The month and the year.</returns>
    public static string MonthName(DateOnly month)
    {
        return month.ToString("MMMM yyyy", CultureInfo.CurrentCulture);
    }

    /// <summary>
    /// Writes a day in full, as a screen reader reads it, such as "Monday 28 December 2026".
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The day in words.</returns>
    public static string DayName(DateOnly day)
    {
        return day.ToString("dddd d MMMM yyyy", CultureInfo.CurrentCulture);
    }

    /// <summary>
    /// Writes a day as the list shows it under the month's name, such as "Monday 28 December".
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The day in words, without its year.</returns>
    public static string ShortDayName(DateOnly day)
    {
        return day.ToString("dddd d MMMM", CultureInfo.CurrentCulture);
    }

    /// <summary>
    /// Gives a weekday's short name, such as "Mon", for a column.
    /// </summary>
    /// <param name="day">The day of the week.</param>
    /// <returns>The culture's short name.</returns>
    public static string WeekdayName(DayOfWeek day)
    {
        DateTimeFormatInfo format = CultureInfo.CurrentCulture.DateTimeFormat;
        return format.GetAbbreviatedDayName(day);
    }
}
