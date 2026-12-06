namespace HTMX.Test.Integration.Application.Web.Pages.Components.BusyBar;

using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Components.BusyBar;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Busy bar page, at /components/busy-bar, run through the whole application: a card
/// whose busy bar, drawn by the busy bar's tag helper, which sits in the page's own folder, runs while the card waits
/// for an answer the server holds back, and which HTMX gets alone; and, in Edge, the card saying aria-busy while HTMX
/// marks it waiting, which the application's script adds and takes away again.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/busy-bar";

    // The address of Ask again's answer.
    private const string AnswerAddress = "/components/busy-bar?handler=Answer";

    // An element that still carries the busy-bar attribute, which the tag helper takes away when it draws one. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnBusyBar = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+busy-bar[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A busy bar the tag helper drew, by its first utilities.
    private static readonly Regex DrawnBusyBar = new Regex(
        "<div class=\"invisible relative z-1\\b",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // Ask again, and the addresses it loads and HTMX asks, in whichever order the element writes its attributes.
    private static readonly Regex AskAgain = new Regex(
        "<a(?=[^>]*\\sid=\"sample-ask\")(?=[^>]*\\shref=\"(?<href>[^\"]+)\")"
        + "(?=[^>]*\\shx-get=\"(?<get>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // When the server answered, as the card says it.
    private static readonly Regex AnsweredAt = new Regex(
        "The server answered at <time datetime=\"[0-9-]+T[0-9:]+Z\">[0-9:]+ UTC</time>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the busy bar's tag helper, found by the application in its new folder, draws the
    /// sample card's bar, leaving no element with the attribute that names it, under Ask again, which loads the answer
    /// without HTMX and asks for it with HTMX.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheBusyBarWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnBusyBar.Count(page.Body);
        int drawn = DrawnBusyBar.Count(page.Body);
        Match ask = AskAgain.Match(page.Body);
        bool answered = AnsweredAt.IsMatch(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, 1),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, drawn),
            "The page should arrive whole, its heading unfocused, with its one busy bar drawn and nothing undrawn.");
        Assert.AreEqual(
            (AnswerAddress, AnswerAddress, true),
            (ask.Groups["href"].Value, ask.Groups["get"].Value, answered),
            "Ask again should load and ask for the answer, under a card that says when the server answered.");
    }

    /// <summary>
    /// Integration test to verify that Ask again sent by HTMX gets the sample card alone, with its busy bar, only once
    /// the server has held it back, and a cache told to keep it apart from the page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_AnswerSentByHtmx_AnswersTheSampleCardAfterTheDelay()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        Stopwatch watch = Stopwatch.StartNew();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, AnswerAddress, HtmxRequest.Partial).ConfigureAwait(false);
        watch.Stop();
        bool held = watch.Elapsed > IndexModel.AnswerDelay / 2;
        bool sampleCard = card.Body.Contains("id=\"sample-answer\"", StringComparison.Ordinal);
        int drawn = DrawnBusyBar.Count(card.Body);
        bool answered = AnsweredAt.IsMatch(card.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", false, true, 1, true, true),
            (card.Status, card.Headers["Vary"], Html.IsWholePage(card.Body), sampleCard, drawn, answered, held),
            "HTMX should get the sample card alone, with its bar, once the server has held the answer back.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that the card says <c>aria-busy="true"</c> while HTMX marks it waiting for Ask
    /// again's answer, so that a screen reader is told what the busy bar shows, and that the card the answer brings
    /// says nothing of the kind. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task AskAgain_WhileTheAnswerIsOnItsWay_SaysTheCardIsBusy()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            string[] idle = await ReadBusyAsync(page).ConfigureAwait(false);
            await page.EvaluateAsync("() => document.getElementById('sample-answer').dataset.old = 'true'")
                .ConfigureAwait(false);

            // Act (When)
            await page.Locator("#sample-ask").PressAsync("Enter").ConfigureAwait(false);
            await page.WaitForSelectorAsync("#sample-answer.htmx-request").ConfigureAwait(false);
            string[] waiting = await ReadBusyAsync(page).ConfigureAwait(false);
            await page.WaitForSelectorAsync("#sample-answer:not([data-old])").ConfigureAwait(false);
            string[] answered = await ReadBusyAsync(page).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (string.Empty, "true", "true", string.Empty, "false"),
                (idle[0], waiting[0], waiting[1], answered[0], answered[1]),
                "The card should say it is busy for as long as HTMX marks it, and the answer's card should not.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Ask again pressed again while its answer is on its way, which gives up
    /// the request still running for a new one, leaves the card saying <c>aria-busy="true"</c> after the first request
    /// has ended, since HTMX still marks it for the second, and that the card the second answer brings says nothing
    /// of the kind.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task AskAgain_PressedAgainBeforeTheAnswer_KeepsTheCardBusyUntilTheLastAnswer()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.EvaluateAsync(
                    "() => { window.endedRequests = 0; document.getElementById('sample-answer').dataset.old = 'true'; "
                    + "document.addEventListener('htmx:finally:request', () => { window.endedRequests += 1; }); }")
                .ConfigureAwait(false);
            ILocator ask = page.Locator("#sample-ask");
            await ask.PressAsync("Enter").ConfigureAwait(false);
            await page.WaitForSelectorAsync("#sample-answer.htmx-request").ConfigureAwait(false);

            // Act (When)
            await ask.PressAsync("Enter").ConfigureAwait(false);
            await page.WaitForFunctionAsync("() => window.endedRequests >= 1").ConfigureAwait(false);
            string[] givenUp = await ReadBusyAsync(page).ConfigureAwait(false);
            await page.WaitForSelectorAsync("#sample-answer:not([data-old])").ConfigureAwait(false);
            string[] answered = await ReadBusyAsync(page).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("true", "true", string.Empty, "false"),
                (givenUp[0], givenUp[1], answered[0], answered[1]),
                "The card should stay busy after the first request ends, and the last answer's card should not be.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that the application's script takes away only the <c>aria-busy</c> it set: a
    /// card a view drew busy, which HTMX marks while a request it sends runs and lets go once the request has ended,
    /// leaving the card in place, still says <c>aria-busy="true"</c>, as its view drew it.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Request_FromACardDrawnBusy_LeavesTheCardItsOwnAriaBusy()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.EvaluateAsync("() => document.getElementById('sample-answer').setAttribute('aria-busy', 'true')")
                .ConfigureAwait(false);

            // Act (When)
            string[] states = await page.EvaluateAsync<string[]>(
                    "async (address) => { const card = document.getElementById('sample-answer'); "
                    + "const read = () => [card.getAttribute('aria-busy') ?? '', "
                    + "String(card.classList.contains('htmx-request'))]; "
                    + "const sent = htmx.ajax('GET', address, { source: card, target: card, swap: 'none' }); "
                    + "await new Promise((resolve) => setTimeout(resolve)); const waiting = read(); "
                    + "await sent; await new Promise((resolve) => setTimeout(resolve)); "
                    + "return [...waiting, ...read()]; }",
                    AnswerAddress)
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("true", "true", "true", "false"),
                (states[0], states[1], states[2], states[3]),
                "The card drawn busy should still say so once HTMX has let it go.");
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
    /// Reads what the sample card says of a wait: its <c>aria-busy</c>, and whether HTMX marks it waiting.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <returns>The card's <c>aria-busy</c>, or an empty string when it has none, and "true" when HTMX marks it
    /// <c>htmx-request</c>, or "false".</returns>
    private static async Task<string[]> ReadBusyAsync(IPage page)
    {
        return await page.EvaluateAsync<string[]>(
                "() => { const card = document.getElementById('sample-answer'); "
                + "return [card.getAttribute('aria-busy') ?? '', String(card.classList.contains('htmx-request'))]; }")
            .ConfigureAwait(false);
    }

    #endregion Private Methods
}
