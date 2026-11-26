namespace HTMX.Test.Unit.Application.Web.Pages.Components.Grid;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.Grid;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Grid page, whose sample
/// grid sorts by the query string and answers HTMX with its card alone, and whose other grids show the active samples.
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
    /// Unit test to verify that a sort HTMX sent from the sample grid answers with the grid's card alone, sorted, and
    /// moves no keyboard to the page's heading.
    /// </summary>
    [TestMethod]
    public void OnGet_PartialRequest_AnswersTheSampleGridAlone()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet("items", "descending");

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.SampleGridPartial, GridSampleColumn.Items, SortDirection.Descending, false),
            ((result as PartialViewResult)?.ViewName, page.SortedBy, page.Direction, page.HeadingFocused),
            "HTMX should get the sample grid alone, sorted as it asked, with the heading left alone.");
    }

    /// <summary>
    /// Unit test to verify that the sample grid's rows come in the order the query string asks for, each column its
    /// natural way when no direction is given, and by name when the column is missing or one the grid does not have.
    /// </summary>
    /// <param name="sort">The column, as sent.</param>
    /// <param name="direction">The direction, as sent.</param>
    /// <param name="expected">The rows' first names, in order.</param>
    [TestMethod]
    [DataRow(null, null, "Alex Casey Drew Jordan Pat", DisplayName = "No sort, by name")]
    [DataRow("name", "descending", "Pat Jordan Drew Casey Alex", DisplayName = "By name, Z to A")]
    [DataRow("updated", null, "Pat Alex Drew Jordan Casey", DisplayName = "By update, newest first")]
    [DataRow("updated", "ascending", "Casey Jordan Drew Alex Pat", DisplayName = "By update, oldest first")]
    [DataRow("ITEMS", null, "Drew Pat Alex Casey Jordan", DisplayName = "By items in capitals, most first")]
    [DataRow("items", "ascending", "Jordan Casey Alex Pat Drew", DisplayName = "By items, fewest first")]
    [DataRow("email", "sideways", "Alex Casey Drew Jordan Pat", DisplayName = "Unknown, by name")]
    public void OnGet_SortGiven_OrdersTheRows(string? sort, string? direction, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(sort, direction);
        IEnumerable<string> names = page.Rows.Select(static row => row.Name.Split(' ')[0]);
        string order = string.Join(" ", names);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            order,
            "The rows should come in the order asked for.");
    }

    /// <summary>
    /// Unit test to verify that the sorted column's header link turns the order round and says how it is sorted, and
    /// that another column's link sorts by it its natural way and says nothing.
    /// </summary>
    [TestMethod]
    public void SortRouteValues_SortedByName_TurnsNameRoundAndSortsOthersNaturally()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.OnGet(null, null);

        // Act (When)
        Dictionary<string, string> name = page.SortRouteValues(GridSampleColumn.Name);
        Dictionary<string, string> items = page.SortRouteValues(GridSampleColumn.Items);
        string nameSort = page.AriaSort(GridSampleColumn.Name) ?? "none";
        string itemsSort = page.AriaSort(GridSampleColumn.Items) ?? "none";

        // Assert (Then)
        Assert.AreEqual(
            ("name", "descending", "items", "descending", "ascending", "none"),
            (name["sort"], name["dir"], items["sort"], items["dir"], nameSort, itemsSort),
            "Name's link should turn its order round and say it is sorted, and Items' should sort the most first.");
    }

    /// <summary>
    /// Unit test to verify that the grids with a selection column and read-only show only the active samples, in order
    /// of name.
    /// </summary>
    [TestMethod]
    public void ActiveSamples_Read_HoldsOnlyTheActiveInOrderOfName()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        string names = string.Join(", ", page.ActiveSamples.Select(static sample => sample.Name));

        // Assert (Then)
        Assert.AreEqual(
            "Alex Placeholder, Drew Stub, Pat Example",
            names,
            "Only the active samples should be shown, in order of name.");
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
            PageContext = PageRequests.Create(kind, "/Components/Grid/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
