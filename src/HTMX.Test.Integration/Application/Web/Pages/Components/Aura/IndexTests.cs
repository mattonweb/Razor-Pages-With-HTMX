namespace HTMX.Test.Integration.Application.Web.Pages.Components.Aura;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Aura page, at /components/aura, run through the whole application: a light
/// around the card to start with and around a button, drawn by the aura's tag helper, which sits in the page's own
/// folder, and the theme's registered angle that turns it.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/aura";

    // An element that still carries the aura attribute, which the tag helper takes away when it draws one. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+aura[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The aura around a card, which says in words that it is the place to start, and links to the Carousel page.
    private static readonly Regex AroundCard = new Regex(
        "<div[^>]*id=\"aura-start\"[^>]*>\\s*<article[^>]*>\\s*<div[^>]*>\\s*<span[^>]*>Start here</span>\\s*"
        + "<a[^>]*href=\"/components/carousel\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The aura around a button, which links to the Carousel page.
    private static readonly Regex AroundButton = new Regex(
        "<span[^>]*id=\"aura-tour\"[^>]*><a[^>]*href=\"/components/carousel\"[^>]*>Start the tour</a></span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The angle the light starts from, registered so that it turns smoothly.
    private static readonly Regex RegisteredAngle = new Regex(
        "@property --aura-angle \\{\\s*syntax: \"<angle>\";",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The keyframes that turn the light once round.
    private static readonly Regex Turn = new Regex(
        "@keyframes aura \\{\\s*to \\{\\s*--aura-angle: 360deg;",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every aura drawn, one around the card that says
    /// "Start here" and one around a button, both to the Carousel page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsAnAuraAroundACardAndAButton()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (true, true),
            (AroundCard.IsMatch(page.Body), AroundButton.IsMatch(page.Body)),
            "An aura should surround the card that says Start here and the button, each to the Carousel page.");
    }

    /// <summary>
    /// Integration test to verify that the stylesheet the application serves registers the angle the light starts
    /// from and turns it once round, so that Tailwind kept the theme's property and keyframes.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_Stylesheet_RegistersTheAngleAndTurnsIt()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        string stylesheet = await browser.GetStringAsync(new Uri("/css/app.css", UriKind.Relative))
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (true, true),
            (RegisteredAngle.IsMatch(stylesheet), Turn.IsMatch(stylesheet)),
            "The stylesheet should register the aura's angle and turn it once round.");
    }

    /// <summary>
    /// Browser test to verify that the light is still until the pointer is over the aura, turns while it is, rests
    /// when it leaves, and turns again while the keyboard is in the aura.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task PointerAndKeyboard_OnTheAura_TurnTheLightOnlyWhileThere()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator aura = page.Locator("#aura-start");
            await aura.ScrollIntoViewIfNeededAsync().ConfigureAwait(false);
            string still = await AnimationAsync(page).ConfigureAwait(false);

            // Act (When)
            await aura.HoverAsync().ConfigureAwait(false);
            string hovered = await AnimationAsync(page).ConfigureAwait(false);
            await page.Mouse.MoveAsync(0, 0).ConfigureAwait(false);
            string left = await AnimationAsync(page).ConfigureAwait(false);
            await aura.Locator("a").FocusAsync().ConfigureAwait(false);
            await page.Keyboard.PressAsync("Shift+Tab").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Tab").ConfigureAwait(false);
            string focused = await AnimationAsync(page).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                "none,aura,none,aura",
                string.Join(",", still, hovered, left, focused),
                "The light should turn only while the pointer is over the aura or the keyboard is in it.");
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
    /// Reads the animation the aura around the card runs.
    /// </summary>
    /// <param name="page">The page in Edge.</param>
    /// <returns>The animation's name, <c>aura</c> while the light turns, or <c>none</c>.</returns>
    private static Task<string> AnimationAsync(IPage page)
    {
        return page.EvaluateAsync<string>(
            "() => getComputedStyle(document.querySelector('#aura-start')).animationName");
    }

    #endregion Private Methods
}
