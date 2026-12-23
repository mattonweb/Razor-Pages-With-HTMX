namespace HTMX.Test.Integration.Application.Web.Pages.Components.Alert;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Alert page, at /components/alert, run through the whole application: the alert
/// in each of its tones, drawn by the alert's tag helper, which sits in the page's own folder, and its notices, each of
/// which marks itself seen with no form around it, and passes the antiforgery check only with the token the list sends
/// in a header.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/alert";

    // The address the fifth notice posts to as it comes into view, and the one Mark all as seen posts to.
    private const string FifthSeen = "/components/alert?notice=10005&handler=Seen";
    private const string AllSeen = "/components/alert?handler=AllSeen";

    // An element that still carries the alert attribute, which the alert's tag helper takes away when it draws one.
    // The role="alert" attribute does not count, since its name is role.
    private static readonly Regex UndrawnAlert = new Regex(
        "<[a-z]+\\b[^>]*\\salert[=\\s>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An alert the tag helper drew, by the shape every tone has, which a chip in the same tone has not, and its tone, by
    // its fill.
    private static readonly Regex DrawnAlert = new Regex(
        "class=\"mb-4 flex flex-wrap items-start\\b[^\"]*\\bbg-(?<tone>neutral|info|success|warning|danger)-subtle\\b",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the alert's tag helper, found by the application in its new folder, draws one alert in
    /// each tone, in the brand's order, then the notices' alert, in the info tone while some are new, leaving no element
    /// with the attribute that names an alert or one of its parts.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsAnAlertInEachTone()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnAlert.Count(page.Body);
        IEnumerable<string> tones = DrawnAlert.Matches(page.Body).Select(static match => match.Groups["tone"].Value);
        string drawn = string.Join(" ", tones);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, "neutral info warning success danger info"),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, drawn),
            "The page should arrive whole, its heading unfocused, with each alert drawn by the tag helper in its tone.");
    }

    /// <summary>
    /// Integration test to verify that a notice posted with no fields and the headers the list names in its
    /// <c>hx-headers</c>, as HTMX sends it, passes the antiforgery check, answers 204, and is counted no longer by the
    /// alert the next time it is drawn.
    /// </summary>
    [TestMethod]
    public async Task PostSeen_WithTheListsHeaders_MarksTheNotice()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        Dictionary<string, string> headers = Html.InheritedHxHeaders(page.Body);

        // Act (When)
        Answer seen = await Requests.PostWithoutFormAsync(browser, FifthSeen, HtmxRequest.Partial, headers)
            .ConfigureAwait(false);
        Answer again = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.NoContent, true),
            (seen.Status, headers.ContainsKey("RequestVerificationToken")),
            "The notice should be marked, with the token in the header the antiforgery check reads.");
        Assert.Contains(
            "15 of 16 notices are new.",
            again.Body,
            "The alert should count one notice fewer.");
    }

    /// <summary>
    /// Integration test to verify that the same request without the list's headers, with nothing to carry the token,
    /// is refused by the antiforgery check with 400.
    /// </summary>
    [TestMethod]
    public async Task PostSeen_WithoutTheHeaders_IsRefused()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        Dictionary<string, string> none = new Dictionary<string, string>();

        // Act (When)
        Answer seen = await Requests.PostWithoutFormAsync(browser, FifthSeen, HtmxRequest.Partial, none)
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            HttpStatusCode.BadRequest,
            seen.Status,
            "A post with no token should be refused.");
    }

    /// <summary>
    /// Integration test to verify that Mark all as seen, sent by HTMX, answers with the notices' section alone, its
    /// alert in the neutral tone and saying that none is new, and no notice left to mark itself.
    /// </summary>
    [TestMethod]
    public async Task PostAllSeen_ByHtmx_AnswersTheAlertInTheNeutralTone()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(token, []);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, AllSeen, HtmxRequest.Partial, form).ConfigureAwait(false);
        string tone = DrawnAlert.Match(answer.Body).Groups["tone"].Value;
        bool revealed = answer.Body.Contains("hx-trigger=\"revealed\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, "neutral", false),
            (answer.Status, Html.IsWholePage(answer.Body), tone, revealed),
            "HTMX should get the section alone, its alert neutral, with no notice left to mark itself.");
        Assert.Contains(
            "Every notice has been seen.",
            answer.Body,
            "The alert should say that none is new.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that no notice is marked seen as the page loads, since the notices end a long
    /// page, that each marks itself once it is scrolled into view, its request carrying the list's antiforgery header,
    /// and that Mark all as new then draws the alert again with the keyboard back on that button. The console reports
    /// no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Notices_ScrolledIntoView_MarkThemselvesSeen()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        NoticeBoard board = this._application.Services.GetRequiredService<NoticeBoard>();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;

            // Act (When)
            await page.GotoAsync(Address).ConfigureAwait(false);
            int seenOnLoad = await SeenSettledAsync(board).ConfigureAwait(false);
            await page.Locator("#notice-10001").ScrollIntoViewIfNeededAsync().ConfigureAwait(false);
            await SeenSettledAsync(board).ConfigureAwait(false);
            await page.Locator("#notice-10016").ScrollIntoViewIfNeededAsync().ConfigureAwait(false);
            int seenAfterScroll = await SeenSettledAsync(board).ConfigureAwait(false);
            await page.Locator("#notices-all-new").ClickAsync().ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "notices-all-new").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (0, 16, "notices-all-new"),
                (seenOnLoad, seenAfterScroll, focused),
                "Notices should be seen only once scrolled into view, and the button keep the keyboard.");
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
    /// Waits for the requests the page sends as notices come into view to have landed, then counts the notices seen:
    /// the count is read again every tenth of a second until it has not changed for half a second.
    /// </summary>
    /// <param name="board">The board, as the application holds it.</param>
    /// <returns>How many notices are seen.</returns>
    private static async Task<int> SeenSettledAsync(NoticeBoard board)
    {
        int seen = -1;
        int steady = 0;
        while (steady < 5)
        {
            await Task.Delay(TimeSpan.FromMilliseconds(100)).ConfigureAwait(false);
            int now = Array.FindAll(board.All(), static notice => notice.Seen).Length;
            steady = now == seen ? steady + 1 : 0;
            seen = now;
        }

        return seen;
    }

    #endregion Private Methods
}
