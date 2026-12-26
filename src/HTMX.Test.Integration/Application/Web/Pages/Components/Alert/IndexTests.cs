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
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Alert page, at /components/alert, run through the whole application: the alert
/// in each of its designs and tones, drawn by the alert's tag helper, which sits in the page's own folder, each example
/// with its code; an announcement that stays away once it is dismissed; and its notices, each of which marks itself seen
/// with no form around it, and passes the antiforgery check only with the token the list sends in a header.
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

    // The address Dismiss posts to.
    private const string Dismiss = "/components/alert?handler=Dismiss";

    // Finds the text of a whole element, not of the code that also holds it.
    private static readonly LocatorGetByTextOptions Exactly = new LocatorGetByTextOptions { Exact = true };

    // An element that still carries the alert attribute, which the alert's tag helper takes away when it draws one.
    // The role="alert" attribute does not count, since its name is role.
    private static readonly Regex UndrawnAlert = new Regex(
        "<[a-z]+\\b[^>]*\\salert[=\\s>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An alert the tag helper drew, by the shape every tone has, which a chip in the same tone has not, and its tone, by
    // its border, whose name ends as its design's does: -line when soft, -fill when solid, and with the tone in outline.
    private static readonly Regex DrawnAlert = new Regex(
        "class=\"relative mb-4 flex flex-wrap items-start\\b[^\"]*\\sborder-(?<tone>neutral|info|success|warning|danger)"
        + "(?<design>-line|-fill)?[\\s\"]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the alert's tag helper draws the first three examples, soft, outline and solid, with an
    /// alert in each tone, leaving no element with the attribute that names an alert or one of its parts.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsEachDesignInEachTone()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnAlert.Count(page.Body);
        string[] tones = [.. DrawnAlert.Matches(page.Body).Select(static match => match.Groups["tone"].Value)];
        string[] designs = [.. DrawnAlert.Matches(page.Body).Select(static match => match.Groups["design"].Value)];
        string drawn = string.Join(" ", tones.Take(5)) + ", " + string.Join(" ", designs.Take(15).Distinct());

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, "neutral info success warning danger, -line  -fill"),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, drawn),
            "The page should arrive whole, its heading unfocused, each alert drawn in its design and tone.");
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
    /// Integration test to verify that Dismiss, posted without HTMX, sends the browser back to the page, which, given the
    /// cookie that answer set, leaves the announcement out, and offers to show it again. The test sends the cookie
    /// itself: it is secure, and the test's client, over HTTP, would keep it back.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task PostDismiss_WithoutHtmx_KeepsTheAnnouncementAway()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(token, []);
        WebApplicationFactoryClientOptions options = new WebApplicationFactoryClientOptions { HandleCookies = false };
        HttpClient reader = this._application.CreateClient(options);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Dismiss, HtmxRequest.None, form).ConfigureAwait(false);
        string kept = answer.Headers["Set-Cookie"].Split(';')[0];
        Dictionary<string, string> cookie = new Dictionary<string, string> { ["Cookie"] = kept };
        Answer page = await Requests.GetAsync(reader, Address, HtmxRequest.None, cookie).ConfigureAwait(false);
        bool shown = page.Body.Contains("<strong>Reports have moved.</strong>", StringComparison.Ordinal);
        bool offered = page.Body.Contains(">Show it again</button>", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, false, true),
            (answer.Status, shown, offered),
            "The announcement should stay away once dismissed, with a way to show it again.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that an example shows its preview first, that the arrow key moves its switch to
    /// Code, which shows the view's code in the preview's place, and that Dismiss takes the announcement away and puts
    /// the keyboard on what takes its place. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Example_SwitchedToCode_ShowsTheCodeAndDismissWorks()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator example = page.GetByRole(AriaRole.Group, new PageGetByRoleOptions { Name = "With a list" });
            ILocator preview = example.GetByText("Three rows of the file could not be read", Exactly);
            ILocator code = example.GetByRole(AriaRole.Region);

            // Act (When)
            bool previewFirst = await preview.IsVisibleAsync().ConfigureAwait(false)
                && !await code.IsVisibleAsync().ConfigureAwait(false);
            await example.GetByRole(AriaRole.Radio, new LocatorGetByRoleOptions { Name = "Preview" })
                .PressAsync("ArrowRight")
                .ConfigureAwait(false);
            await code.WaitForAsync().ConfigureAwait(false);
            string? shown = await code.TextContentAsync().ConfigureAwait(false);
            bool previewGone = !await preview.IsVisibleAsync().ConfigureAwait(false);
            await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Dismiss", Exact = true })
                .ClickAsync()
                .ConfigureAwait(false);
            await page.Locator("#announcement button:focus", new PageLocatorOptions { HasText = "Show it again" })
                .WaitForAsync()
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (true, true),
                (previewFirst, previewGone),
                "The preview should show first, and the code take its place.");
            Assert.Contains("<li>Row 4 has no name.</li>", shown ?? string.Empty, "The code should be the view's.");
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
