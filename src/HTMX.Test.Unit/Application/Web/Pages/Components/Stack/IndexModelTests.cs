namespace HTMX.Test.Unit.Application.Web.Pages.Components.Stack;

using System;
using System.Collections.Generic;
using HTMX.Application.Web.Pages.Components.Stack;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Stack page, which shows
/// the tip its query string names on top of the edges of those to come, and answers HTMX with the stack alone.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page shows the tip its query string names, the nearest there is when it is out of
    /// range, says where the user is and how many tips wait.
    /// </summary>
    /// <param name="tip">The query string's value, or <see langword="null"/>.</param>
    /// <param name="number">The tip's number, as the page keeps it.</param>
    /// <param name="waiting">How many tips should wait under it.</param>
    /// <param name="place">Where the user is, in words.</param>
    [TestMethod]
    [DataRow(null, 1, 4, "Tip 1 of 5", DisplayName = "No tip named, the first")]
    [DataRow(3, 3, 2, "Tip 3 of 5", DisplayName = "The third")]
    [DataRow(5, 5, 0, "Tip 5 of 5", DisplayName = "The last, nothing waiting")]
    [DataRow(9, 5, 0, "Tip 5 of 5", DisplayName = "Past the last, the last")]
    [DataRow(-2, 1, 4, "Tip 1 of 5", DisplayName = "Before the first, the first")]
    public void OnGet_ATip_ShowsIt(int? tip, int number, int waiting, string place)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(tip);

        // Assert (Then)
        Assert.AreEqual(
            (number, waiting, place, StackTips.All[number - 1].Title),
            (page.Number, page.Waiting, page.Place, page.Tip.Title),
            "The page should show the tip named, or the nearest, and how many wait.");
    }

    /// <summary>
    /// Unit test to verify that HTMX asking for the stack gets it alone, with the keyboard sent on only when the link
    /// pressed has gone.
    /// </summary>
    /// <param name="tip">The tip asked for.</param>
    /// <param name="focused">The id of the link that should take the keyboard, or <see langword="null"/>.</param>
    [TestMethod]
    [DataRow(1, "tip-next", DisplayName = "The first, to Next")]
    [DataRow(3, null, DisplayName = "A middle tip, the link pressed kept")]
    [DataRow(5, "tip-again", DisplayName = "The last, to Start again")]
    public void OnGet_PartialRequest_AnswersTheStack(int tip, string? focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet(tip);
        string vary = page.Response.Headers.Vary.ToString();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.TipsPartial, "HX-Request-Type", focused, false),
            ((result as PartialViewResult)?.ViewName, vary, page.FocusedId, page.HeadingFocused),
            "HTMX should get the stack alone, varying by the request type, with the right link focused.");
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
        IActionResult result = page.OnGet(5);

        // Assert (Then)
        Assert.AreEqual(
            (true, focused, null),
            (result is PageResult, page.HeadingFocused, page.FocusedId),
            "The whole page should come back with no link focused, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that a tip's address names it, and the first tip's has no query string.
    /// </summary>
    /// <param name="number">The tip's number.</param>
    /// <param name="value">The query string's value, or an empty string for none.</param>
    [TestMethod]
    [DataRow(1, "", DisplayName = "The first, no query string")]
    [DataRow(4, "4", DisplayName = "The fourth, named")]
    public void TipRouteValues_ATip_NamesIt(int number, string value)
    {
        // Arrange (Given)
        int tip = number;

        // Act (When)
        Dictionary<string, string> values = IndexModel.TipRouteValues(tip);

        // Assert (Then)
        Assert.AreEqual(
            value,
            values.GetValueOrDefault(IndexModel.TipKey, string.Empty),
            "The address should name the tip, except the first.");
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
            PageContext = PageRequests.Create(kind, "/Components/Stack/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
