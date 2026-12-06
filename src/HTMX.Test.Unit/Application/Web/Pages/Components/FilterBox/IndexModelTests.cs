namespace HTMX.Test.Unit.Application.Web.Pages.Components.FilterBox;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.FilterBox;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Filter box page, whose
/// sample list shows the projects the filter in the query string matches and answers HTMX with its card alone.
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
    /// Unit test to verify that a filter HTMX sent as you typed answers with the sample list's card alone, narrowed by
    /// it, and moves no keyboard to the page's heading, since the keyboard is in the box.
    /// </summary>
    [TestMethod]
    public void OnGet_PartialRequest_AnswersTheSampleListAlone()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet("pat");

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.SampleListPartial, 2, false),
            ((result as PartialViewResult)?.ViewName, page.Rows.Count, page.HeadingFocused),
            "HTMX should get the sample list alone, narrowed by the filter, with the heading left alone.");
    }

    /// <summary>
    /// Unit test to verify that the list shows the projects whose name or lead contains the filter, however either is
    /// capitalized and with the filter's outer spaces ignored, and every project when there is no filter.
    /// </summary>
    /// <param name="filter">The filter, as typed.</param>
    /// <param name="expected">The filter as kept, and the names of the projects shown.</param>
    [TestMethod]
    [DataRow(null, "none: every project", DisplayName = "No filter, every project")]
    [DataRow("   ", "none: every project", DisplayName = "Only spaces, every project")]
    [DataRow("har", "har: Harbor", DisplayName = "Part of a project's name")]
    [DataRow("  PAT ", "PAT: Atlas Granite", DisplayName = "A lead's name, in capitals, with spaces round it")]
    [DataRow("an", "an: Falcon Granite Lantern Meadow", DisplayName = "In a name or in a lead's name")]
    [DataRow("zzz", "zzz: nothing", DisplayName = "Nothing matches")]
    public void OnGet_FilterGiven_ShowsTheProjectsItMatches(string? filter, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(filter);
        string shown = Describe(page);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            shown,
            "The list should show the projects the filter matches, or every project with no filter.");
    }

    /// <summary>
    /// Unit test to verify that the filter box takes the focus when HTMX sent the empty list's Clear filter, which is
    /// not in the list its answer draws, and not when another element in the card sent the request, such as
    /// the box itself, nor when the browser followed Clear filter on its own.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="source">The HX-Source header HTMX sent, or <see langword="null"/> for none.</param>
    /// <param name="focused">Whether the filter box should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), "a#sample-clear-filter", true, DisplayName = "Clear filter, with HTMX")]
    [DataRow(nameof(HtmxRequest.Partial), "input#sample-filter", false, DisplayName = "The filter box, with HTMX")]
    [DataRow(nameof(HtmxRequest.None), null, false, DisplayName = "Clear filter, without HTMX")]
    public void OnGet_EachSender_FocusesTheFilterBoxAfterClearFilterAlone(
        string kind,
        string? source,
        bool focused)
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
            page.FilterFocused,
            "Only Clear filter, sent by HTMX, should put the keyboard in the filter box.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Describes what the page shows: the filter as it kept it, and the projects in its list.
    /// </summary>
    /// <param name="page">The page, once it has answered.</param>
    /// <returns>The description, such as "pat: Atlas Granite", "none: every project" or "zzz: nothing".</returns>
    private static string Describe(IndexModel page)
    {
        string kept = page.Filter?.Value ?? "none";
        if (page.Rows.Count == FilterBoxSamples.All.Count)
        {
            return $"{kept}: every project";
        }

        if (page.Rows.Count == 0)
        {
            return $"{kept}: nothing";
        }

        return $"{kept}: {string.Join(" ", page.Rows.Select(static sample => sample.Name))}";
    }

    /// <summary>
    /// Makes the page for one request, with the metadata a partial answer needs.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        return new IndexModel
        {
            PageContext = PageRequests.Create(kind, "/Components/FilterBox/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
