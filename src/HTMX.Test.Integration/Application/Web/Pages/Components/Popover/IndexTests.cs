namespace HTMX.Test.Integration.Application.Web.Pages.Components.Popover;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Popover page, at /components/popover, run through the whole application: every
/// part drawn by its tag helper, which sits in the page's own folder; and, in Edge, details fetched as a popover first
/// opens, a list filtered from one, and one that finds room by its button.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/popover";

    // An element that still carries the popover-panel attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+popover-panel[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole with every part drawn, its heading focused only when a
    /// boosted link loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public async Task Get_ThePage_DrawsEveryPart(string kind, bool focused)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, Enum.Parse<HtmxRequest>(kind)).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, focused, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, with every part drawn.");
    }

    /// <summary>
    /// Integration test to verify that a supplier's details come alone, and that an id no supplier has answers 404.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_ASuppliersDetails_AnswersThemAloneOrNotFound()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string details = Address + "?handler=Supplier&id=";

        // Act (When)
        Answer found = await Requests.GetAsync(browser, details + "10003", HtmxRequest.Partial).ConfigureAwait(false);
        Answer missing = await Requests.GetAsync(browser, details + "99", HtmxRequest.Partial).ConfigureAwait(false);
        bool named = found.Body.Contains("parts@example.com", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, true, HttpStatusCode.NotFound),
            (found.Status, Html.IsWholePage(found.Body), named, missing.Status),
            "The details should come alone, and an id no supplier has should answer 404.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a popover fetches its details once, the first time it opens, and that
    /// Escape closes it with the keyboard on its button. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Open_TheDetailsTwice_FetchesThemOnce()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            int asked = 0;
            page.Request += (_, request) =>
                asked += request.Url.Contains("handler=Supplier", StringComparison.Ordinal) ? 1 : 0;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator opener = page.Locator("[popovertarget='supplier-popover']").First;
            int before = asked;

            // Act (When)
            await opener.ClickAsync().ConfigureAwait(false);
            await page.Locator("#supplier-details dl").WaitForAsync().ConfigureAwait(false);
            await page.Keyboard.PressAsync("Escape").ConfigureAwait(false);
            bool back = await opener.EvaluateAsync<bool>("button => document.activeElement === button")
                .ConfigureAwait(false);
            await opener.ClickAsync().ConfigureAwait(false);
            bool shown = await page.Locator("#supplier-details dl").IsVisibleAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (0, 1, true, true),
                (before, asked, back, shown),
                "The details should be fetched once, as the popover first opens, and kept.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a site chosen in the popover filters the list and is in the address: at
    /// once with HTMX, the popover staying open, and by Apply with script off.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <param name="open">How many popovers should be open after it.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), 1, DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), 0, DisplayName = "With script off")]
    public async Task Choose_ASite_FiltersTheList(string scripting, int open)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.ClickAsync("#filter-open").ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#site-north-quay").ConfigureAwait(false);
            if (mode == Scripting.Off)
            {
                await page.ClickAsync("#filter-popover [type='submit']").ConfigureAwait(false);
            }

            await PageWaits.ForAddressAsync(page, $"{Address}?site=North+quay").ConfigureAwait(false);
            int shown = await page.Locator("#filter-list li").CountAsync().ConfigureAwait(false);
            int popovers = await page.Locator(":popover-open").CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (2, open),
                (shown, popovers),
                "The list should hold the site's suppliers, and the popover stay open with HTMX.");
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a popover opens beside its button in a wide window, and below it in a
    /// window with no room beside it, never over it.
    /// </summary>
    /// <param name="window">The window's width.</param>
    /// <param name="below">Whether the popover should be below its button.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(1200, false, DisplayName = "In a wide window")]
    [DataRow(320, true, DisplayName = "On a phone")]
    public async Task Open_OnTheLeft_GoesBelowWithoutRoom(int window, bool below)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.SetViewportSizeAsync(window, 800).ConfigureAwait(false);
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator opener = page.Locator("[popovertarget='side-left']");

            // Act (When)
            await opener.ClickAsync().ConfigureAwait(false);
            LocatorBoundingBoxResult? button = await opener.BoundingBoxAsync().ConfigureAwait(false);
            LocatorBoundingBoxResult? panel = await page.Locator("#side-left").BoundingBoxAsync().ConfigureAwait(false);
            bool isBelow = panel?.Y >= button?.Y + button?.Height;
            bool isLeft = panel?.X + panel?.Width <= button?.X;

            // Assert (Then)
            Assert.AreEqual(
                (below, !below),
                (isBelow, isLeft),
                "The popover should be left of its button where it fits, and below it otherwise.");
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
