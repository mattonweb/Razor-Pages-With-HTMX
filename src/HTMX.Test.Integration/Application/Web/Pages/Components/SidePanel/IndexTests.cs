namespace HTMX.Test.Integration.Application.Web.Pages.Components.SidePanel;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Side panel page, at /components/side-panel, run through the whole application:
/// invented suppliers in a grid, any one shown in the side panel drawn by the panel's tag helper, which sits in the
/// page's own folder, with the supplier in the query string, the sample's card alone for HTMX, and each supplier's own
/// page.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address, which the panel's close link leads to.
    private const string Address = "/components/side-panel";

    // An element that still carries the side-panel attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+side-panel[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A supplier's link: its id, the page it leads to without script, and what HTMX asks for instead.
    private static readonly Regex SupplierLink = new Regex(
        "<a id=\"supplier-10003\"(?=[^>]*\\shref=\"(?<href>[^\"]+)\")(?=[^>]*\\shx-get=\"(?<get>[^\"]+)\")"
        + "(?=[^>]*\\shx-push-url=\"true\")[^>]*>Placeholder Parts</a>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A row the panel shows.
    private static readonly Regex SelectedRow = new Regex(
        "<tr aria-selected=\"true\">",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The panel: an open dialog, named by its heading, which names the link that opened it.
    private static readonly Regex Panel = new Regex(
        "<dialog open aria-labelledby=\"side-panel-heading\" data-side-panel data-opened-by=\"(?<by>[^\"]+)\" "
        + "class=\"[^\"]*\\bw-\\[420px\\][^\"]*\">\\s*<header[^>]*>\\s*<div[^>]*>\\s*"
        + "<h2 id=\"side-panel-heading\">(?<name>[^<]+)</h2>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The panel's close link, which leads to the page without a panel and takes the keyboard as the panel opens.
    private static readonly Regex Close = new Regex(
        "<a id=\"side-panel-close\" hx-swap=\"outerHTML swap:200ms show:none\" data-side-panel-close aria-label=\"Close\" "
        + "autofocus href=\"/components/side-panel\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every part drawn, no panel and no row selected, and
    /// each supplier's name a link to its own page that HTMX turns into a request for its panel.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheSuppliersWithNoPanel()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        Match link = SupplierLink.Match(page.Body);
        string href = link.Groups["href"].Value;
        string get = link.Groups["get"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (false, 0, "/components/side-panel/10003", "/components/side-panel?selected=10003"),
            (Panel.IsMatch(page.Body), SelectedRow.Count(page.Body), href, get),
            "No panel should be open, and a supplier's name should lead to its page, or its panel with HTMX.");
    }

    /// <summary>
    /// Integration test to verify that a supplier HTMX asks for is answered with the sample's card alone, varying by
    /// HX-Request-Type, its row selected and the panel open on it, naming the link that opened it, its close link
    /// taking the keyboard.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_SupplierSentByHtmx_AnswersTheCardWithItsPanel()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, $"{Address}?selected=10003", HtmxRequest.Partial)
            .ConfigureAwait(false);
        bool alone = card.Body.StartsWith("<section id=\"sample-suppliers\"", StringComparison.Ordinal);
        Match panel = Panel.Match(card.Body);
        bool closes = Close.IsMatch(card.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", false, true),
            (card.Status, card.Headers["Vary"], Html.IsWholePage(card.Body), alone),
            "HTMX should get the sample's card alone, varying by HX-Request-Type.");
        Assert.AreEqual(
            ("Placeholder Parts", "supplier-10003", 1, true),
            (panel.Groups["name"].Value, panel.Groups["by"].Value, SelectedRow.Count(card.Body), closes),
            "The panel should show the supplier, its row selected, and its close link take the keyboard.");
    }

    /// <summary>
    /// Integration test to verify that a supplier's own page shows it, and that an id no supplier has answers 404.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_ASuppliersPage_ShowsItOrAnswersNotFound()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, $"{Address}/10003", HtmxRequest.None).ConfigureAwait(false);
        Answer missing = await Requests.GetAsync(browser, $"{Address}/99", HtmxRequest.None).ConfigureAwait(false);
        bool named = page.Body.Contains("<h1 tabindex=\"-1\">Placeholder Parts</h1>", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, true, HttpStatusCode.NotFound),
            (page.Status, Html.IsWholePage(page.Body), named, missing.Status),
            "A supplier's page should show it whole, and an id no supplier has should answer 404.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Enter on a supplier's name opens it: in the side panel with HTMX, at an
    /// address that selects it, the close link taking the keyboard; and on its own page with script off. The console
    /// reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Enter_OnASupplier_OpensIt(string scripting)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.FocusAsync("#supplier-10003").ConfigureAwait(false);
            string address = mode == Scripting.On ? $"{Address}?selected=10003" : $"{Address}/10003";

            // Act (When)
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, address).ConfigureAwait(false);
            string heading = mode == Scripting.On
                ? await page.TextContentAsync("#side-panel-heading").ConfigureAwait(false) ?? string.Empty
                : await page.TextContentAsync("h1").ConfigureAwait(false) ?? string.Empty;
            string focused = mode == Scripting.On
                ? await PageWaits.ForFocusAsync(page, "side-panel-close").ConfigureAwait(false)
                : "a new page";

            // Assert (Then)
            Assert.AreEqual(
                ("Placeholder Parts", mode == Scripting.On ? "side-panel-close" : "a new page"),
                (heading, focused),
                "The supplier should open, in the panel with HTMX, its close link taking the keyboard.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that an open panel closes, at the address without it: by Escape with HTMX, the
    /// keyboard going back to the supplier's name that opened it, and by its close link with script off, which loads
    /// the page. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "By Escape, with HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "By its close link, with script off")]
    public async Task Close_AnOpenPanel_ClosesIt(string scripting)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync($"{Address}?selected=10003").ConfigureAwait(false);
            await PageWaits.ForFocusAsync(page, "side-panel-close").ConfigureAwait(false);

            // Act (When)
            if (mode == Scripting.On)
            {
                await page.Keyboard.PressAsync("Escape").ConfigureAwait(false);
            }
            else
            {
                await page.ClickAsync("#side-panel-close").ConfigureAwait(false);
            }

            await PageWaits.ForAddressAsync(page, Address).ConfigureAwait(false);
            ILocator panel = page.Locator("[data-side-panel]");
            await panel.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Detached })
                .ConfigureAwait(false);
            string focused = mode == Scripting.On
                ? await PageWaits.ForFocusAsync(page, "supplier-10003").ConfigureAwait(false)
                : "a new page";
            int panels = await panel.CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (0, mode == Scripting.On ? "supplier-10003" : "a new page"),
                (panels, focused),
                "The panel should close, the keyboard back on the supplier's name when HTMX closed it.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a request refused in the modal panel keeps the panel open and what was
    /// typed, with the keyboard on the input to mend, and that one mended closes it, with HTMX and with script off.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Send_ARequestThenMendIt_KeepsThePanelOpenUntilItPasses(string scripting)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.ClickAsync("#request-open").ConfigureAwait(false);
            await page.FillAsync("#Input_Name", "Test Tiles").ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#request-send").ConfigureAwait(false);
            await page.Locator("#Input_Email[aria-invalid=true]").WaitForAsync().ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "Input_Email").ConfigureAwait(false);
            string kept = await page.InputValueAsync("#Input_Name").ConfigureAwait(false);
            await page.FillAsync("#Input_Email", "tiles@example.com").ConfigureAwait(false);
            await page.ClickAsync("#request-send").ConfigureAwait(false);
            await edge.Toast.WaitForAsync().ConfigureAwait(false);
            int open = await page.Locator("#request-panel[open]").CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Input_Email", "Test Tiles", 0),
                (focused, kept, open),
                "The panel should stay open with what was typed until the request passes, and then close.");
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
