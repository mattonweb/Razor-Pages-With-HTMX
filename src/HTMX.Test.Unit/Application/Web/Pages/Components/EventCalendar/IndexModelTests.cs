namespace HTMX.Test.Unit.Application.Web.Pages.Components.EventCalendar;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.EventCalendar;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Time.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Event calendar page, whose
/// sample shows the month and the day its query string names.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Private Fields

    // The server's clock in every test: Saturday 12 December 2026, in universal time.
    private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the sample shows the month named, or this one, and opens the day named when it
    /// is drawn.
    /// </summary>
    /// <param name="month">The query string's month, or <see langword="null"/>.</param>
    /// <param name="day">The query string's day, or <see langword="null"/>.</param>
    /// <param name="shown">The month shown.</param>
    /// <param name="opened">The day opened, or <see langword="null"/> for none.</param>
    [TestMethod]
    [DataRow(null, null, "2026-12", null, DisplayName = "Nothing named, this month")]
    [DataRow("2027-02", null, "2027-02", null, DisplayName = "A month")]
    [DataRow("2026-12", "2026-12-12", "2026-12", "2026-12-12", DisplayName = "A month and a day in it")]
    [DataRow("2026-12", "2026-02-01", "2026-12", null, DisplayName = "A day it does not draw")]
    public void OnGet_AMonthAndADay_ShowsThem(string? month, string? day, string shown, string? opened)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(month, day);
        string? open = page.Opened is EventCalendarSampleDay panel ? EventCalendarAddress.DayValue(panel.Date) : null;

        // Assert (Then)
        Assert.AreEqual(
            (shown, opened),
            (EventCalendarAddress.MonthValue(page.Month), open),
            "The sample should show the month and open the day.");
    }

    /// <summary>
    /// Unit test to verify that HTMX gets the sample's card alone, varying by the header that chooses.
    /// </summary>
    [TestMethod]
    public void OnGet_PartialRequest_AnswersTheCard()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet(null, null);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.MonthPartial, "HX-Request-Type", false),
            ((result as PartialViewResult)?.ViewName, page.Response.Headers.Vary.ToString(), page.HeadingFocused),
            "HTMX should get the card alone.");
    }

    /// <summary>
    /// Unit test to verify that every month has one open day with more events than a day has lines, so that the sample
    /// always shows the link to the rest.
    /// </summary>
    [TestMethod]
    public void Month_EveryMonthOfTwoYears_HasOneDayWithMoreThanItsLines()
    {
        // Arrange (Given)
        DateOnly first = new DateOnly(2026, 1, 1);

        // Act (When)
        int[] fullDays =
        [
            .. Enumerable.Range(0, 24).Select(offset => EventCalendarSamples
                .Month(first.AddMonths(offset), DayOfWeek.Sunday, first)
                .Count(static day => day.IsInMonth && day.Events.Count > EventCalendarMonth.MostLines)),
        ];

        // Assert (Then)
        Assert.IsTrue(
            fullDays.All(static count => count == 1),
            "Each month should have one open day: " + string.Join(", ", fullDays));
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the page as the framework would for one request.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        FakeTimeProvider clock = new FakeTimeProvider(Now);
        clock.SetLocalTimeZone(TimeZoneInfo.Utc);
        return new IndexModel(clock)
        {
            PageContext = PageRequests.Create(kind, "/Components/EventCalendar/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
