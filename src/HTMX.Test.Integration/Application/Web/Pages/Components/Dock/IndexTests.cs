namespace HTMX.Test.Integration.Application.Web.Pages.Components.Dock;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Dock page, at /components/dock, run through the whole application: this
/// application's places in a dock on a phone's screen, drawn by the dock's tag helper, which sits in the page's own
/// folder, the place shown in the query string and the screen answered alone to HTMX.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/dock";

    // An element that still carries the dock attribute, which the tag helper takes away when it draws a part. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+dock[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The dock, a navigation landmark named Places.
    private static readonly Regex Dock = new Regex(
        "<nav(?=[^>]*\\saria-label=\"Places\")[^>]*\\shx-boost:inherited=\"true\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The place shown, in a polite live region, by its heading.
    private static readonly Regex Place = new Regex(
        "<div(?=[^>]*\\saria-live=\"polite\")[^>]*\\sid=\"dock-place\"[^>]*>\\s*<h3[^>]*>(?<label>[^<]+)</h3>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The current place's link, which says aria-current="page", and where it goes.
    private static readonly Regex CurrentLink = new Regex(
        "<a(?=[^>]*\\saria-current=\"page\")(?=[^>]*\\sid=\"(?<id>dock-[a-z]+)\")[^>]*\\shref=\"(?<href>[^\"]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with every part drawn,
    /// the first place shown in a live region and its link in the dock current.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsTheFirstPlace()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        Match current = CurrentLink.Match(page.Body);
        string place = Place.Match(page.Body).Groups["label"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (true, "Home", "dock-home", "/components/dock"),
            (Dock.IsMatch(page.Body), place, current.Groups["id"].Value, current.Groups["href"].Value),
            "The dock should show Home in a live region, its link current.");
    }

    /// <summary>
    /// Integration test to verify that HTMX asking for a place gets the phone's screen alone, that place shown and its
    /// link current.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_PlaceAskedForByHtmx_AnswersTheScreen()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer screen = await Requests.GetAsync(browser, Address + "?place=users", HtmxRequest.Partial)
            .ConfigureAwait(false);
        Match current = CurrentLink.Match(screen.Body);
        string place = Place.Match(screen.Body).Groups["label"].Value;
        string id = current.Groups["id"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, "Users", "dock-users", "/components/dock?place=users"),
            (screen.Status, Html.IsWholePage(screen.Body), place, id, current.Groups["href"].Value),
            "HTMX should get the screen alone at Users, its link current.");
    }

    /// <summary>
    /// Browser test to verify that Enter on a place's link morphs that place in, keeping the keyboard on the link and
    /// the live region on the page, with the place in the address, and that Back shows the first place again.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Link_PressedFromTheKeyboard_KeepsTheKeyboardAndTheLiveRegion()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // The live region is marked by a property of the element itself, which a morph keeps and a new one lacks.
            await page.EvaluateAsync("() => { document.getElementById('dock-place').kept = true; }")
                .ConfigureAwait(false);

            // Act (When)
            await page.Locator("#dock-users").FocusAsync().ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await WaitForPlaceAsync(page, "Users").ConfigureAwait(false);
            string[] users = await page.EvaluateAsync<string[]>(
                    "() => [document.activeElement?.id ?? '', location.search, "
                    + "String(document.getElementById('dock-place').kept === true), "
                    + "document.querySelector('nav[aria-label=Places] [aria-current=page]')?.id ?? '']")
                .ConfigureAwait(false);
            await page.GoBackAsync().ConfigureAwait(false);
            await WaitForPlaceAsync(page, "Home").ConfigureAwait(false);
            string[] back = await page.EvaluateAsync<string[]>(
                    "() => [location.search, document.querySelector('#dock-place h3').textContent]")
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("dock-users", "?place=users", "true", "dock-users"),
                (users[0], users[1], users[2], users[3]),
                "The link should show Users in the same live region, in the address, with the keyboard kept on it.");
            Assert.AreEqual(
                (string.Empty, "Home"),
                (back[0], back[1]),
                "Back should show Home again.");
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
    /// Waits up to five seconds for the place shown to be the one named, and goes on either way, so that the test reads
    /// what is there and reports it.
    /// </summary>
    /// <param name="page">The page in Edge.</param>
    /// <param name="label">The place's label, such as "Users".</param>
    /// <returns>A task that completes when the place is there or the time is up.</returns>
    private static async Task WaitForPlaceAsync(IPage page, string label)
    {
        try
        {
            PageWaitForFunctionOptions fiveSeconds = new PageWaitForFunctionOptions { Timeout = 5000 };
            await page.WaitForFunctionAsync(
                    $"() => document.querySelector('#dock-place h3')?.textContent === '{label}'",
                    null,
                    fiveSeconds)
                .ConfigureAwait(false);
        }
        catch (TimeoutException)
        {
            // The place did not come, which the test reads and reports.
        }
    }

    #endregion Private Methods
}
