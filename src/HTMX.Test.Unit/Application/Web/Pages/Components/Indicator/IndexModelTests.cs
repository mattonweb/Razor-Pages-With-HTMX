namespace HTMX.Test.Unit.Application.Web.Pages.Components.Indicator;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Indicator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Indicator page, whose
/// inbox shows the notices its query string does not hide, counts them, and answers HTMX with the card alone, the
/// keyboard going on to the next Hide link.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a badge writes its count, and 99+ above 99.
    /// </summary>
    /// <param name="count">The count.</param>
    /// <param name="badge">What the badge should say.</param>
    [TestMethod]
    [DataRow(3, "3", DisplayName = "A small count")]
    [DataRow(99, "99", DisplayName = "The most counted")]
    [DataRow(128, "99+", DisplayName = "Above 99")]
    public void BadgeOf_ACount_WritesIt(int count, string badge)
    {
        // Arrange (Given)
        int counted = count;

        // Act (When)
        string written = IndexModel.BadgeOf(counted);

        // Assert (Then)
        Assert.AreEqual(
            badge,
            written,
            "The badge should write the count, and 99+ above 99.");
    }

    /// <summary>
    /// Unit test to verify that the page hides the notices its query string names, ignoring numbers it does not know
    /// and repeats, keeps them in the order they were hidden, and counts the rest in words.
    /// </summary>
    /// <param name="hidden">The query string's value, or <see langword="null"/>.</param>
    /// <param name="kept">The numbers hidden, as the page keeps them.</param>
    /// <param name="count">What the badge says to a screen reader.</param>
    [TestMethod]
    [DataRow(null, "", "4 notices", DisplayName = "Nothing hidden")]
    [DataRow("10003,10001", "10003,10001", "2 notices", DisplayName = "Two hidden, in their order")]
    [DataRow("10002,x,99,10002", "10002", "3 notices", DisplayName = "Unknown and repeated numbers ignored")]
    [DataRow("10001,10002,10003", "10001,10002,10003", "1 notice", DisplayName = "One left")]
    [DataRow("10001,10002,10003,10004", "10001,10002,10003,10004", "no notices", DisplayName = "None left")]
    public void OnGet_HiddenNotices_ShowsTheRest(string? hidden, string kept, string count)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(hidden);
        bool shownHidden = page.Shown.Any(notice => page.Hidden.Contains(notice.Id));

        // Assert (Then)
        Assert.AreEqual(
            (kept, count, false),
            (string.Join(",", page.Hidden), page.CountText, shownHidden),
            "The page should hide the notices named, in their order, and count the rest.");
    }

    /// <summary>
    /// Unit test to verify that HTMX asking for the card gets it alone, with the keyboard sent on from the link pressed.
    /// </summary>
    /// <param name="hidden">The query string's value, the notice just hidden last, or <see langword="null"/>.</param>
    /// <param name="focused">The id of the link that should take the keyboard.</param>
    [TestMethod]
    [DataRow("10002", "hide-10003", DisplayName = "To the next notice's link")]
    [DataRow("10004", "hide-10003", DisplayName = "To the one before, after the last")]
    [DataRow("10003,10002", "hide-10004", DisplayName = "Past the notices already hidden")]
    [DataRow("10001,10002,10003,10004", "show-all", DisplayName = "To Show all, with none left")]
    [DataRow(null, "hide-10001", DisplayName = "To the first link, after Show all")]
    public void OnGet_PartialRequest_AnswersTheCardWithTheNextLinkFocused(string? hidden, string focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet(hidden);
        string vary = page.Response.Headers.Vary.ToString();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.NoticesPartial, "HX-Request-Type", focused, false),
            ((result as PartialViewResult)?.ViewName, vary, page.FocusedId, page.HeadingFocused),
            "HTMX should get the card alone, varying by the request type, with the next link focused.");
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
        IActionResult result = page.OnGet("10002");

        // Assert (Then)
        Assert.AreEqual(
            (true, focused, null),
            (result is PageResult, page.HeadingFocused, page.FocusedId),
            "The whole page should come back with no link focused, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that a Hide link's address adds its notice after those already hidden.
    /// </summary>
    [TestMethod]
    public void HideRouteValues_ANotice_AddsItAfterThoseHidden()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.OnGet("10003");
        IndicatorNotice first = IndicatorNotices.All[0];

        // Act (When)
        Dictionary<string, string> values = page.HideRouteValues(first);

        // Assert (Then)
        Assert.AreEqual(
            "10003,10001",
            values[IndexModel.HiddenKey],
            "The link should hide its notice after those already hidden.");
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
            PageContext = PageRequests.Create(kind, "/Components/Indicator/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
