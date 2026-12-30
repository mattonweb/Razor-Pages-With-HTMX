namespace HTMX.Test.Unit.Application.Web.Pages.Components.Grid;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components;
using HTMX.Application.Web.Pages.Components.Grid;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using GridPage = HTMX.Application.Web.Pages.Components.Grid.IndexModel;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="GridPage"/> class: the Grid page, whose sample
/// grid sorts by the query string and answers HTMX with its card alone, whose other grids show the active samples, and
/// whose stock grid's rows each save how many of an item are on hand, with HTMX and without it.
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
        GridPage page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = page.OnGet(null, null, null);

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
        GridPage page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet("items", "descending", null);

        // Assert (Then)
        Assert.AreEqual(
            (GridPage.SampleGridPartial, GridSampleColumn.Items, SortDirection.Descending, false),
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
    [DataRow("group", null, "Alex Drew Casey Pat Jordan", DisplayName = "By group, A to Z")]
    [DataRow("group", "descending", "Jordan Casey Pat Alex Drew", DisplayName = "By group, Z to A")]
    [DataRow("status", null, "Alex Drew Pat Jordan Casey", DisplayName = "By status, active first")]
    [DataRow("status", "descending", "Casey Jordan Alex Drew Pat", DisplayName = "By status, archived first")]
    [DataRow("updated", null, "Pat Alex Drew Jordan Casey", DisplayName = "By update, newest first")]
    [DataRow("updated", "ascending", "Casey Jordan Drew Alex Pat", DisplayName = "By update, oldest first")]
    [DataRow("ITEMS", null, "Drew Pat Alex Casey Jordan", DisplayName = "By items in capitals, most first")]
    [DataRow("items", "ascending", "Jordan Casey Alex Pat Drew", DisplayName = "By items, fewest first")]
    [DataRow("email", "sideways", "Alex Casey Drew Jordan Pat", DisplayName = "Unknown, by name")]
    public void OnGet_SortGiven_OrdersTheRows(string? sort, string? direction, string expected)
    {
        // Arrange (Given)
        GridPage page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(sort, direction, null);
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
        GridPage page = CreatePage(HtmxRequest.None);
        page.OnGet(null, null, null);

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
        GridPage page = CreatePage(HtmxRequest.None);

        // Act (When)
        string names = string.Join(", ", page.ActiveSamples.Select(static sample => sample.Name));

        // Assert (Then)
        Assert.AreEqual(
            "Alex Placeholder, Drew Stub, Pat Example",
            names,
            "Only the active samples should be shown, in order of name.");
    }

    /// <summary>
    /// Unit test to verify that the page draws a stock row for every item, its field showing the count on hand, and
    /// that each row's form posts with its item's number and the sample grid's sort, left out when it is the default.
    /// </summary>
    /// <param name="sort">The column, as sent.</param>
    /// <param name="expected">The first row's address values.</param>
    [TestMethod]
    [DataRow(null, "item=10001", DisplayName = "The default sort")]
    [DataRow("items", "sort=items&dir=descending&item=10001", DisplayName = "Sorted by items")]
    public void OnGet_StockGrid_DrawsEveryRowWithItsAddress(string? sort, string expected)
    {
        // Arrange (Given)
        GridPage page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(sort, null, null);
        IEnumerable<string> route = page.StockRows[0].SaveRoute.Select(static pair => $"{pair.Key}={pair.Value}");

        // Assert (Then)
        Assert.AreEqual(
            (4, "120", "3", expected),
            (page.StockRows.Length, page.StockRows[0].Value, page.StockRows[3].Value, string.Join("&", route)),
            "The page should draw every item's row, each posting with its item and the page's sort.");
    }

    /// <summary>
    /// Unit test to verify that a count HTMX sent is saved, and the answer is the row as saved and a toast that says
    /// how many are on hand.
    /// </summary>
    [TestMethod]
    public void OnPostSave_CountedByHtmx_AnswersTheRowAndAToast()
    {
        // Arrange (Given)
        StockShelf shelf = new StockShelf();
        GridPage page = CreatePage(HtmxRequest.Partial, shelf);
        page.Input = new StockInput { OnHand = 15 };

        // Act (When)
        IActionResult result = page.OnPostSave(10003, null, null);
        string? view = (result as PartialViewResult)?.ViewName;

        // Assert (Then)
        Assert.AreEqual(
            ("_StockSampleSaved", "15", "Mock mugs: 15 on hand.", 15),
            (view, page.SavedRow?.Value, page.Toast?.Message, shelf.Find(10003)?.OnHand),
            "The count should be saved, and HTMX get the row and the toast.");
    }

    /// <summary>
    /// Unit test to verify that a count sent without HTMX is saved and redirected back to the page, at the stock grid
    /// and sorted as it was, the toast left in TempData for it, so that refreshing the page does not post again.
    /// </summary>
    [TestMethod]
    public void OnPostSave_CountedWithoutHtmx_RedirectsToTheGridWithTheToast()
    {
        // Arrange (Given)
        GridPage page = CreatePage(HtmxRequest.None);
        page.Input = new StockInput { OnHand = 1 };

        // Act (When)
        RedirectToPageResult? redirect = page.OnPostSave(10004, "updated", "ascending") as RedirectToPageResult;

        // Assert (Then)
        Assert.AreEqual(
            ("stock", "updated", "ascending"),
            (redirect?.Fragment, redirect?.RouteValues?["sort"], redirect?.RouteValues?["dir"]),
            "The browser should be sent back to the stock grid, with the sample grid sorted as it was.");
        Assert.AreEqual(
            "Dummy desk lamps: 1 on hand.",
            page.TempData["ToastMessage"],
            "The toast should wait in TempData for the page.");
    }

    /// <summary>
    /// Unit test to verify that a refused count answers 422 with its row showing what was posted and the message,
    /// alone for HTMX and among the other rows, as the shelf holds them, without it; and saves nothing.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="rowAlone">Whether the answer should be the row alone.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), true, DisplayName = "With HTMX")]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Without HTMX")]
    public void OnPostSave_Refused_MarksItsRow(string kind, bool rowAlone)
    {
        // Arrange (Given)
        StockShelf shelf = new StockShelf();
        GridPage page = CreatePage(Enum.Parse<HtmxRequest>(kind), shelf);
        page.ModelState.SetModelValue("Input.OnHand", "1500", "1500");
        page.ModelState.AddModelError("Input.OnHand", "Enter a count from 0 to 999.");

        // Act (When)
        IActionResult result = page.OnPostSave(10002, null, null);
        GridStockRow refused = page.StockRows[1];

        // Assert (Then)
        Assert.AreEqual(
            (StatusCodes.Status422UnprocessableEntity, rowAlone, !rowAlone, 40),
            (page.Response.StatusCode, result is PartialViewResult, result is PageResult, shelf.Find(10002)?.OnHand),
            "The count should be refused with the row or the page, and nothing saved.");
        Assert.AreEqual(
            ("1500", "Enter a count from 0 to 999.", "120", null),
            (refused.Value, refused.Message, page.StockRows[0].Value, page.StockRows[0].Message),
            "Only the refused row should show what was posted and the message.");
    }

    /// <summary>
    /// Unit test to verify that a count posted for an item the shelf does not have answers 404.
    /// </summary>
    [TestMethod]
    public void OnPostSave_UnknownItem_AnswersNotFound()
    {
        // Arrange (Given)
        GridPage page = CreatePage(HtmxRequest.Partial);
        page.Input = new StockInput { OnHand = 5 };

        // Act (When)
        IActionResult result = page.OnPostSave(99, null, null);

        // Assert (Then)
        Assert.IsInstanceOfType<NotFoundResult>(
            result,
            "An item the shelf does not have should answer 404.");
    }

    /// <summary>
    /// Unit test to verify that the suppliers show the columns the address names, in their own order, and that the
    /// export link names the same.
    /// </summary>
    /// <param name="names">The columns, as sent, with commas between them, or <see langword="null"/> for none.</param>
    /// <param name="shown">The columns the grid should show.</param>
    /// <param name="export">The export link's query string.</param>
    [TestMethod]
    [DataRow(
        null,
        "Status Site Lead",
        "?handler=Export&columns=&columns=status&columns=site&columns=lead",
        DisplayName = "None sent")]
    [DataRow("", "", "?handler=Export&columns=", DisplayName = "Every box clear")]
    [DataRow(
        ",phone,site",
        "Site Phone",
        "?handler=Export&columns=&columns=site&columns=phone",
        DisplayName = "Two, out of order")]
    [DataRow("nowhere", "", "?handler=Export&columns=", DisplayName = "No such column")]
    public void OnGet_Columns_ShowsTheOnesNamed(string? names, string shown, string export)
    {
        // Arrange (Given)
        GridPage page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(null, null, names?.Split(','));

        // Assert (Then)
        Assert.AreEqual(
            (shown, export),
            (string.Join(' ', page.Columns), page.ExportQuery),
            "The grid and its export should have the columns named.");
    }

    /// <summary>
    /// Unit test to verify that the export is a CSV file of every supplier with the columns named under their headers.
    /// </summary>
    [TestMethod]
    public void OnGetExport_Columns_AnswersTheFile()
    {
        // Arrange (Given)
        GridPage page = CreatePage(HtmxRequest.None);

        // Act (When)
        FileContentResult file = page.OnGetExport(["phone"]);
        string[] lines = Encoding.UTF8.GetString(file.FileContents).TrimStart('\uFEFF').Split("\r\n");

        // Assert (Then)
        Assert.AreEqual(
            ("text/csv; charset=utf-8", "suppliers.csv", 7),
            (file.ContentType, file.FileDownloadName, lines.Length),
            "The file should be a CSV file of a header and five suppliers.");
        Assert.AreEqual(
            ("Supplier,Phone", "Example Freight,555-0101", "Mockup Metals,Not set"),
            (lines[0], lines[1], lines[2]),
            "Each supplier should be on a line with the column named.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with a shelf, TempData, and the metadata a partial answer needs.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <param name="shelf">The stock grid's items, or <see langword="null"/> for a new shelf.</param>
    /// <returns>The page.</returns>
    private static GridPage CreatePage(HtmxRequest kind, StockShelf? shelf = null)
    {
        PageContext context = PageRequests.Create(kind, "/Components/Grid/Index");
        return new GridPage(shelf ?? new StockShelf())
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    #endregion Private Methods
}
