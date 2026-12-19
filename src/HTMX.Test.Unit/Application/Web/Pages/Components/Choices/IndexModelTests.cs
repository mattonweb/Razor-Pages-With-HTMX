namespace HTMX.Test.Unit.Application.Web.Pages.Components.Choices;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Choices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Choices page, whose sample
/// shows the rooms that have everything the query string chose, and answers HTMX with its card alone.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus when HTMX loaded the page, as a boosted link or Back
    /// does, and not when the browser loaded it on its own.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_LoadedByHtmx_FocusesTheHeading(string kind, bool focused)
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
    /// Unit test to verify that choices HTMX asked for from the sample answer with its card alone, the choices kept,
    /// and move no keyboard to the page's heading.
    /// </summary>
    [TestMethod]
    public void OnGet_PartialRequest_AnswersTheSampleAlone()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet(["video"]);
        string chosen = string.Join(" ", page.Chosen.Select(static feature => feature.Key));

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.SampleRoomsPartial, "video", false),
            ((result as PartialViewResult)?.ViewName, chosen, page.HeadingFocused),
            "HTMX should get the sample alone, with its choices, and the heading left alone.");
    }

    /// <summary>
    /// Unit test to verify that the choices are what the query string names, in the order they are shown, leaving out
    /// a value that names nothing a room may have.
    /// </summary>
    /// <param name="has">The values sent, a space apart, or an empty string for none.</param>
    /// <param name="expected">The keys chosen, in order.</param>
    [TestMethod]
    [DataRow("", "", DisplayName = "None")]
    [DataRow("video screen", "screen video", DisplayName = "Two, in the order shown")]
    [DataRow("screen piano", "screen", DisplayName = "An unknown value, left out")]
    public void OnGet_ValuesGiven_ChoosesTheKnownOnes(string has, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        string[] sent = has.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        // Act (When)
        page.OnGet(sent);
        string chosen = string.Join(" ", page.Chosen.Select(static feature => feature.Key));

        // Assert (Then)
        Assert.AreEqual(
            expected,
            chosen,
            "The choices should be the values the sample knows, in the order shown.");
    }

    /// <summary>
    /// Unit test to verify that the sample's rows are the rooms that have everything chosen, in order of name: every
    /// room when nothing is, and none when no room has it all.
    /// </summary>
    /// <param name="has">The values sent, a space apart, or an empty string for none.</param>
    /// <param name="expected">The rows' names, in order.</param>
    [TestMethod]
    [DataRow("", "Harbor Lantern Orchard Quarry Summit Willow", DisplayName = "Nothing chosen, every room")]
    [DataRow("screen", "Harbor Orchard Summit", DisplayName = "One choice, the rooms that have it")]
    [DataRow("screen step-free", "Harbor", DisplayName = "Two choices, the rooms that have both")]
    [DataRow("screen whiteboard video step-free", "", DisplayName = "Every choice, no room")]
    public void OnGet_ValuesGiven_ShowsTheRoomsThatHaveThemAll(string has, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        string[] sent = has.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        // Act (When)
        page.OnGet(sent);
        string names = string.Join(" ", page.Rows.Select(static row => row.Name));

        // Assert (Then)
        Assert.AreEqual(
            expected,
            names,
            "The rows should be the rooms that have everything chosen, in order of name.");
    }

    /// <summary>
    /// Unit test to verify that a choice says it is chosen only when the query string named it.
    /// </summary>
    [TestMethod]
    public void IsChosen_WhiteboardSent_MarksOnlyWhiteboard()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.OnGet(["whiteboard"]);

        // Act (When)
        string marked = string.Join(
            " ",
            ChoicesSamples.Features.Where(page.IsChosen).Select(static feature => feature.Key));

        // Assert (Then)
        Assert.AreEqual(
            "whiteboard",
            marked,
            "Only Whiteboard should be checked.");
    }

    /// <summary>
    /// Unit test to verify that the first choice takes the focus when HTMX sent the empty list's Clear choices, which
    /// is not in the card its answer draws, and not when a choice sent the request, nor when the browser followed
    /// Clear choices on its own.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="source">The HX-Source header HTMX sent, or <see langword="null"/> for none.</param>
    /// <param name="focused">Whether the first choice should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), "a#sample-clear-choices", true, DisplayName = "Clear choices, with HTMX")]
    [DataRow(nameof(HtmxRequest.Partial), "form", false, DisplayName = "A choice, with HTMX")]
    [DataRow(nameof(HtmxRequest.None), null, false, DisplayName = "Clear choices, without HTMX")]
    public void OnGet_EachSender_FocusesTheChoicesAfterClearChoicesAlone(string kind, string? source, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));
        IHeaderDictionary headers = page.Request.Headers;
        headers["HX-Source"] = source;

        // Act (When)
        page.OnGet(null);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.ChoicesFocused,
            "Only Clear choices, sent by HTMX, should put the keyboard on the first choice.");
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
            PageContext = PageRequests.Create(kind, "/Components/Choices/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
