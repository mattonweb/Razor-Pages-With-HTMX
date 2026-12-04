namespace HTMX.Test.Integration.Application.Web.Pages.Components.BusyBar;

using System;
using System.Diagnostics;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Components.BusyBar;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Busy bar page, at /components/busy-bar, run through the whole application: a card
/// whose busy bar, drawn by the busy bar's tag helper, which sits in the page's own folder, runs while the card waits
/// for an answer the server holds back, and which HTMX gets alone.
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
    /// Stops the application and deletes its database.
    /// </summary>
    public void Dispose()
    {
        this._application.Dispose();
    }

    #endregion Public Methods
}
