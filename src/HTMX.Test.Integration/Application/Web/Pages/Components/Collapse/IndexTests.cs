namespace HTMX.Test.Integration.Application.Web.Pages.Components.Collapse;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Collapse page, at /components/collapse, run through the whole application: an
/// order's details as three collapses in a column, the middle one open, drawn by the collapse's tag helper, which sits
/// in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/collapse";

    // An element that still carries the collapse or accordion attribute, which their tag helpers take away when they
    // draw one. Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex Undrawn = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+(?:collapse|accordion)[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A collapse the tag helper drew: its opening tag, whose attributes say whether it is open and what name it has,
    // and its summary's words after the chevron.
    private static readonly Regex DrawnCollapse = new Regex(
        "<details(?<attributes>[^>]*\\sclass=\"rounded-lg border border-line\\b[^>]*)>\\s*<summary><svg[^>]*>.*?</svg>"
        + "(?<title>[^<]+)</summary>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // A collapse's body the tag helper drew.
    private static readonly Regex DrawnBody = new Regex(
        "<div class=\"pr-4 pb-4 pl-10\">",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the collapse's tag helper draws the three collapses, the middle one open, each with
    /// its chevron and its body, leaving no element with the attribute that names it.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheCollapsesWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = Undrawn.Count(page.Body);
        string order = page.Body.Split("id=\"icon-heading\"", 2)[0];
        string collapses = string.Join("|", DrawnCollapse.Matches(order).Select(static match => Described(match)));
        int bodies = DrawnBody.Count(order);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("Delivery address closed|Notes for the courier open|Billing closed", 3),
            (collapses, bodies),
            "The three collapses should be drawn, only the middle one open, each with its body.");
    }

    /// <summary>
    /// Integration test to verify that the page loaded by a boosted link arrives whole, with its heading focused, so
    /// that the keyboard starts at the top of the page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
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
    /// Browser test to verify, in Edge, that Read more shows the rest of its text, says Read less once it has, and
    /// stays where it was, with script on and with script off.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With script on")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task ReadMore_Pressed_ShowsTheRest(string scripting)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator summary = page.Locator("details:has(> summary > span) > summary");
            ILocator rest = page.GetByText("The third starts in April.").First;
            bool shownBefore = await rest.IsVisibleAsync().ConfigureAwait(false);
            await summary.ScrollIntoViewIfNeededAsync().ConfigureAwait(false);
            LocatorBoundingBoxResult? before = await summary.BoundingBoxAsync().ConfigureAwait(false);

            // Act (When)
            await summary.ClickAsync().ConfigureAwait(false);
            await rest.WaitForAsync().ConfigureAwait(false);
            string says = await summary.InnerTextAsync().ConfigureAwait(false);
            LocatorBoundingBoxResult? after = await summary.BoundingBoxAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (false, "Read less", before?.Y),
                (shownBefore, says.Trim(), after?.Y),
                "The rest should show under Read less, which should not have moved.");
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
    /// Says what a drawn collapse is: its title, whether it is open, and the name it shares, if any.
    /// </summary>
    /// <param name="collapse">The collapse, as the pattern found it.</param>
    /// <returns>Its title, then open or closed, then its name in brackets when it has one.</returns>
    private static string Described(Match collapse)
    {
        string attributes = collapse.Groups["attributes"].Value;
        bool open = Regex.IsMatch(attributes, "\\sopen(?:[\\s=]|$)", RegexOptions.None, TimeSpan.FromSeconds(1));
        Match name = Regex.Match(attributes, "\\sname=\"([^\"]+)\"", RegexOptions.None, TimeSpan.FromSeconds(1));
        string shared = name.Success ? $" [{name.Groups[1].Value}]" : string.Empty;
        return $"{collapse.Groups["title"].Value.Trim()} {(open ? "open" : "closed")}{shared}";
    }

    #endregion Private Methods
}
