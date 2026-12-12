namespace HTMX.Test.Unit.Application.Web.Pages.Components.Calendar;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Calendar;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Time.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Calendar page, which
/// shows the month and the day chosen its query string names, from this month to the eleventh after it and from today
/// on, and answers HTMX with the card alone.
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
    /// Unit test to verify that the page keeps a day chosen only when it can be chosen: from today to the end of the
    /// last month that can be shown, and written as a day.
    /// </summary>
    /// <param name="day">The query string's value, or <see langword="null"/>.</param>
    /// <param name="chosen">The day kept, or an empty string for none.</param>
    [TestMethod]
    [DataRow(null, "", DisplayName = "None named, none")]
    [DataRow("2026-12-12", "2026-12-12", DisplayName = "Today, kept")]
    [DataRow("2026-12-20", "2026-12-20", DisplayName = "A day this month, kept")]
    [DataRow("2027-11-30", "2027-11-30", DisplayName = "The last day that can be chosen, kept")]
    [DataRow("2026-12-11", "", DisplayName = "Yesterday, none")]
    [DataRow("2027-12-01", "", DisplayName = "Past the last month, none")]
    [DataRow("20-12-2026", "", DisplayName = "Not a day, none")]
    public void OnGet_ADay_KeepsItOnlyWhenItCanBeChosen(string? day, string chosen)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(null, day);

        // Assert (Then)
        Assert.AreEqual(
            chosen,
            page.Chosen is { } kept ? IndexModel.DayValue(kept) : string.Empty,
            "The page should keep a day only when it can be chosen.");
    }

    /// <summary>
    /// Unit test to verify that the page shows the month its query string names, the nearest there is when it is out
    /// of range, and the chosen day's month, or this one, when it names none.
    /// </summary>
    /// <param name="month">The query string's month, or <see langword="null"/>.</param>
    /// <param name="day">The query string's day, or <see langword="null"/>.</param>
    /// <param name="shown">The month shown.</param>
    /// <param name="previous">Whether there should be a month before it.</param>
    /// <param name="next">Whether there should be a month after it.</param>
    [TestMethod]
    [DataRow(null, null, "2026-12", false, true, DisplayName = "None named, this month, the first")]
    [DataRow(null, "2027-03-04", "2027-03", true, true, DisplayName = "None named, the chosen day's")]
    [DataRow("2027-02", "2027-03-04", "2027-02", true, true, DisplayName = "One named, beside the chosen day")]
    [DataRow("2027-11", null, "2027-11", true, false, DisplayName = "The last")]
    [DataRow("2026-01", null, "2026-12", false, true, DisplayName = "Before the first, the first")]
    [DataRow("2029-05", null, "2027-11", true, false, DisplayName = "Past the last, the last")]
    [DataRow("May", null, "2026-12", false, true, DisplayName = "Not a month, this one")]
    public void OnGet_AMonth_ShowsItOrTheNearest(string? month, string? day, string shown, bool previous, bool next)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(month, day);

        // Assert (Then)
        Assert.AreEqual(
            (shown, previous, next),
            (page.Month.ToString("yyyy-MM", CultureInfo.InvariantCulture), page.HasPrevious, page.HasNext),
            "The page should show the month named, or the nearest, with a month before and after where there is one.");
    }

    /// <summary>
    /// Unit test to verify that HTMX asking for the card gets it alone, with the keyboard sent on only when the month
    /// link pressed has gone.
    /// </summary>
    /// <param name="month">The month asked for.</param>
    /// <param name="source">The HX-Source header HTMX sent.</param>
    /// <param name="focused">The id of the link that should take the keyboard, or <see langword="null"/>.</param>
    [TestMethod]
    [DataRow("2026-12", "a#calendar-previous", "calendar-next", DisplayName = "Previous to the first, to Next")]
    [DataRow("2027-11", "a#calendar-next", "calendar-previous", DisplayName = "Next to the last, to Previous")]
    [DataRow("2027-05", "a#calendar-next", null, DisplayName = "Next to a middle month, kept")]
    [DataRow("2026-12", "a#day-2026-12-20", null, DisplayName = "A day in the first month, kept")]
    public void OnGet_PartialRequest_AnswersTheCard(string month, string source, string? focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        IHeaderDictionary headers = page.Request.Headers;
        headers["HX-Source"] = source;

        // Act (When)
        IActionResult result = page.OnGet(month, null);
        string vary = page.Response.Headers.Vary.ToString();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.CardPartial, "HX-Request-Type", focused, false),
            ((result as PartialViewResult)?.ViewName, vary, page.FocusedId, page.HeadingFocused),
            "HTMX should get the card alone, varying by the request type, with the right link focused.");
    }

    /// <summary>
    /// Unit test to verify that the page loaded whole gets the whole page, no link focused, and its heading focused
    /// only when HTMX loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_WholePageRequest_AnswersThePage(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = page.OnGet("2026-12", null);

        // Assert (Then)
        Assert.AreEqual(
            (true, focused, null),
            (result is PageResult, page.HeadingFocused, page.FocusedId),
            "The whole page should come back with no link focused, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that a month's address keeps the day chosen, and names the month only where the view would
    /// not show it anyway.
    /// </summary>
    /// <param name="day">The day chosen, or <see langword="null"/>.</param>
    /// <param name="month">The month linked to.</param>
    /// <param name="values">The query string's values, as name=value separated by ampersands.</param>
    [TestMethod]
    [DataRow(null, "2026-12-01", "", DisplayName = "This month, none chosen, no query string")]
    [DataRow(null, "2027-01-01", "month=2027-01", DisplayName = "Another month, none chosen, the month")]
    [DataRow("2026-12-20", "2027-01-01", "day=2026-12-20&month=2027-01", DisplayName = "Another month, the day kept")]
    [DataRow("2027-01-05", "2027-01-01", "day=2027-01-05", DisplayName = "The chosen day's month, the day alone")]
    public void MonthRouteValues_AMonth_KeepsTheDayChosen(string? day, string month, string values)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.OnGet(null, day);

        // Act (When)
        Dictionary<string, string> route = page.MonthRouteValues(DateOnly.Parse(month, CultureInfo.InvariantCulture));

        // Assert (Then)
        Assert.AreEqual(
            values,
            string.Join("&", route.Select(static value => $"{value.Key}={value.Value}")),
            "The address should keep the day chosen and name the month only where it must.");
    }

    /// <summary>
    /// Unit test to verify that a day's link is named by its whole date, and today's says so after it.
    /// </summary>
    /// <param name="isToday">Whether the day is today.</param>
    /// <param name="label">The name it should have.</param>
    [TestMethod]
    [DataRow(false, "Sunday 20 December 2026", DisplayName = "Another day, the date")]
    [DataRow(true, "Sunday 20 December 2026, today", DisplayName = "Today, the date and today")]
    public void DayLabel_ADay_NamesItInWords(bool isToday, string label)
    {
        // Arrange (Given)
        CultureInfo culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
        CalendarDay day = new CalendarDay
        {
            Date = new DateOnly(2026, 12, 20),
            IsToday = isToday,
            IsChosen = false,
            IsAvailable = true,
        };

        // Act (When)
        string named;
        try
        {
            named = IndexModel.DayLabel(day);
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }

        // Assert (Then)
        Assert.AreEqual(
            label,
            named,
            "The day should be named by its whole date, and today say so.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, on the test's clock, with the metadata a partial answer needs.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        FakeTimeProvider clock = new FakeTimeProvider(Now);
        clock.SetLocalTimeZone(TimeZoneInfo.Utc);
        return new IndexModel(clock)
        {
            PageContext = PageRequests.Create(kind, "/Components/Calendar/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
