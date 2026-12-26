namespace HTMX.Test.Integration.Application.Web.Pages.Components.OptionCards;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Option cards page, at /components/option-cards, run through the whole
/// application: cards around radio buttons and checkboxes, drawn by the option cards' tag helper, which sits in the
/// page's own folder; and, in Edge, a click on a card's edge choosing it.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/option-cards";

    // An element that still carries the option-cards attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+option-cards[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A card, drawn around its control.
    private static readonly Regex Card = new Regex(
        "<div class=\"relative grid [^\"]*\\bhas-checked:bg-accent-subtle\\b[^\"]*\">\\s*"
        + "<input type=\"(?:radio|checkbox)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused and every part drawn.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsEveryPart()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        int cards = Card.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, 6),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, cards),
            "The page should arrive whole, its heading unfocused, with every part drawn.");
    }

    /// <summary>
    /// Integration test to verify that the page loaded by a boosted link arrives whole with its heading focused.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByABoostedLink_FocusesTheHeading()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.Boosted).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, true),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body)),
            "A boosted link should get the whole page, its heading focused.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a click near a card's corner, far from its label, chooses it, and that a
    /// card that cannot be chosen stays unchosen. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Click_NearACardsCorner_ChoosesIt()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            LocatorClickOptions corner = new LocatorClickOptions
            {
                Position = new Position { X = 8, Y = 8 },
                Force = true,
            };
            await page.Locator("div:has(> #plan-team)").ClickAsync(corner).ConfigureAwait(false);
            await page.Locator("div:has(> #plan-enterprise)").ClickAsync(corner).ConfigureAwait(false);
            bool team = await page.IsCheckedAsync("#plan-team").ConfigureAwait(false);
            bool enterprise = await page.IsCheckedAsync("#plan-enterprise").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (true, false),
                (team, enterprise),
                "The whole card should be the click target, unless it cannot be chosen.");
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
}
