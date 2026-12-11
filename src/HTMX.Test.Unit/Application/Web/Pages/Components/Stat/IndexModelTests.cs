namespace HTMX.Test.Unit.Application.Web.Pages.Components.Stat;

using System;
using System.Collections.Generic;
using System.Globalization;
using HTMX.Application.Web.Pages.Components.Stat;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Stat page, which shows
/// the figures for the period its query string names, answers HTMX with their card alone, and says in words how each
/// figure changed.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page reads the period from the query string, ignoring case, and falls back to the
    /// month for a missing or unknown one.
    /// </summary>
    /// <param name="period">The period, as the query string names it, or <see langword="null"/>.</param>
    /// <param name="expected">The period shown.</param>
    [TestMethod]
    [DataRow("week", StatPeriod.Week, DisplayName = "This week")]
    [DataRow("YEAR", StatPeriod.Year, DisplayName = "This year, in capitals")]
    [DataRow(null, StatPeriod.Month, DisplayName = "No period")]
    [DataRow("decade", StatPeriod.Month, DisplayName = "An unknown period")]
    public void OnGet_APeriod_ShowsItsFigures(string? period, StatPeriod expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(period);

        // Assert (Then)
        Assert.AreEqual(
            (expected, StatSamples.For(expected)),
            (page.Period, page.Figures),
            "The page should show the figures of the period the query string names.");
    }

    /// <summary>
    /// Unit test to verify that HTMX asking for the card gets it alone, with a cache told to keep it apart from the
    /// page, and that the heading is left alone.
    /// </summary>
    [TestMethod]
    public void OnGet_PartialRequest_AnswersTheCardAlone()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet("year");

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.FiguresPartial, "HX-Request-Type", false),
            ((result as PartialViewResult)?.ViewName, page.Response.Headers.Vary.ToString(), page.HeadingFocused),
            "HTMX should get the card alone, varying by the request type, with the heading left alone.");
    }

    /// <summary>
    /// Unit test to verify that the page loaded whole gets the whole page, its heading focused only when HTMX loaded it.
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
        IActionResult result = page.OnGet(null);

        // Assert (Then)
        Assert.AreEqual(
            (true, focused),
            (result is PageResult, page.HeadingFocused),
            "The whole page should come back, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that a period's view leaves the month out of its address, so the page's own stays plain.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <param name="expected">The query string's period, or an empty string for none.</param>
    [TestMethod]
    [DataRow(StatPeriod.Week, "week", DisplayName = "This week")]
    [DataRow(StatPeriod.Month, "", DisplayName = "This month, the page's own view")]
    [DataRow(StatPeriod.Year, "year", DisplayName = "This year")]
    public void PeriodRouteValues_APeriod_NamesItUnlessItIsTheMonth(StatPeriod period, string expected)
    {
        // Arrange (Given)
        Dictionary<string, string> values;

        // Act (When)
        values = IndexModel.PeriodRouteValues(period);
        string named = values.GetValueOrDefault(IndexModel.PeriodKey, string.Empty);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            named,
            "The period should be in the address unless it is the month.");
    }

    /// <summary>
    /// Unit test to verify that a figure's change is said in words, with the arrow that goes before it.
    /// </summary>
    /// <param name="figure">The figure.</param>
    /// <param name="before">The figure for the period before.</param>
    /// <param name="words">What the change should say.</param>
    /// <param name="arrow">The arrow, or an empty string for none.</param>
    [TestMethod]
    [DataRow(12, 9, "Up 3 on last month", "arrow-up", DisplayName = "A rise")]
    [DataRow(96, 110, "Down 14 on last month", "arrow-down", DisplayName = "A fall")]
    [DataRow(11, 11, "Same as last month", "", DisplayName = "No change")]
    [DataRow(2500, 1000, "Up 1,500 on last month", "arrow-up", DisplayName = "A rise in the thousands")]
    public void ChangeOf_AFigure_SaysItInWords(int figure, int before, string words, string arrow)
    {
        // Arrange (Given)
        StatSample sample = new StatSample { Label = "Notes written", Figure = figure, Before = before };
        CultureInfo culture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

        // Act (When)
        string said;
        try
        {
            said = IndexModel.ChangeOf(sample, StatPeriod.Month);
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }

        string drawn = IndexModel.ArrowOf(sample) ?? string.Empty;

        // Assert (Then)
        Assert.AreEqual(
            (words, arrow),
            (said, drawn),
            "The change should be said in words, with its arrow.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with the metadata a partial answer needs.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        return new IndexModel
        {
            PageContext = PageRequests.Create(kind, "/Components/Stat/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
