namespace HTMX.Test.Unit.Application.Web.Pages.Components.Pager;

using System;
using System.Collections.Generic;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.Pager;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Pager page, whose sample
/// orders show the page and the page size the query string names, and whose HTMX section's list grows by Load more.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus when HTMX loaded the page, as a boosted link, Back,
    /// Previous, Next and Rows per page do, and not when the browser loaded it on its own.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link, or by Previous or Next")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_LoadedByHtmx_FocusesTheHeading(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet(10010L, null, null, null, null, null);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that the page shows the orders the query string names, at the size it names, with after
    /// winning when both cursors are sent, and the first page or 10 rows for what it does not name.
    /// </summary>
    /// <param name="after">The number the page starts after, as sent.</param>
    /// <param name="before">The number the page ends before, as sent.</param>
    /// <param name="size">The page size, as sent.</param>
    /// <param name="expected">The page's first and last numbers, and its size.</param>
    [TestMethod]
    [DataRow(null, null, null, "10001-10010 at 10", DisplayName = "Nothing named, the first page at 10 rows")]
    [DataRow(10010L, null, null, "10011-10020 at 10", DisplayName = "After an order")]
    [DataRow(null, 10021L, null, "10011-10020 at 10", DisplayName = "Before an order")]
    [DataRow(10010L, 10021L, 25, "10011-10035 at 25", DisplayName = "Both, after wins, at 25 rows")]
    [DataRow(null, null, 7, "10001-10010 at 10", DisplayName = "A size not offered, 10 rows")]
    public void OnGet_QueryGiven_ShowsThePageItNames(long? after, long? before, int? size, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(after, before, size, null, null, null);
        IReadOnlyList<PagerSample> items = page.Orders.Items;
        string shown = $"{items[0].Number}-{items[items.Count - 1].Number} at {page.PageSize}";

        // Assert (Then)
        Assert.AreEqual(
            expected,
            shown,
            "The page should show the orders and the size the query string names, or the defaults.");
    }

    /// <summary>
    /// Unit test to verify that the whole page shows as many rows in the growing list as the address asks, from the
    /// first, never fewer than ten nor more than a hundred, and that a Load more's last order is ignored without HTMX.
    /// </summary>
    /// <param name="shown">How many rows the address asks for, or <see langword="null"/> for none.</param>
    /// <param name="expected">The rows the list should show, by their first and last numbers and its count.</param>
    [TestMethod]
    [DataRow(null, "10001-10010, 10", DisplayName = "No count")]
    [DataRow(30, "10001-10030, 30", DisplayName = "Thirty")]
    [DataRow(3, "10001-10010, 10", DisplayName = "Fewer than ten")]
    [DataRow(500, "10001-10100, 100", DisplayName = "More than a hundred")]
    public void OnGet_WholePage_ShowsTheRowsTheAddressAsks(int? shown, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        IActionResult result = page.OnGet(null, null, null, shown, 10005L, null);
        IReadOnlyList<PagerSample> rows = page.Rows;
        string drawn = $"{rows[0].Number}-{rows[rows.Count - 1].Number}, {page.Shown}";

        // Assert (Then)
        Assert.AreEqual(
            (true, expected, 1, false),
            (result is PageResult, drawn, page.FirstPosition, page.FirstRowFocused),
            "The page should show that many orders from the first, none taking the keyboard.");
    }

    /// <summary>
    /// Unit test to verify that HTMX's Load more reads the ten after the last row, answers them with the pager under
    /// them, the first of them taking the keyboard, reads the paged list where it lies, whose pager the answer draws
    /// again, and names the page's new address, the paged list's place kept, for the address bar.
    /// </summary>
    [TestMethod]
    public void OnGet_LoadMoreByHtmx_AnswersTheNextTenAndTheAddress()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet(10010L, null, 25, 20, 10010L, null);
        IReadOnlyList<PagerSample> rows = page.Rows;
        string? view = (result as PartialViewResult)?.ViewName;
        string drawn = $"{rows.Count} from {rows[0].Number}, rows {page.FirstPosition} to {page.Shown}";
        long paged = page.Orders.Items[0].Number;

        // Assert (Then)
        Assert.AreEqual(
            ("_MoreAnswer", "10 from 10011, rows 11 to 20", true, true, 10011L),
            (view, drawn, page.HasMore, page.FirstRowFocused, paged),
            "HTMX should get rows 11 to 20 and the pager, the first row taking the keyboard.");
        Assert.AreEqual(
            "/Components/Pager/Index?after=10010&shown=20&size=25",
            page.Response.Headers["HX-Replace-Url"].ToString(),
            "The answer should name the page's new address, with the paged list where it was.");
    }

    /// <summary>
    /// Unit test to verify that Previous's and Next's links name their cursor, and the page size and the growing
    /// list's rows only when they are not the default, so that the page as it first loads has one address.
    /// </summary>
    [TestMethod]
    public void RouteValues_Cursor_NamesItAndAnyValueNotTheDefault()
    {
        // Arrange (Given)
        IndexModel tens = CreatePage(HtmxRequest.None);
        IndexModel twentyFives = CreatePage(HtmxRequest.None);
        tens.OnGet(10010L, null, null, null, null, null);
        twentyFives.OnGet(10010L, null, 25, 30, null, null);

        // Act (When)
        Dictionary<string, string> previous = tens.RouteValues(new PagerSampleCursor(10011, CursorPosition.Before));
        Dictionary<string, string> next = twentyFives.RouteValues(new PagerSampleCursor(10035, CursorPosition.After));

        // Assert (Then)
        Assert.AreEqual(
            (1, "10011", 3, "10035", "25", "30"),
            (previous.Count, previous["before"], next.Count, next["after"], next["size"], next["shown"]),
            "Previous should name its cursor alone, and Next its cursor, 25 rows a page and 30 rows grown.");
    }

    /// <summary>
    /// Unit test to verify that Load more's link names ten rows more and the paged list's place, and that what it
    /// sends with HTMX also names the last row's order.
    /// </summary>
    [TestMethod]
    public void LoadMoreValues_PageShown_NamesTenMoreAndTheLastRow()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.OnGet(null, 10021L, null, 20, null, null);

        // Act (When)
        Dictionary<string, string> link = page.NextShownValues();
        Dictionary<string, string> sent = page.LoadMoreValues();

        // Assert (Then)
        Assert.AreEqual(
            ("10021", "30", false, "30", "10020"),
            (link["before"], link["shown"], link.ContainsKey("last"), sent["shown"], sent["last"]),
            "Load more should ask for 30 rows where the paged list lies, and with HTMX name order 10020.");
    }

    /// <summary>
    /// Unit test to verify that the numbered orders show the page the address names, or the nearest there is, and that
    /// HTMX gets their card alone.
    /// </summary>
    /// <param name="at">The page, as sent.</param>
    /// <param name="number">The page that should show.</param>
    /// <param name="from">Its first order's position.</param>
    /// <param name="to">Its last order's position.</param>
    [TestMethod]
    [DataRow(1, 1, 1, 5, DisplayName = "The first")]
    [DataRow(4, 4, 16, 20, DisplayName = "The fourth")]
    [DataRow(26, 26, 126, 128, DisplayName = "The last, a short one")]
    [DataRow(99, 26, 126, 128, DisplayName = "Past the last")]
    [DataRow(-3, 1, 1, 5, DisplayName = "Before the first")]
    public void OnGet_ANumber_ShowsThatPage(int? at, int number, int from, int to)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet(null, null, null, null, null, at);
        PagerSampleNumberedPage shown = page.Numbered;

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.NumbersPartial, number, 26, from, to),
            ((result as PartialViewResult)?.ViewName, shown.Number, shown.Last, shown.From, shown.To),
            "HTMX should get the card at the page named.");
        Assert.AreEqual(
            "/Components/Pager/Index?at=7",
            page.NumberedAddress(7),
            "A page's address should name its number.");
    }

    /// <summary>
    /// Unit test to verify that the current number takes the keyboard only when the Previous or Next pressed is no
    /// longer a link.
    /// </summary>
    /// <param name="source">The element HTMX names as the one pressed.</param>
    /// <param name="at">The page it leads to.</param>
    /// <param name="focused">Whether the number should take the keyboard.</param>
    [TestMethod]
    [DataRow("a#page-next", 26, true, DisplayName = "Next, to the last page")]
    [DataRow("a#page-next", 25, false, DisplayName = "Next, to another")]
    [DataRow("a#page-previous", 1, true, DisplayName = "Previous, to the first page")]
    [DataRow("a#page-26", 26, false, DisplayName = "The last number itself")]
    public void OnGet_PreviousOrNextGone_FocusesTheNumber(string source, int at, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Request.Headers["HX-Source"] = source;

        // Act (When)
        page.OnGet(null, null, null, null, null, at);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.NumberFocused,
            "The number should take the keyboard only when the control pressed is gone.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with stand-ins for routing and what a partial needs to render.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/Pager/Index");
        return new IndexModel
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            Url = new StubUrlHelper(context),
        };
    }

    #endregion Private Methods
}
