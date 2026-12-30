namespace HTMX.Test.Unit.Application.Web.Pages.Users;

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages;
using HTMX.Application.Web.Pages.Users;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the users' <see cref="IndexModel"/> class: which response the
/// list page sends to which request, how it reads its query string, the links its headers and status filter write, and
/// the toast a deleted user's page leaves for it.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that HTMX swapping part of the page gets only the list's card, and anything else, the
    /// browser itself or HTMX restoring a page for the back button, gets the whole page; every answer says it varies
    /// by the header that chose it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="partial">Whether the answer should be the list's card alone.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "The browser itself")]
    [DataRow(nameof(HtmxRequest.Partial), true, DisplayName = "HTMX swapping the card")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), false, DisplayName = "HTMX restoring the page")]
    public async Task OnGetAsync_EachKindOfRequest_AnswersWithTheCardOrThePage(string kind, bool partial)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubUserService(), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            partial ? "_UserList" : null,
            (result as PartialViewResult)?.ViewName,
            "Only HTMX swapping part of the page should get the list's card alone.");
        Assert.AreEqual(
            partial,
            result is not PageResult,
            "Every other request should get the whole page.");
        Assert.AreEqual(
            "HX-Request-Type",
            page.Response.Headers.Vary.ToString(),
            "The answer should vary by the header that chose it.");
    }

    /// <summary>
    /// Unit test to verify that values the page does not recognize ask for the defaults: active users by name, A to Z,
    /// ten to a page.
    /// </summary>
    [TestMethod]
    public async Task OnGetAsync_UnknownValues_AsksForTheDefaults()
    {
        // Arrange (Given)
        StubUserService service = new StubUserService();
        IndexModel page = CreatePage(service, HtmxRequest.None);
        page.Input = new ListInput
        {
            Status = "retired",
            Sort = "age",
            Direction = "sideways",
            PageSize = 7,
        };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        UserCollectionRequest? sent = service.LastRequest();

        // Assert (Then)
        Assert.AreEqual(
            (RecordStatus.Active, UserSortColumn.Name, SortDirection.Ascending, new PageSize(10)),
            (sent?.Status, sent?.Sort, sent?.Direction, sent?.PageSize),
            "Unknown values should fall back to active users by name, A to Z, ten to a page.");
    }

    /// <summary>
    /// Unit test to verify that the query string's values, in any capitals, ask for that view of the list.
    /// </summary>
    [TestMethod]
    public async Task OnGetAsync_KnownValues_AsksForThatView()
    {
        // Arrange (Given)
        StubUserService service = new StubUserService();
        IndexModel page = CreatePage(service, HtmxRequest.Partial);
        page.Input = new ListInput
        {
            Filter = "example.net",
            Status = "ARCHIVED",
            Sort = "Email",
            Direction = "descending",
            Before = 10007,
            PageSize = 25,
        };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        UserCollectionRequest? sent = service.LastRequest();

        // Assert (Then)
        Assert.AreEqual(
            ("example.net", RecordStatus.Archived, UserSortColumn.Email, SortDirection.Descending),
            (sent?.Filter?.Value, sent?.Status, sent?.Sort, sent?.Direction),
            "The filter, status and sort should be the ones the query string names.");
        Assert.AreEqual(
            ((UserCursor?)new UserCursor(new UserId(10007), CursorPosition.Before), new PageSize(25)),
            (sent?.Cursor, sent?.PageSize),
            "The page should end before user 10007, 25 to a page.");
    }

    /// <summary>
    /// Unit test to verify what a sort header's link asks for on a list sorted by name, A to Z: the Name header turns
    /// the order round, a text column sorts A to Z, and Updated sorts the most recent first. Each starts again at the
    /// first page.
    /// </summary>
    /// <param name="column">The header's column.</param>
    /// <param name="sort">The sort the link should write.</param>
    /// <param name="direction">The direction the link should write.</param>
    [TestMethod]
    [DataRow(UserSortColumn.Name, "name", "descending", DisplayName = "The sorted column turns round")]
    [DataRow(UserSortColumn.Username, "username", "ascending", DisplayName = "Username A to Z")]
    [DataRow(UserSortColumn.Updated, "updated", "descending", DisplayName = "Updated most recent first")]
    public async Task SortRouteValues_ListByName_WritesTheHeadersSort(
        UserSortColumn column,
        string sort,
        string direction)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubUserService(), HtmxRequest.None);
        page.Input = new ListInput { After = 10020 };
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);

        // Act (When)
        Dictionary<string, string> values = page.SortRouteValues(column);

        // Assert (Then)
        Assert.AreEqual(
            (sort, direction, false),
            (values["sort"], values["dir"], values.ContainsKey("after")),
            "The link should sort by the header's column, the way expected, from the first page.");
    }

    /// <summary>
    /// Unit test to verify that the status filter's links keep the filter and sort, start again at the first page,
    /// and leave out the default status.
    /// </summary>
    [TestMethod]
    public async Task RouteValues_StatusLinks_StartAgainAtTheFirstPage()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubUserService(), HtmxRequest.None);
        page.Input = new ListInput { Filter = "sam", Sort = "updated", After = 10020 };
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);

        // Act (When)
        Dictionary<string, string> archived = page.RouteValues(status: RecordStatus.Archived);
        Dictionary<string, string> active = page.RouteValues(status: RecordStatus.Active);

        // Assert (Then)
        CollectionAssert.AreEquivalent(
            new[] { "filter", "status", "sort" },
            archived.Keys,
            "Archived should keep the filter and the sort, and drop the cursor.");
        CollectionAssert.AreEquivalent(
            new[] { "filter", "sort" },
            active.Keys,
            "Active is the default status, so its link should leave it out.");
    }

    /// <summary>
    /// Unit test to verify that the list sorts by status only while it shows both: elsewhere every row would tie, so the
    /// page asks for names, A to Z, and its Status header is no link.
    /// </summary>
    /// <param name="status">The status in the query string.</param>
    /// <param name="sort">What the page should sort by.</param>
    /// <param name="direction">Which way it should sort.</param>
    [TestMethod]
    [DataRow("all", UserSortColumn.Status, SortDirection.Descending, DisplayName = "All")]
    [DataRow("active", UserSortColumn.Name, SortDirection.Ascending, DisplayName = "Active")]
    [DataRow("archived", UserSortColumn.Name, SortDirection.Ascending, DisplayName = "Archived")]
    public async Task OnGetAsync_SortByStatus_SortsOnlyTheAllView(
        string status,
        UserSortColumn sort,
        SortDirection direction)
    {
        // Arrange (Given)
        StubUserService service = new StubUserService();
        IndexModel page = CreatePage(service, HtmxRequest.None);
        page.Input = new ListInput { Status = status, Sort = "status", Direction = "descending" };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        UserCollectionRequest? sent = service.LastRequest();

        // Assert (Then)
        Assert.AreEqual(
            (sort, direction, sort == UserSortColumn.Status),
            (sent?.Sort, sent?.Direction, page.StatusSorts),
            "Only the All view should sort by status.");
    }

    /// <summary>
    /// Unit test to verify that on a list sorted by status, the Status header turns the order round, and a link to one
    /// status leaves the sort out, since that view cannot be sorted by it.
    /// </summary>
    [TestMethod]
    public async Task RouteValues_ListByStatus_KeepsTheSortOnlyInTheAllView()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubUserService(), HtmxRequest.None);
        page.Input = new ListInput { Status = "all", Sort = "status", Direction = "descending" };
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);

        // Act (When)
        Dictionary<string, string> header = page.SortRouteValues(UserSortColumn.Status);
        Dictionary<string, string> all = page.RouteValues();
        Dictionary<string, string> archived = page.RouteValues(status: RecordStatus.Archived);

        // Assert (Then)
        Assert.AreEqual(
            ("status", "ascending", "status", "descending"),
            (header["sort"], header["dir"], all["sort"], all["dir"]),
            "The header should turn the order round, and the All view should keep it.");
        CollectionAssert.AreEquivalent(
            new[] { "status" },
            archived.Keys,
            "Archived should be sorted by name, the default, which its link leaves out.");
    }

    /// <summary>
    /// Unit test to verify that the whole page shows the toast a deleted user's page left in TempData, and that a swap
    /// of the list's card leaves it waiting.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="shown">Whether the toast should be shown.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), true, DisplayName = "The whole page, after a redirect")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "The whole page, loaded by HTMX")]
    [DataRow(nameof(HtmxRequest.Partial), false, DisplayName = "A swap of the card")]
    public async Task OnGetAsync_ToastLeftByADelete_ShowsItOnTheWholePage(string kind, bool shown)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubUserService(), Enum.Parse<HtmxRequest>(kind));
        page.TempData["ToastMessage"] = "Casey Mockup deleted.";

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            shown ? "Casey Mockup deleted." : null,
            page.Toast?.Message,
            "Only the whole page should show the toast.");
        Assert.IsNull(
            page.Toast?.UndoAction,
            "A delete cannot be undone, so the toast should offer no Undo.");
    }

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus when HTMX asked for the whole page, as Previous and
    /// Next do to take its main content, and not when the browser loaded it on its own or HTMX asked for the card.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "The whole page, loaded by the browser")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "The whole page, asked for by HTMX")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "The whole page, from a boosted link")]
    [DataRow(nameof(HtmxRequest.Partial), false, DisplayName = "A swap of the card")]
    public async Task OnGetAsync_WholePageForHtmx_FocusesTheHeading(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubUserService(), Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "Only a whole page that HTMX asked for should put the keyboard on its heading.");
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
    [DataRow(nameof(HtmxRequest.Partial), "a#user-clear-filter", true, DisplayName = "Clear filter, with HTMX")]
    [DataRow(nameof(HtmxRequest.Partial), "a#user-status-all", false, DisplayName = "A segment, with HTMX")]
    [DataRow(nameof(HtmxRequest.None), null, false, DisplayName = "Clear filter, without HTMX")]
    public async Task OnGetAsync_EachSender_FocusesTheFilterBoxAfterClearFilterAlone(
        string kind,
        string? source,
        bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubUserService(), Enum.Parse<HtmxRequest>(kind));
        IHeaderDictionary headers = page.Request.Headers;
        headers["HX-Source"] = source;

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.FilterFocused,
            "Only Clear filter, sent by HTMX, should put the keyboard in the filter box.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the page as the framework would for one request: Demo User signed in, the headers HTMX 4 sends for that
    /// kind of request, the page named in the route, and a stand-in for TempData.
    /// </summary>
    /// <param name="service">The user service the page reads through.</param>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(StubUserService service, HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Users/Index");
        return new IndexModel(service)
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    #endregion Private Methods
}
