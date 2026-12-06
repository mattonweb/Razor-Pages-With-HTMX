namespace HTMX.Test.Unit.Application.Web.Pages.Components.Toolbar;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.Toolbar;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Toolbar page, whose sample
/// list shows the projects in the view the query string names that its filter matches, counts each view's matches,
/// keeps each control's choice in the other's links, and answers HTMX with its card alone.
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
        IActionResult result = page.OnGet(null, null);

        // Assert (Then)
        Assert.AreEqual(
            (true, focused),
            (result is PageResult, page.HeadingFocused),
            "The whole page should come back, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that a filter and a view HTMX asked for from the sample list answer with the list's card
    /// alone, with both kept, and move no keyboard to the page's heading.
    /// </summary>
    [TestMethod]
    public void OnGet_PartialRequest_AnswersTheSampleListAlone()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet("pat", "archived");

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.SampleListPartial, "pat", RecordStatus.Archived, false),
            ((result as PartialViewResult)?.ViewName, page.Filter?.Value, page.Status, page.HeadingFocused),
            "HTMX should get the sample list alone, with its filter and view, and the heading left alone.");
    }

    /// <summary>
    /// Unit test to verify that the sample list holds the projects in the view the query string names whose name or
    /// lead contains its filter, in order of name: the active ones when the view is missing or one the list does not
    /// have, and every project in the view when the filter is missing or white space.
    /// </summary>
    /// <param name="filter">The filter, as typed.</param>
    /// <param name="status">The view, as sent.</param>
    /// <param name="expected">The rows' names, in order.</param>
    [TestMethod]
    [DataRow(null, null, "Atlas Compass Delta Falcon Harbor", DisplayName = "Neither, the active projects")]
    [DataRow("   ", "archived", "Beacon Ember Granite", DisplayName = "White space, the archived projects")]
    [DataRow("pat", null, "Atlas", DisplayName = "A lead's name, in the active projects")]
    [DataRow("PAT", "all", "Atlas Ember", DisplayName = "A lead's name in capitals, in all projects")]
    [DataRow("har", "all", "Harbor", DisplayName = "Part of a project's name, in all projects")]
    [DataRow("sam", "deleted", "Falcon", DisplayName = "An unknown view, the active projects")]
    [DataRow("atlas", "archived", "", DisplayName = "A project in another view, nothing")]
    public void OnGet_FilterAndStatusGiven_ShowsTheirRows(string? filter, string? status, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(filter, status);
        string names = string.Join(" ", page.Rows.Select(static row => row.Name));

        // Assert (Then)
        Assert.AreEqual(
            expected,
            names,
            "The rows should be the projects in the view asked for that the filter matches, in order of name.");
    }

    /// <summary>
    /// Unit test to verify that each segment counts the projects in its own view that the filter matches, so that the
    /// counts follow the filter.
    /// </summary>
    /// <param name="filter">The filter, as typed.</param>
    /// <param name="expected">The counts of Active, Archived and All, in that order.</param>
    [TestMethod]
    [DataRow(null, "5 3 8", DisplayName = "No filter, every project")]
    [DataRow("pat", "1 1 2", DisplayName = "A lead's name, that lead's projects")]
    [DataRow("zephyr", "0 0 0", DisplayName = "No match, none")]
    public void CountIn_FilterGiven_CountsEachViewsMatches(string? filter, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.OnGet(filter, null);
        RecordStatus[] views = [RecordStatus.Active, RecordStatus.Archived, RecordStatus.All];

        // Act (When)
        string counts = string.Join(" ", views.Select(page.CountIn));

        // Assert (Then)
        Assert.AreEqual(
            expected,
            counts,
            "Each segment should count the projects in its own view that the filter matches.");
    }

    /// <summary>
    /// Unit test to verify that only the current view's segment says it is current.
    /// </summary>
    [TestMethod]
    public void AriaCurrent_ArchivedShown_MarksOnlyArchived()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.OnGet(null, "archived");

        // Act (When)
        string active = page.AriaCurrent(RecordStatus.Active) ?? "none";
        string archived = page.AriaCurrent(RecordStatus.Archived) ?? "none";
        string all = page.AriaCurrent(RecordStatus.All) ?? "none";

        // Assert (Then)
        Assert.AreEqual(
            ("none", "page", "none"),
            (active, archived, all),
            "Only Archived's segment should say it is current.");
    }

    /// <summary>
    /// Unit test to verify that a segment's link keeps the filter and names its view, and that the default view's link
    /// names none, so that the page has one address for it.
    /// </summary>
    [TestMethod]
    public void SegmentRouteValues_FilterShown_KeepsTheFilter()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.OnGet("pat", "archived");
        RecordStatus[] views = [RecordStatus.Active, RecordStatus.Archived, RecordStatus.All];

        // Act (When)
        string links = string.Join(" | ", views.Select(view => Described(page.SegmentRouteValues(view))));

        // Assert (Then)
        Assert.AreEqual(
            "filter=pat | filter=pat status=archived | filter=pat status=all",
            links,
            "Each segment's link should keep the filter, and only the other views' links should name theirs.");
    }

    /// <summary>
    /// Unit test to verify that the Clear filter link keeps the view and leaves out the filter.
    /// </summary>
    /// <param name="status">The view shown, as sent.</param>
    /// <param name="expected">The link's query string values.</param>
    [TestMethod]
    [DataRow("archived", "status=archived", DisplayName = "Archived, kept")]
    [DataRow(null, "", DisplayName = "Active, the default, named by nothing")]
    public void ClearFilterRouteValues_FilterShown_KeepsTheView(string? status, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.OnGet("zephyr", status);

        // Act (When)
        string link = Described(page.ClearFilterRouteValues());

        // Assert (Then)
        Assert.AreEqual(
            expected,
            link,
            "Clear filter should keep the view and leave out the filter.");
    }

    /// <summary>
    /// Unit test to verify that the filter box takes the focus when HTMX sent the empty list's Clear filter, which is
    /// not in the list its answer draws, and not when another element in the card sent the request, such as
    /// a segment, nor when the browser followed Clear filter on its own.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="source">The HX-Source header HTMX sent, or <see langword="null"/> for none.</param>
    /// <param name="focused">Whether the filter box should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), "a#sample-clear-filter", true, DisplayName = "Clear filter, with HTMX")]
    [DataRow(nameof(HtmxRequest.Partial), "a#segment-all", false, DisplayName = "A segment, with HTMX")]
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
        page.OnGet(null, null);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.FilterFocused,
            "Only Clear filter, sent by HTMX, should put the keyboard in the filter box.");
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
            PageContext = PageRequests.Create(kind, "/Components/Toolbar/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    /// <summary>
    /// Writes a link's query string values as text, each key and value joined by an equals sign, in order of key.
    /// </summary>
    /// <param name="values">The values.</param>
    /// <returns>The values, a space apart.</returns>
    private static string Described(Dictionary<string, string> values)
    {
        return string.Join(" ", values.OrderBy(static pair => pair.Key, StringComparer.Ordinal).Select(Pair));
    }

    /// <summary>
    /// Writes one query string value as text.
    /// </summary>
    /// <param name="pair">The key and its value.</param>
    /// <returns>The key and the value, joined by an equals sign.</returns>
    private static string Pair(KeyValuePair<string, string> pair)
    {
        return $"{pair.Key}={pair.Value}";
    }

    #endregion Private Methods
}
