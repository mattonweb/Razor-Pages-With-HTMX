namespace HTMX.Test.Integration.Application.Web.Pages.Organizations;

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the organizations list, at /organizations, run through the whole application:
/// which answer each kind of request gets, what an archive from a row answers, antiforgery check included, that the
/// newest filter's answer is the one shown, that a sort or a status keeps the keyboard where it was, and that Clear
/// filter puts it in the filter box.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // A row's archive for Placeholder Logistics, posted to the list's own address as the row's form posts it.
    private const string ArchiveAddress = "/organizations?organization=10003&handler=Archive";

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that HTMX swapping the card gets the card alone and anything else gets the whole
    /// page; that a page HTMX loaded, by a boosted link or by Back without HX-Request as HTMX 4.0.2 sends it, takes
    /// the keyboard to its heading; and that every answer says it varies by the header that chose it.
    /// </summary>
    /// <param name="kind">What sends the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="wholePage">Whether the answer should be the whole page.</param>
    /// <param name="headingFocused">Whether the page's heading should take the keyboard.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), true, false, DisplayName = "The browser on its own")]
    [DataRow(nameof(HtmxRequest.Partial), false, false, DisplayName = "HTMX swapping the card")]
    [DataRow(nameof(HtmxRequest.Boosted), true, true, DisplayName = "A boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, true, DisplayName = "Back, as HTMX 4.0.2 sends it")]
    public async Task Get_EachKindOfRequest_AnswersTheCardOrThePage(string kind, bool wholePage, bool headingFocused)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer answer = await Requests.GetAsync(browser, "/organizations", Enum.Parse<HtmxRequest>(kind))
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, wholePage, headingFocused),
            (answer.Status, Html.IsWholePage(answer.Body), Html.HeadingFocused(answer.Body)),
            "The request should get the card or the page, with the keyboard on the heading only when HTMX loaded it.");
        Assert.AreEqual(
            "HX-Request-Type",
            answer.Headers["Vary"],
            "Every answer should say that it varies by HX-Request-Type, so a cache keeps the two apart.");
    }

    /// <summary>
    /// Integration test to verify that an archive HTMX sends from a row passes the antiforgery check with the page's
    /// token and cookie, and answers with the list's card, the toast and the list's address for the address bar.
    /// </summary>
    [TestMethod]
    public async Task PostArchive_ByHtmx_AnswersTheCardAndAToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, "/organizations").ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(token, new Dictionary<string, string>());

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, ArchiveAddress, HtmxRequest.Partial, form)
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, "/organizations"),
            (answer.Status, Html.IsWholePage(answer.Body), answer.Headers["HX-Replace-Url"]),
            "HTMX should get the card, not a page, and the list's address for the address bar.");
        Assert.Contains(
            "Placeholder Logistics archived.",
            answer.Body,
            "The answer should carry the toast that says what happened.");
    }

    /// <summary>
    /// Integration test to verify that the same archive sent by the browser on its own is redirected back to the list,
    /// so that refreshing the list does not post again.
    /// </summary>
    [TestMethod]
    public async Task PostArchive_WithoutHtmx_RedirectsToTheList()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, "/organizations").ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(token, new Dictionary<string, string>());

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, ArchiveAddress, HtmxRequest.None, form)
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, "/organizations"),
            (answer.Status, answer.Headers["Location"]),
            "The browser should be redirected to the list.");
    }

    /// <summary>
    /// Integration test to verify that an archive sent without the antiforgery token is refused with 400 and no body,
    /// an answer no page plans for, which the application's script keeps out of the page.
    /// </summary>
    [TestMethod]
    public async Task PostArchive_WithoutAntiforgeryToken_Answers400WithNoBody()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        Dictionary<string, string> form = new Dictionary<string, string>();

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, ArchiveAddress, HtmxRequest.Partial, form)
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.BadRequest, string.Empty),
            (answer.Status, answer.Body),
            "A post without the token should be refused with 400 and nothing to swap in.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that when the filter is typed again while the answer to the first filter is
    /// held back, the page gives the first request up at once and the list shows the newer filter's rows, with the
    /// address naming it: the list's one request queue replaces the request on its way (hx-sync), where HTMX's own
    /// queue would wait for the held answer, draw it, and only then send the newer request.
    /// </summary>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Filter_TypedAgainWhileAnAnswerIsHeld_ShowsTheNewestAnswer()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            TaskCompletionSource held = new TaskCompletionSource();
            ConcurrentQueue<string> givenUp = new ConcurrentQueue<string>();
            page.RequestFailed += (sender, request) => givenUp.Enqueue(request.Url);
            await page.RouteAsync(IsFirstFilter, route => HoldAsync(route, held)).ConfigureAwait(false);
            await page.GotoAsync("/organizations").ConfigureAwait(false);
            ILocator filter = page.Locator("#organization-filter");

            // Act (When)
            Task<IRequest> first = page.WaitForRequestAsync(request => IsFirstFilter(request.Url));
            await filter.FillAsync("Mock").ConfigureAwait(false);
            await first.ConfigureAwait(false);
            Task<IResponse> second = page.WaitForResponseAsync(response => IsSecondFilter(response.Url));
            await filter.FillAsync("Sample").ConfigureAwait(false);
            await second.ConfigureAwait(false);
            await held.Task.ConfigureAwait(false);
            await Task.Delay(TimeSpan.FromMilliseconds(500)).ConfigureAwait(false);
            string rows = await page.Locator("#organization-list tbody").InnerTextAsync().ConfigureAwait(false);
            bool newer = rows.Contains("Sample & Sons", StringComparison.Ordinal);
            bool older = rows.Contains("Mockup Media", StringComparison.Ordinal);
            bool firstGivenUp = givenUp.Any(IsFirstFilter);

            // Assert (Then)
            Assert.AreEqual(
                (true, true, false, true),
                (firstGivenUp, newer, older, IsSecondFilter(page.Url)),
                "The first request should be given up, and the list and the address be the newer filter's.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a sort link and a status segment pressed from the keyboard keep the
    /// keyboard on themselves once HTMX has drawn the card again: each has an id, and HTMX puts the keyboard back on
    /// the element with the same id in the new card, where without one it was left on the page's body.
    /// </summary>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task SortAndStatus_PressedFromTheKeyboard_KeepTheKeyboardOnTheLink()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync("/organizations").ConfigureAwait(false);
            LocatorGetByRoleOptions contacts = new LocatorGetByRoleOptions { Name = "Contacts" };
            LocatorGetByRoleOptions archived = new LocatorGetByRoleOptions { Name = "Archived" };
            ILocator sortLink = page.Locator("#organization-list thead").GetByRole(AriaRole.Link, contacts);
            ILocator segment = page.Locator("#organization-list nav").GetByRole(AriaRole.Link, archived);

            // Act (When)
            string sorted = await PressAsync(page, sortLink, "organization-sort-contacts", "sort=contacts")
                .ConfigureAwait(false);
            string shown = await PressAsync(page, segment, "organization-status-archived", "status=archived")
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("organization-sort-contacts", "organization-status-archived"),
                (sorted, shown),
                "The keyboard should stay on the sort link and the segment that were pressed.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Integration test to verify that the Status header is a link in every view, and that the All view starts with
    /// the status asked for.
    /// </summary>
    /// <param name="address">The list's address.</param>
    /// <param name="archivedFirst">Whether the list should start with an archived row.</param>
    [TestMethod]
    [DataRow("/organizations?status=all&sort=status", false, DisplayName = "All, active first")]
    [DataRow("/organizations?status=all&sort=status&dir=descending", true, DisplayName = "All, archived first")]
    [DataRow("/organizations?sort=status", false, DisplayName = "Active")]
    [DataRow("/organizations?status=archived&sort=status", true, DisplayName = "Archived")]
    public async Task Get_SortedByStatus_OffersItInEveryView(string address, bool archivedFirst)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, address, HtmxRequest.Partial).ConfigureAwait(false);
        int body = card.Body.IndexOf("<tbody", StringComparison.Ordinal);
        string firstRow = card.Body[body..card.Body.IndexOf("</tr>", body, StringComparison.Ordinal)];
        bool isLink = card.Body.Contains("id=\"organization-sort-status\"", StringComparison.Ordinal);
        bool isArchived = firstRow.Contains(">Archived<", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, archivedFirst),
            (card.Status, isLink, isArchived),
            "The Status header should be a link, and the first row have the status asked for.");
    }

    /// <summary>
    /// Browser test to verify that the Status header keeps the keyboard as it sorts and turns round, in the All view and
    /// in the Active one, which keeps the sort.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Status_PressedInEachView_SortsAndKeepsTheKeyboard()
    {
        // Arrange (Given)
        const string Sort = "organization-sort-status";
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync("/organizations?status=all").ConfigureAwait(false);
            ILocator header = page.Locator($"#{Sort}");
            ILocator active = page.Locator("#organization-status-active");

            // Act (When)
            string sorted = await PressAsync(page, header, Sort, "sort=status&dir=ascending").ConfigureAwait(false);
            string turned = await PressAsync(page, header, Sort, "sort=status&dir=descending").ConfigureAwait(false);
            await active.ClickAsync().ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, "/organizations?sort=status&dir=descending").ConfigureAwait(false);
            string again = await PressAsync(page, header, Sort, "sort=status&dir=ascending").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (Sort, Sort, Sort),
                (sorted, turned, again),
                "The keyboard should stay on the Status header.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Integration test to verify that the list a filter left empty offers Clear filter with the id HTMX names it by,
    /// and that the card HTMX gets for that link marks the filter box autofocus: the link is not in the card it asks
    /// for, so the keyboard goes on from the box, empty again, rather than from the page's body.
    /// </summary>
    [TestMethod]
    public async Task Get_ClearFilterSentByHtmx_FocusesTheFilterBox()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        Answer empty = await Requests.GetAsync(browser, "/organizations?filter=Nothing+matches", HtmxRequest.Partial)
            .ConfigureAwait(false);
        string id = Html.ClearFilterId(empty.Body);
        string address = Html.ClearFilterAddress(empty.Body);
        Dictionary<string, string> sentBy = new Dictionary<string, string> { ["HX-Source"] = "a#" + id };

        // Act (When)
        Answer card = await Requests.GetAsync(browser, address, HtmxRequest.Partial, sentBy).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            ("organization-clear-filter", true),
            (id, Html.Focused(card.Body, "organization-filter")),
            "Clear filter should carry its id, and the card HTMX gets for it should put the keyboard in the box.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Clear filter, pressed from the keyboard in the list a filter left empty,
    /// puts the keyboard in the filter box, empty again, once HTMX has drawn the card: the link is not in the card it
    /// asks for, and without the box's autofocus the keyboard was left on the page's body.
    /// </summary>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task ClearFilter_PressedFromTheKeyboard_PutsTheKeyboardInTheFilterBox()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync("/organizations?filter=Nothing+matches").ConfigureAwait(false);
            LocatorGetByRoleOptions clear = new LocatorGetByRoleOptions { Name = "Clear filter" };
            ILocator link = page.Locator("#organization-list").GetByRole(AriaRole.Link, clear);

            // Act (When)
            string focused = await PressAsync(page, link, "organization-filter", "/organizations")
                .ConfigureAwait(false);
            string filter = await page.Locator("#organization-filter").InputValueAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("organization-filter", string.Empty),
                (focused, filter),
                "The keyboard should be in the filter box, empty again.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Stops the application and deletes its database.
    /// </summary>
    public void Dispose()
    {
        this._application.Dispose();
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Presses Enter on a link in the list's card, found by its name, waits for HTMX to draw the card again and for the
    /// keyboard to come to the element with the id given, for five seconds at most, and reads which element then has
    /// the keyboard.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="link">
    /// The link, found by its name rather than its id, so that a link without one is still pressed.
    /// </param>
    /// <param name="id">
    /// The id of the element the keyboard should come to: the link's own, or the filter box's after Clear filter.
    /// </param>
    /// <param name="address">A part of the address the link asks for.</param>
    /// <returns>The id of the element that has the keyboard, empty when none has one.</returns>
    private static async Task<string> PressAsync(IPage page, ILocator link, string id, string address)
    {
        await page.EvaluateAsync("() => document.getElementById('organization-list').dataset.old = 'true'")
            .ConfigureAwait(false);
        Task<IResponse> answer = page.WaitForResponseAsync(
            response => response.Url.Contains(address, StringComparison.Ordinal));
        await link.PressAsync("Enter").ConfigureAwait(false);
        await answer.ConfigureAwait(false);
        await page.WaitForSelectorAsync("#organization-list:not([data-old])").ConfigureAwait(false);
        try
        {
            PageWaitForFunctionOptions fiveSeconds = new PageWaitForFunctionOptions { Timeout = 5000 };
            await page.WaitForFunctionAsync("id => document.activeElement?.id === id", id, fiveSeconds)
                .ConfigureAwait(false);
        }
        catch (TimeoutException)
        {
            // The keyboard went somewhere else, which the test reads below and reports.
        }

        return await page.EvaluateAsync<string>("() => document.activeElement?.id ?? ''").ConfigureAwait(false);
    }

    /// <summary>
    /// Says whether an address is the list filtered by the first filter the test types.
    /// </summary>
    /// <param name="url">The address.</param>
    /// <returns><see langword="true"/> for the first filter.</returns>
    private static bool IsFirstFilter(string url)
    {
        return url.Contains("filter=Mock", StringComparison.Ordinal);
    }

    /// <summary>
    /// Says whether an address is the list filtered by the second filter the test types.
    /// </summary>
    /// <param name="url">The address.</param>
    /// <returns><see langword="true"/> for the second filter.</returns>
    private static bool IsSecondFilter(string url)
    {
        return url.Contains("filter=Sample", StringComparison.Ordinal);
    }

    /// <summary>
    /// Holds a request's answer back for two seconds, then lets it go on, unless the page has given the request up.
    /// </summary>
    /// <param name="route">The request, as the browser routes it.</param>
    /// <param name="held">Completed once the answer has been let go, or the request was given up.</param>
    /// <returns>A task that completes with the hold.</returns>
    private static async Task HoldAsync(IRoute route, TaskCompletionSource held)
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(2)).ConfigureAwait(false);
            await route.ContinueAsync().ConfigureAwait(false);
        }
        catch (PlaywrightException)
        {
            // The page gave the request up while it was held, so there is nothing left to let go.
        }
        finally
        {
            held.TrySetResult();
        }
    }

    #endregion Private Methods
}
