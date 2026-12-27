namespace HTMX.Test.Unit.Application.Web.Pages.Components.EventCalendar;

using System;
using System.Collections.Generic;
using System.Globalization;
using HTMX.Application.Web.Pages.Components.EventCalendar;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="EventCalendarMonth"/> and
/// <see cref="EventCalendarAddress"/> classes: the days a month draws, its lines, and how an address names a month and
/// a day.
/// </summary>
[TestClass]
public sealed class EventCalendarMonthTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a month is drawn in whole weeks, from the first day of the week its first day is in to
    /// the last of the week its last day is in.
    /// </summary>
    /// <param name="month">The month.</param>
    /// <param name="firstDay">The day a week starts on.</param>
    /// <param name="first">The first day drawn.</param>
    /// <param name="last">The last day drawn.</param>
    /// <param name="count">How many days are drawn.</param>
    [TestMethod]
    [DataRow("2026-12", DayOfWeek.Sunday, "2026-11-29", "2027-01-02", 35, DisplayName = "Days on both sides")]
    [DataRow("2026-12", DayOfWeek.Monday, "2026-11-30", "2027-01-03", 35, DisplayName = "Weeks from Monday")]
    [DataRow("2026-02", DayOfWeek.Sunday, "2026-02-01", "2026-02-28", 28, DisplayName = "Four whole weeks")]
    [DataRow("2026-08", DayOfWeek.Sunday, "2026-07-26", "2026-09-05", 42, DisplayName = "Six weeks")]
    public void Days_AMonth_AreWholeWeeks(string month, DayOfWeek firstDay, string first, string last, int count)
    {
        // Arrange (Given)
        DateOnly shown = DateOnly.ParseExact(month, "yyyy-MM", CultureInfo.InvariantCulture);

        // Act (When)
        IReadOnlyList<DateOnly> days = EventCalendarMonth.Days(shown, firstDay);

        // Assert (Then)
        Assert.AreEqual(
            (first, last, count),
            (EventCalendarAddress.DayValue(days[0]), EventCalendarAddress.DayValue(days[days.Count - 1]), days.Count),
            "The weeks should be whole, with the neighboring months' days where they need them.");
    }

    /// <summary>
    /// Unit test to verify that a day shows three lines at most, the third giving way to the link once there are more.
    /// </summary>
    /// <param name="events">How many events the day has.</param>
    /// <param name="lines">How many the month shows.</param>
    [TestMethod]
    [DataRow(0, 0, DisplayName = "None")]
    [DataRow(3, 3, DisplayName = "Three, all")]
    [DataRow(4, 2, DisplayName = "Four, two and the link")]
    [DataRow(9, 2, DisplayName = "Nine, two and the link")]
    public void LinesFor_ACount_LeavesRoomForTheLink(int events, int lines)
    {
        // Act (When)
        int shown = EventCalendarMonth.LinesFor(events);

        // Assert (Then)
        Assert.AreEqual(
            lines,
            shown,
            "The lines and the link together should take three lines at most.");
    }

    /// <summary>
    /// Unit test to verify that a day outside the month is drawn as one whatever is on it, and one in it by whether it
    /// has events.
    /// </summary>
    /// <param name="isInMonth">Whether the day is in the month.</param>
    /// <param name="events">How many events it has.</param>
    /// <param name="part">The part it is.</param>
    [TestMethod]
    [DataRow(true, 2, "day", DisplayName = "In the month, with events")]
    [DataRow(true, 0, "empty", DisplayName = "In the month, with none")]
    [DataRow(false, 2, "outside", DisplayName = "Outside it, with events")]
    [DataRow(false, 0, "outside", DisplayName = "Outside it, with none")]
    public void PartFor_ADay_FollowsItsMonthAndItsEvents(bool isInMonth, int events, string part)
    {
        // Act (When)
        string drawn = EventCalendarMonth.PartFor(isInMonth, events);

        // Assert (Then)
        Assert.AreEqual(
            part,
            drawn,
            "The list leaves out a day outside the month, and one with no events.");
    }

    /// <summary>
    /// Unit test to verify that an address names a month only when it is written as one and can be shown.
    /// </summary>
    /// <param name="value">The address's value, or <see langword="null"/>.</param>
    /// <param name="read">The month read, or <see langword="null"/> for none.</param>
    [TestMethod]
    [DataRow("2026-12", "2026-12", DisplayName = "A month")]
    [DataRow("2000-01", "2000-01", DisplayName = "The first")]
    [DataRow("2099-12", "2099-12", DisplayName = "The last")]
    [DataRow("1999-12", null, DisplayName = "Before the first")]
    [DataRow("2100-01", null, DisplayName = "Past the last")]
    [DataRow("2026-13", null, DisplayName = "Not a month")]
    [DataRow("2026-12-01", null, DisplayName = "A day")]
    [DataRow(null, null, DisplayName = "Nothing")]
    public void ReadMonth_AValue_ReadsOnlyAMonthThatCanBeShown(string? value, string? read)
    {
        // Act (When)
        DateOnly? month = EventCalendarAddress.ReadMonth(value);

        // Assert (Then)
        Assert.AreEqual(
            read,
            month is DateOnly shown ? EventCalendarAddress.MonthValue(shown) : null,
            "Only a month the calendar can show should be read.");
    }

    /// <summary>
    /// Unit test to verify that an address names a day only when it is written as one and is in a month that can be
    /// shown.
    /// </summary>
    /// <param name="value">The address's value.</param>
    /// <param name="read">The day read, or <see langword="null"/> for none.</param>
    [TestMethod]
    [DataRow("2026-12-16", "2026-12-16", DisplayName = "A day")]
    [DataRow("2099-12-31", "2099-12-31", DisplayName = "The last")]
    [DataRow("2100-01-01", null, DisplayName = "Past the last")]
    [DataRow("16-12-2026", null, DisplayName = "Written another way")]
    public void ReadDay_AValue_ReadsOnlyADayThatCanBeShown(string value, string? read)
    {
        // Act (When)
        DateOnly? day = EventCalendarAddress.ReadDay(value);

        // Assert (Then)
        Assert.AreEqual(
            read,
            day is DateOnly shown ? EventCalendarAddress.DayValue(shown) : null,
            "Only a day the calendar can show should be read.");
    }

    #endregion Public Methods
}
