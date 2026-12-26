namespace HTMX.Test.Integration.Application.Web.Pages.Components.Carousel;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Carousel page, at /components/carousel, run through the whole application: a
/// tour of the application one slide at a time, in a carousel drawn by the carousel's tag helper, which sits in the
/// page's own folder, the slide shown in the query string and the carousel answered alone to HTMX.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/carousel";

    // An element that still carries the carousel attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+carousel[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The slide, a group that says it is a slide, and where it is.
    private static readonly Regex Slide = new Regex(
        "<div(?=[^>]*\\saria-roledescription=\"slide\")(?=[^>]*\\srole=\"group\")"
        + "[^>]*\\saria-label=\"(?<place>[^\"]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The frame around the slide, a polite live region.
    private static readonly Regex Frame = new Regex(
        "<div(?=[^>]*\\saria-live=\"polite\")[^>]*\\sid=\"tour-slides\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The dot of the slide shown, which says aria-current="true".
    private static readonly Regex CurrentDot = new Regex(
        "<a(?=[^>]*\\saria-current=\"true\")[^>]*\\sid=\"carousel-slide-(?<number>[0-9]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // Previous or Next by its id, and where it goes.
    private static readonly Regex StepLink = new Regex(
        "<a(?=[^>]*\\sid=\"carousel-(?<name>previous|next)\")[^>]*\\shref=\"(?<href>[^\"]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A dot's link.
    private static readonly Regex Dot = new Regex(
        "<a[^>]*\\sid=\"carousel-slide-[0-9]+\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with every part drawn,
    /// the first slide in a live frame, five dots with the first current, and Previous going round to the last.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsTheFirstSlide()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        string place = Slide.Match(page.Body).Groups["place"].Value;
        string current = CurrentDot.Match(page.Body).Groups["number"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("1 of 5", true, 5, "1", "previous=/components/carousel?slide=5,next=/components/carousel?slide=2"),
            (place, Frame.IsMatch(page.Body), Dot.Count(page.Body), current, Steps(page.Body)),
            "The first slide should be in a live frame, its dot current, with Previous going round to the last.");
    }

    /// <summary>
    /// Integration test to verify that HTMX asking for the last slide gets the carousel alone, with Next going round
    /// to the first.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LastSlideAskedForByHtmx_AnswersTheCarouselGoingRound()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer carousel = await Requests.GetAsync(browser, Address + "?slide=5", HtmxRequest.Partial)
            .ConfigureAwait(false);
        string place = Slide.Match(carousel.Body).Groups["place"].Value;
        string current = CurrentDot.Match(carousel.Body).Groups["number"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, "5 of 5", "5"),
            (carousel.Status, Html.IsWholePage(carousel.Body), place, current),
            "HTMX should get the carousel alone at the last slide, its dot current.");
        Assert.AreEqual(
            "previous=/components/carousel?slide=4,next=/components/carousel",
            Steps(carousel.Body),
            "The last slide should go back to the fourth, or round to the first.");
    }

    /// <summary>
    /// Browser test to verify that Enter on Next morphs the next slide in, keeping the keyboard on Next and the live
    /// frame on the page, with the slide in the address, and that Back shows the first slide again.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Next_PressedFromTheKeyboard_KeepsTheKeyboardAndTheFrame()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // The frame is marked by a property of the element itself, which a morph keeps and a new element lacks.
            await page.EvaluateAsync("() => { document.getElementById('tour-slides').kept = true; }")
                .ConfigureAwait(false);

            // Act (When)
            await page.Locator("#carousel-next").FocusAsync().ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await WaitForSlideAsync(page, "2 of 5").ConfigureAwait(false);
            string[] next = await page.EvaluateAsync<string[]>(
                    "() => [document.activeElement?.id ?? '', location.search, "
                    + "String(document.getElementById('tour-slides').kept === true), "
                    + "document.querySelector('[aria-current=\"true\"]')?.id ?? '']")
                .ConfigureAwait(false);
            await page.GoBackAsync().ConfigureAwait(false);
            await WaitForSlideAsync(page, "1 of 5").ConfigureAwait(false);
            string[] back = await page.EvaluateAsync<string[]>(
                    "() => [location.search, document.getElementById('tour-slide').getAttribute('aria-label')]")
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("carousel-next", "?slide=2", "true", "carousel-slide-2"),
                (next[0], next[1], next[2], next[3]),
                "Next should show the second slide in the same frame, in the address, with the keyboard kept on it.");
            Assert.AreEqual(
                (string.Empty, "1 of 5"),
                (back[0], back[1]),
                "Back should show the first slide again.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that pressing a thumbnail shows its picture at an address that names it, with
    /// HTMX, the keyboard staying on the thumbnail, and with script off, which loads the page.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Thumbnail_Pressed_ShowsItsPicture(string scripting)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#places-2").ConfigureAwait(false);
            await page.Locator("#places-slide[aria-label='2 of 3']").WaitForAsync().ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, $"{Address}?picture=2").ConfigureAwait(false);
            string slide = await page.InnerTextAsync("#places-slide strong").ConfigureAwait(false);
            string focused = mode == Scripting.On
                ? await PageWaits.ForFocusAsync(page, "places-2").ConfigureAwait(false)
                : "places-2";

            // Assert (Then)
            Assert.AreEqual(
                ("The depot", "places-2"),
                (slide, focused),
                "The second picture should show, with the keyboard kept on its thumbnail.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that the strip takes the keyboard and an arrow key brings the
    /// next picture to its start, while the window does not scroll sideways.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Strip_ArrowKey_BringsTheNextPicture()
    {
        // Arrange (Given)
        const string Offset = "() => { const strip = document.getElementById('strip'); return Math.abs("
            + "strip.children[1].getBoundingClientRect().left - strip.getBoundingClientRect().left); }";
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.Locator("#strip").FocusAsync().ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("ArrowRight").ConfigureAwait(false);
            await page.WaitForFunctionAsync($"() => ({Offset})() < 1").ConfigureAwait(false);
            double offset = await page.EvaluateAsync<double>(Offset).ConfigureAwait(false);
            double window = await page.EvaluateAsync<double>("() => window.scrollX").ConfigureAwait(false);

            // Assert (Then)
            Assert.IsLessThan(
                1,
                offset + window,
                "The second picture should come to rest at the strip's start, the window staying where it was.");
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
    /// Reads Previous and Next: each one's name and where it goes.
    /// </summary>
    /// <param name="html">The page or the answer.</param>
    /// <returns>The links, such as <c>next=/components/carousel?slide=2</c>, separated by commas.</returns>
    private static string Steps(string html)
    {
        return string.Join(
            ",",
            StepLink.Matches(html).Select(static link => $"{link.Groups["name"].Value}={link.Groups["href"].Value}"));
    }

    /// <summary>
    /// Waits up to five seconds for the slide to be the one named, and goes on either way, so that the test reads
    /// what is there and reports it.
    /// </summary>
    /// <param name="page">The page in Edge.</param>
    /// <param name="place">Where the slide should be, such as "2 of 5".</param>
    /// <returns>A task that completes when the slide is there or the time is up.</returns>
    private static async Task WaitForSlideAsync(IPage page, string place)
    {
        try
        {
            PageWaitForFunctionOptions fiveSeconds = new PageWaitForFunctionOptions { Timeout = 5000 };
            await page.WaitForFunctionAsync(
                    $"() => document.getElementById('tour-slide')?.getAttribute('aria-label') === '{place}'",
                    null,
                    fiveSeconds)
                .ConfigureAwait(false);
        }
        catch (TimeoutException)
        {
            // The slide did not come, which the test reads and reports.
        }
    }

    #endregion Private Methods
}
