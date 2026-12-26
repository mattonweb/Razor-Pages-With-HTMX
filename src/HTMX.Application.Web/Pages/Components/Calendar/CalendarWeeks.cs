namespace HTMX.Application.Web.Pages.Components.Calendar;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Lays a month out in weeks, as a calendar draws it: a week to a row, each starting on the day the culture starts its
/// week, with empty cells before the month's first day and after its last.
/// </summary>
public static class CalendarWeeks
{
    // The days in a week, and so the cells in a row.
    private const int Week = 7;

    /// <summary>
    /// Gives the days of the week in the order a calendar's columns show them.
    /// </summary>
    /// <param name="firstDay">The day the week starts on.</param>
    /// <returns>Seven days, starting with <paramref name="firstDay"/>.</returns>
    public static IReadOnlyList<DayOfWeek> Weekdays(DayOfWeek firstDay)
    {
        return [.. Enumerable.Range(0, Week).Select(offset => (DayOfWeek)(((int)firstDay + offset) % Week))];
    }

    /// <summary>
    /// Lays out the month a day falls in.
    /// </summary>
    /// <param name="month">Any day of the month.</param>
    /// <param name="firstDay">The day the week starts on.</param>
    /// <param name="today">Today: the first day that can be chosen.</param>
    /// <param name="chosen">The day chosen, or <see langword="null"/> when none is.</param>
    /// <returns>The month's weeks, in order.</returns>
    public static IReadOnlyList<CalendarWeek> For(DateOnly month, DayOfWeek firstDay, DateOnly today, DateOnly? chosen)
    {
        return For(month, firstDay, today, chosen, null);
    }

    /// <summary>
    /// Lays out the month a day falls in, with a range of days chosen.
    /// </summary>
    /// <param name="month">Any day of the month.</param>
    /// <param name="firstDay">The day the week starts on.</param>
    /// <param name="today">Today: the first day that can be chosen.</param>
    /// <param name="from">The range's first day, or <see langword="null"/> when none is chosen.</param>
    /// <param name="to">The range's last day, or <see langword="null"/> when none is chosen.</param>
    /// <returns>The month's weeks, in order.</returns>
    public static IReadOnlyList<CalendarWeek> For(
        DateOnly month,
        DayOfWeek firstDay,
        DateOnly today,
        DateOnly? from,
        DateOnly? to)
    {
        DateOnly first = new DateOnly(month.Year, month.Month, 1);
        int before = ((int)first.DayOfWeek - (int)firstDay + Week) % Week;
        int length = DateTime.DaysInMonth(first.Year, first.Month);
        int cells = (before + length + Week - 1) / Week * Week;
        return
        [
            .. Enumerable.Range(0, cells)
                .Select(cell => DayAt(first, cell - before, length, today, from, to))
                .Chunk(Week)
                .Select(static days => new CalendarWeek { Days = days }),
        ];
    }

    /// <summary>
    /// Gives the day in one cell of a month's layout, or nothing for a cell outside the month.
    /// </summary>
    /// <param name="first">The month's first day.</param>
    /// <param name="offset">How many days after the first the cell is; less than nought before it.</param>
    /// <param name="length">How many days the month has.</param>
    /// <param name="today">Today: the first day that can be chosen.</param>
    /// <param name="from">The day chosen, or a range's first, or <see langword="null"/>.</param>
    /// <param name="to">A range's last day, or <see langword="null"/>.</param>
    /// <returns>The day, or <see langword="null"/> for an empty cell.</returns>
    private static CalendarDay? DayAt(
        DateOnly first,
        int offset,
        int length,
        DateOnly today,
        DateOnly? from,
        DateOnly? to)
    {
        if (offset < 0 || offset >= length)
        {
            return null;
        }

        DateOnly date = first.AddDays(offset);
        return new CalendarDay
        {
            Date = date,
            IsToday = date == today,
            IsChosen = date == from || date == to,
            IsBetween = date > from && date < to,
            IsAvailable = date >= today,
        };
    }
}
