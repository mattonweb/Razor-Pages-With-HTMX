namespace HTMX.Test.Integration.Application.Web.Pages.Components.Breadcrumbs;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Breadcrumbs page, at /components/breadcrumbs, run through the whole application:
/// a page whose own trail, drawn by the breadcrumbs' tag helper, which sits in the page's own folder, is the sample.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/breadcrumbs";

    // An element that still carries the breadcrumbs attribute, which the tag helper takes away when it draws a trail.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnBreadcrumbs = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+breadcrumbs[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A landmark labelled Breadcrumb, drawn or not, and what it holds.
    private static readonly Regex Landmark = new Regex(
        "<nav(?=[^>]*\\saria-label=\"Breadcrumb\")[^>]*>(?<trail>.*?)</nav>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // A trail the tag helper drew, by the first of its utilities, in whichever order the element writes its attributes.
    // A class's & and > are written &amp; and &gt;, so no > ends the element early.
    private static readonly Regex DrawnTrail = new Regex(
        "<nav(?=[^>]*\\saria-label=\"Breadcrumb\")(?=[^>]*\\sclass=\"\\[&amp;&gt;ol\\]:m-0 )[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A link in a trail, with where it goes.
    private static readonly Regex Crumb = new Regex(
        "<a href=\"(?<href>[^\"]*)\">(?<text>[^<]*)</a>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The current page, at the end of a trail.
    private static readonly Regex Current = new Regex(
        "<span aria-current=\"page\">(?<text>[^<]*)</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the breadcrumbs' tag helper, found by the application in its new folder, draws the
    /// page's one trail, leaving no element with the attribute that names it: Home and Components as links, and the
    /// page itself as the current page.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheTrailWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnBreadcrumbs.Count(page.Body);
        MatchCollection landmarks = Landmark.Matches(page.Body);
        int drawn = DrawnTrail.Count(page.Body);
        string trail = landmarks.Count == 1 ? landmarks[0].Groups["trail"].Value : string.Empty;
        string crumbs = string.Join(
            " | ",
            Crumb.Matches(trail).Select(match => $"{match.Groups["text"].Value} {match.Groups["href"].Value}"));
        Match last = Current.Match(trail);
        string current = last.Groups["text"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (1, 1, "Home / | Components /components", "Breadcrumbs"),
            (landmarks.Count, drawn, crumbs, current),
            "The page's one trail should be drawn, Home and Components as links and the page as the current one.");
    }

    /// <summary>
    /// Integration test to verify that the page loaded by a boosted link, as one in a trail is, arrives whole, with its
    /// heading focused, so that the keyboard starts at the top of the page.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByABoostedLink_AnswersTheWholePageWithItsHeadingFocused()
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
    /// Browser test to verify, in Edge, that a folded trail's button opens a menu of the pages it holds, which Tab
    /// enters, and that Escape gives the keyboard back.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Open_AFoldedTrail_ShowsThePagesItHolds()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            ILocator more = page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Show 3 more pages" });
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await more.ClickAsync().ConfigureAwait(false);
            string pages = await page.InnerTextAsync("#folded-trail").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Tab").ConfigureAwait(false);
            string first = await page.EvaluateAsync<string>("() => document.activeElement.textContent")
                .ConfigureAwait(false);
            await page.Keyboard.PressAsync("Escape").ConfigureAwait(false);
            bool back = await more.EvaluateAsync<bool>("button => document.activeElement === button")
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Components|Side nav|Menu", "Components", true),
                (pages.ReplaceLineEndings("|"), first, back),
                "The menu should list the three pages, take Tab, and give the keyboard back.");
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
