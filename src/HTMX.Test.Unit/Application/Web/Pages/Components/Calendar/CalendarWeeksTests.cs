namespace HTMX.Test.Unit.Application.Web.Pages.Components.Calendar;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Calendar;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="CalendarWeeks"/> class: the order of the columns,
/// how a month is laid out in weeks from the day the week starts on, and which days are today, chosen and choosable.
/// </summary>
[TestClass]
public sealed class CalendarWeeksTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the columns start on the day the week starts on and go round the week.
    /// </summary>
    /// <param name="firstDay">The day the week starts on.</param>
    /// <param name="columns">The columns' days, by their first two letters.</param>
    [TestMethod]
    [DataRow(DayOfWeek.Sunday, "Su,Mo,Tu,We,Th,Fr,Sa", DisplayName = "From Sunday")]
    [DataRow(DayOfWeek.Monday, "Mo,Tu,We,Th,Fr,Sa,Su", DisplayName = "From Monday")]
    [DataRow(DayOfWeek.Saturday, "Sa,Su,Mo,Tu,We,Th,Fr", DisplayName = "From Saturday")]
    public void Weekdays_AFirstDay_StartsTheColumnsOnIt(DayOfWeek firstDay, string columns)
    {
        // Arrange (Given)
        DayOfWeek first = firstDay;

        // Act (When)
        IReadOnlyList<DayOfWeek> weekdays = CalendarWeeks.Weekdays(first);

        // Assert (Then)
        Assert.AreEqual(
            columns,
            string.Join(",", weekdays.Select(static day => day.ToString()[..2])),
            "The columns should start on the first day and go round the week.");
    }

    /// <summary>
    /// Unit test to verify that a month is laid out in whole weeks, with empty cells before its first day and after its
    /// last, as many as the day the week starts on makes.
    /// </summary>
    /// <param name="year">The month's year.</param>
    /// <param name="month">The month.</param>
    /// <param name="firstDay">The day the week starts on.</param>
    /// <param name="weeks">How many weeks it should take.</param>
    /// <param name="before">How many empty cells should come before the first day.</param>
    /// <param name="after">How many empty cells should come after the last day.</param>
    [TestMethod]
    [DataRow(2026, 12, DayOfWeek.Sunday, 5, 2, 2, DisplayName = "December 2026 from Sunday, starting on a Tuesday")]
    [DataRow(2026, 12, DayOfWeek.Monday, 5, 1, 3, DisplayName = "December 2026 from Monday")]
    [DataRow(2026, 2, DayOfWeek.Sunday, 4, 0, 0, DisplayName = "February 2026 from Sunday, four whole weeks")]
    [DataRow(2027, 5, DayOfWeek.Sunday, 6, 6, 5, DisplayName = "May 2027 from Sunday, six weeks")]
    public void For_AMonth_LaysItOutInWholeWeeks(
        int year, int month, DayOfWeek firstDay, int weeks, int before, int after)
    {
        // Arrange (Given)
        DateOnly day = new DateOnly(year, month, 15);

        // Act (When)
        IReadOnlyList<CalendarWeek> laidOut = CalendarWeeks.For(day, firstDay, new DateOnly(2026, 1, 1), null);
        List<CalendarDay?> cells = [.. laidOut.SelectMany(static week => week.Days)];
        int leading = cells.TakeWhile(static cell => cell is null).Count();
        int trailing = Enumerable.Reverse(cells).TakeWhile(static cell => cell is null).Count();

        // Assert (Then)
        Assert.AreEqual(
            (weeks, true, before, after, new DateOnly(year, month, 1)),
            (laidOut.Count, laidOut.All(static week => week.Days.Count == 7), leading, trailing, cells[before]?.Date),
            "The month should take whole weeks of seven, its first day after the empty cells.");
    }

    /// <summary>
    /// Unit test to verify that today and the day chosen are marked, and that only days from today on can be chosen.
    /// </summary>
    [TestMethod]
    public void For_TodayAndADayChosen_MarksThem()
    {
        // Arrange (Given)
        DateOnly today = new DateOnly(2026, 12, 12);
        DateOnly chosen = new DateOnly(2026, 12, 20);

        // Act (When)
        IReadOnlyList<CalendarWeek> laidOut = CalendarWeeks.For(today, DayOfWeek.Sunday, today, chosen);
        List<CalendarDay> days = [.. laidOut.SelectMany(static week => week.Days).OfType<CalendarDay>()];
        string marked = string.Join(",", days.Where(static day => day.IsToday).Select(static day => day.Date.Day));
        string chosenDays = string.Join(",", days.Where(static day => day.IsChosen).Select(static day => day.Date.Day));
        int unavailable = days.Count(static day => !day.IsAvailable);
        int firstAvailable = days.First(static day => day.IsAvailable).Date.Day;

        // Assert (Then)
        Assert.AreEqual(
            (31, "12", "20", 11, 12),
            (days.Count, marked, chosenDays, unavailable, firstAvailable),
            "Today and the day chosen should be marked, and only the days before today be unavailable.");
    }

    /// <summary>
    /// Unit test to verify that a range marks its first and last day as chosen and the days between them as between.
    /// </summary>
    [TestMethod]
    public void For_ARange_MarksItsEndsAndTheDaysBetween()
    {
        // Arrange (Given)
        DateOnly today = new DateOnly(2026, 12, 12);
        DateOnly from = new DateOnly(2026, 12, 15);
        DateOnly to = new DateOnly(2026, 12, 18);

        // Act (When)
        IReadOnlyList<CalendarWeek> laidOut = CalendarWeeks.For(today, DayOfWeek.Sunday, today, from, to);
        List<CalendarDay> days = [.. laidOut.SelectMany(static week => week.Days).OfType<CalendarDay>()];
        string chosen = string.Join(",", days.Where(static day => day.IsChosen).Select(static day => day.Date.Day));
        string between = string.Join(",", days.Where(static day => day.IsBetween).Select(static day => day.Date.Day));

        // Assert (Then)
        Assert.AreEqual(
            ("15,18", "16,17"),
            (chosen, between),
            "The ends should be chosen, and only the days between them between.");
    }

    #endregion Public Methods
}
