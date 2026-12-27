namespace HTMX.Test.Integration.Application.Web.Pages.Components.RangeSlider;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Range slider page, at /components/range-slider, run through the whole
/// application: a slider, drawn by its tag helper, which sits in the page's own folder, that limits a list of projects
/// by the size of their teams, with the size in the query string and the list answered alone to HTMX.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address, and its view of teams of at most eight.
    private const string Address = "/components/range-slider";
    private const string EightAddress = "/components/range-slider?size=8";

    // An element that still carries the range attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+range[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The slider, drawn, with its value and how HTMX sends it, its attributes in whichever order they are.
    private static readonly Regex Slider = new Regex(
        "<input(?=[^>]*\\sclass=\"[^\"]*\\baccent-accent-fill\\b)(?=[^>]*\\stype=\"range\")"
        + "(?=[^>]*\\shx-trigger=\"input changed delay:250ms\")(?=[^>]*\\shx-target=\"#projects\")"
        + "[^>]*\\svalue=\"(?<value>\\d+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A project in the list.
    private static readonly Regex Project = new Regex(
        "<strong>(?<name>[^<]+)</strong>\\s*<span>\\d+ people</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The count, in its live region on the page.
    private static readonly Regex CountRegion = new Regex(
        "<p role=\"status\" id=\"projects-count\"[^>]*>(?<count>[^<]+)</p>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own, at a size in its query string,
    /// arrives whole, with its heading left unfocused, every part drawn, the slider at that size, and only the projects
    /// no larger, counted in the live region.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_SizeLoadedByTheBrowser_ShowsTheProjectsNoLarger()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, EightAddress, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        string value = Slider.Match(page.Body).Groups["value"].Value;
        string count = CountRegion.Match(page.Body).Groups["count"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("8", "Atlas,Beacon,Compass,Lantern,Orchard", "Showing 5 of 8 projects"),
            (value, NamesIn(page.Body), count),
            "The slider should be at eight, with the five projects no larger counted.");
    }

    /// <summary>
    /// Integration test to verify that the slider's request, sent by HTMX, gets the list alone, and the count for the
    /// live region in an hx-partial, with a cache told to keep the answer apart from the page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_SizeAskedForByHtmx_AnswersTheListAndItsCount()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer answer = await Requests.GetAsync(browser, EightAddress, HtmxRequest.Partial).ConfigureAwait(false);
        bool counted = answer.Body.Contains(
            "<hx-partial hx-target=\"#projects-count\" hx-swap=\"innerHTML\">Showing 5 of 8 projects</hx-partial>",
            StringComparison.Ordinal);
        bool sliderSent = Slider.IsMatch(answer.Body);
        string vary = answer.Headers["Vary"];
        bool whole = Html.IsWholePage(answer.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", false, "Atlas,Beacon,Compass,Lantern,Orchard", true, false),
            (answer.Status, vary, whole, NamesIn(answer.Body), counted, sliderSent),
            "HTMX should get the list and the count alone, never the slider.");
    }

    /// <summary>
    /// Integration test to verify that the page with no size shows every project, and that loaded by a boosted link it
    /// focuses its heading.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByABoostedLink_ShowsEveryProjectWithItsHeadingFocused()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.Boosted).ConfigureAwait(false);
        string value = Slider.Match(page.Body).Groups["value"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, true, "20", 8),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), value, Project.Count(page.Body)),
            "A boosted link should get the whole page with every project, its heading focused.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a range's lower thumb stops at the upper one, that the values and the line
    /// between them follow, and that HTMX then says which projects are in the range, the keyboard left on the thumb.
    /// The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task End_OnTheLowerThumb_StopsAtTheUpperOne()
    {
        // Arrange (Given)
        Scripting mode = Scripting.On;
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            ILocator lower = page.Locator("#smallest-team");
            await page.GotoAsync(Address).ConfigureAwait(false);
            await lower.FocusAsync().ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("End").ConfigureAwait(false);
            await page.Locator("#team-range-found")
                .Filter(new LocatorFilterOptions { HasText = "1 of 8 projects: Harbor" })
                .WaitForAsync()
                .ConfigureAwait(false);
            string value = await lower.InputValueAsync().ConfigureAwait(false);
            string said = await page.InnerTextAsync("output[for=smallest-team]").ConfigureAwait(false);
            string? raised = await lower.GetAttributeAsync("data-raised").ConfigureAwait(false);
            string? start = await page.GetAttributeAsync("[data-range-pair] line", "x1").ConfigureAwait(false);
            string? end = await page.GetAttributeAsync("[data-range-pair] line", "x2").ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "smallest-team").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, Address + "?from=12&to=12").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("12", "12", "true", "smallest-team"),
                (value, said, raised, focused),
                "The lower thumb should stop at twelve, say so, lie on top and keep the keyboard.");
            Assert.AreEqual(
                end,
                start,
                "The line between two thumbs at one place should have no length.");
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
    /// Reads the name of each project, in order.
    /// </summary>
    /// <param name="html">The page or the answer.</param>
    /// <returns>The names, joined by commas.</returns>
    private static string NamesIn(string html)
    {
        return string.Join(",", Project.Matches(html).Select(static project => project.Groups["name"].Value));
    }

    #endregion Private Methods
}
