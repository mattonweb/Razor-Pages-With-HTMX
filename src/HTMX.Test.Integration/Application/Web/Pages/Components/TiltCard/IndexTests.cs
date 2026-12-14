namespace HTMX.Test.Integration.Application.Web.Pages.Components.TiltCard;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Tilt card page, at /components/tilt-card, run through the whole application:
/// three links, each a card that leans away from the pointer, drawn by the tilt card's tag helper, which sits in the
/// page's own folder, and the theme's tilt variant that lets it lean.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/tilt-card";

    // An element that still carries the tilt-card attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+tilt-card[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A tilt card: the link, where it goes, the card, then the zones.
    private static readonly Regex TiltCard = new Regex(
        "<a\\s+id=\"(?<id>tilt-[a-z]+)\"\\s+href=\"(?<href>[^\"]+)\"[^>]*>\\s*<span[^>]*>.*?</span>\\s*</span>"
        + "(?<zones>(?:\\s*<span></span>)+)\\s*</a>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // A zone.
    private static readonly Regex Zone = new Regex(
        "<span></span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The tilt variant's media query, and the rules in it up to the next at-rule.
    private static readonly Regex TiltVariant = new Regex(
        "@media \\(hover: hover\\) and \\(prefers-reduced-motion: no-preference\\) \\{(?<rules>[^@]*)",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An angle a zone sets, about either axis.
    private static readonly Regex Angle = new Regex(
        "--tilt-[xy]: -?8deg",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every part drawn, and three tilt cards, each a
    /// link to a component page with the card and nine zones in it.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsThreeTiltCards()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string cards = string.Join(
            ",",
            TiltCard.Matches(page.Body).Select(static match =>
                $"{match.Groups["href"].Value}:{Zone.Count(match.Groups["zones"].Value)}"));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            "/components/carousel:9,/components/dock:9,/components/mask:9",
            cards,
            "Each tilt card should be a link to a component page, with nine zones.");
    }

    /// <summary>
    /// Integration test to verify that the stylesheet the application serves sets the angles only for a pointer that
    /// can hover with no reduced motion asked for, so that Tailwind compiled the tilt variant and the zones' classes.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_Stylesheet_TiltsOnlyForAHoveringPointer()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        string stylesheet = await browser.GetStringAsync(new Uri("/css/app.css", UriKind.Relative))
            .ConfigureAwait(false);
        int everywhere = Angle.Count(stylesheet);
        int inVariant = TiltVariant.Matches(stylesheet).Sum(static media => Angle.Count(media.Groups["rules"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (12, 12),
            (everywhere, inVariant),
            "The stylesheet should set each zone's angle, only inside the tilt variant's media query.");
    }

    /// <summary>
    /// Browser test to verify that the pointer over the top left zone turns the card so that its top left corner sinks
    /// away, and that over the middle zone the card lies flat.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Pointer_OverAZone_TiltsTheCardAndTheMiddleLaysItFlat()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator link = page.Locator("#tilt-carousel");
            await link.ScrollIntoViewIfNeededAsync().ConfigureAwait(false);
            LocatorBoundingBoxResult? box = await link.BoundingBoxAsync().ConfigureAwait(false);
            Assert.IsNotNull(box, "The first tilt card should be on the page.");

            // Act (When)
            await page.Mouse.MoveAsync(box.X + (box.Width * 0.1f), box.Y + (box.Height * 0.15f)).ConfigureAwait(false);
            string corner = await AnglesAsync(page).ConfigureAwait(false);
            await page.Mouse.MoveAsync(box.X + (box.Width * 0.5f), box.Y + (box.Height * 0.5f)).ConfigureAwait(false);
            string middle = await AnglesAsync(page).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("8deg,-8deg", ","),
                (corner, middle),
                "The top left zone should sink the top and the left away, and the middle lay the card flat.");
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
    /// Reads the angles the first tilt card's card turns by, which the zone under the pointer sets.
    /// </summary>
    /// <param name="page">The page in Edge.</param>
    /// <returns>
    /// The angles about the horizontal and the upright axis, such as <c>8deg,-8deg</c>; empty when unset.
    /// </returns>
    private static Task<string> AnglesAsync(IPage page)
    {
        return page.EvaluateAsync<string>(
            "() => { const card = getComputedStyle(document.querySelector('#tilt-carousel > :first-child')); "
            + "return card.getPropertyValue('--tilt-x') + ',' + card.getPropertyValue('--tilt-y'); }");
    }

    #endregion Private Methods
}
