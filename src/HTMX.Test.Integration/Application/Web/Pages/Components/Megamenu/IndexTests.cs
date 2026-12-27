namespace HTMX.Test.Integration.Application.Web.Pages.Components.Megamenu;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Megamenu page, at /components/megamenu, run through the whole application: a bar
/// of the brand's five sections, each a button that opens a panel of links to its component pages, drawn by the
/// megamenu's tag helper, which sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/megamenu";

    // Which panels are open, by id.
    private const string OpenPanels =
        "() => [...document.querySelectorAll('nav[aria-label=Components] [popover]')]"
        + ".filter(panel => panel.matches(':popover-open')).map(panel => panel.id).join('+') || 'none'";

    // An element that still carries the megamenu attribute, which the tag helper takes away when it draws a part. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+megamenu[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The bar, from its start tag to its end.
    private static readonly Regex Bar = new Regex(
        "<nav[^>]*aria-label=\"Components\"[^>]*>.*?</nav>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // A button, its name, and the popover that follows it, which the button opens.
    private static readonly Regex Section = new Regex(
        "<button(?=[^>]*\\sid=\"megamenu-(?<key>[a-z-]+)-button\")(?=[^>]*\\spopovertarget=\"megamenu-\\k<key>\")"
        + "[^>]*>(?<name>[^<]+)<svg.*?</svg></button>\\s*"
        + "<div(?=[^>]*\\sid=\"megamenu-\\k<key>\")(?=[^>]*\\spopover[\\s=>])[^>]*>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // A link in a panel, where it leads.
    private static readonly Regex Link = new Regex(
        "<a[^>]*\\shref=\"(?<href>/components/[^\"]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The link that says it leads to the page the user is on.
    private static readonly Regex Current = new Regex(
        "<a(?=[^>]*\\saria-current=\"page\")[^>]*\\shref=\"(?<href>[^\"]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every part drawn, and a bar of the brand's five
    /// sections, each a button that opens the popover after it, among whose links only this page's says it is current.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsFiveSectionsAndTheirPanels()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string bar = Bar.Match(page.Body).Value;
        string sections = string.Join(",", Section.Matches(bar).Select(static match => match.Groups["name"].Value));
        string current = string.Join(",", Current.Matches(bar).Select(static match => match.Groups["href"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("Layout,Navigation,Data display,Inputs,Feedback", Address),
            (sections, current),
            "The bar should hold the five sections, each opening the panel after it, and say which page is current.");
    }

    /// <summary>
    /// Integration test to verify that every link in the panels leads to a page that answers, seventy pages in all.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_EachLinkInThePanels_LeadsToAPage()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string[] links = [.. Link.Matches(Bar.Match(page.Body).Value).Select(static match => match.Groups["href"].Value)];
        List<string> failed = [];

        // Act (When)
        foreach (string link in links)
        {
            Answer answer = await Requests.GetAsync(browser, link, HtmxRequest.None).ConfigureAwait(false);
            if (answer.Status != HttpStatusCode.OK)
            {
                failed.Add($"{link}: {answer.Status}");
            }
        }

        // Assert (Then)
        Assert.AreEqual(
            (85, string.Empty),
            (links.Length, string.Join(", ", failed)),
            "The panels should hold every component's link, each to a page that answers.");
    }

    /// <summary>
    /// Browser test to verify that a button opens its panel and closes any other, that Tab goes from the button into
    /// its links, that Escape closes the panel and gives the keyboard back to the button, and that a click outside
    /// closes it too.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task ButtonsAndKeys_InTheBar_OpenOnePanelAtATime()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            List<string> seen = [];

            // Act (When)
            await page.ClickAsync("#megamenu-layout-button").ConfigureAwait(false);
            seen.Add(await page.EvaluateAsync<string>(OpenPanels).ConfigureAwait(false));
            await page.ClickAsync("#megamenu-navigation-button").ConfigureAwait(false);
            seen.Add(await page.EvaluateAsync<string>(OpenPanels).ConfigureAwait(false));
            await page.Keyboard.PressAsync("Tab").ConfigureAwait(false);
            seen.Add(await FocusedAsync(page).ConfigureAwait(false));
            await page.Keyboard.PressAsync("Escape").ConfigureAwait(false);
            seen.Add(await page.EvaluateAsync<string>(OpenPanels).ConfigureAwait(false));
            seen.Add(await FocusedAsync(page).ConfigureAwait(false));
            await page.ClickAsync("#megamenu-feedback-button").ConfigureAwait(false);
            await page.ClickAsync("h1").ConfigureAwait(false);
            seen.Add(await page.EvaluateAsync<string>(OpenPanels).ConfigureAwait(false));

            // Assert (Then)
            Assert.AreEqual(
                "megamenu-layout,megamenu-navigation,Side nav,none,megamenu-navigation-button,none",
                string.Join(",", seen),
                "One panel should be open at a time, Tab should enter it, and Escape or a click outside close it.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that each of the page's two bars places its own panel, 4px below it and as wide
    /// as it, though both name the same anchor.
    /// </summary>
    /// <param name="bar">The bar's name.</param>
    /// <param name="section">The id its button and panel share.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow("Components", "megamenu-layout", DisplayName = "The first bar")]
    [DataRow("Sample places", "sample-records", DisplayName = "The bar with an end")]
    public async Task Open_APanel_StandsUnderItsOwnBar(string bar, string section)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync($"#{section}-button").ConfigureAwait(false);
            LocatorBoundingBoxResult? above = await page.Locator($"nav[aria-label='{bar}']").BoundingBoxAsync()
                .ConfigureAwait(false);
            LocatorBoundingBoxResult? panel = await page.Locator($"#{section}").BoundingBoxAsync()
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (above?.X, above?.Width, above?.Y + above?.Height + 4),
                (panel?.X, panel?.Width, panel?.Y),
                "The panel should be 4px below its own bar and as wide as it.");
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
    /// Reads what has the keyboard: a button by its id, or a link by its place's name.
    /// </summary>
    /// <param name="page">The page in Edge.</param>
    /// <returns>The id of the button, or the name of the link's place, such as <c>Side nav</c>.</returns>
    private static Task<string> FocusedAsync(IPage page)
    {
        return page.EvaluateAsync<string>(
            "() => document.activeElement.id || document.activeElement.firstElementChild?.textContent || ''");
    }

    #endregion Private Methods
}
