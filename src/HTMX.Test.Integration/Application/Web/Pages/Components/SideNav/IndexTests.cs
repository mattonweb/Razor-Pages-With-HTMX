namespace HTMX.Test.Integration.Application.Web.Pages.Components.SideNav;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Side nav page, at /components/side-nav, run through the whole application: the
/// nav down the left of every page and the page's two samples, full and as a rail, each drawn by the side nav's tag
/// helper, which sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/side-nav";

    // The names of the page's side navs, the layout's own first.
    private const string SideNavs =
        "Main | Sample side nav, full | Sample side nav, rail | Sample side nav, with counts | "
        + "Sample side nav, with branches | Sample side nav, branches as a rail";

    // An element that still carries the side-nav attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+side-nav[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A nav's start tag, its attributes read whole.
    private static readonly Regex NavTag = new Regex(
        "<nav(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A side nav's surface, which only a nav the tag helper drew has: its right border.
    private static readonly Regex SideNavLook = new Regex(
        "\\sclass=\"[^\"]*\\bborder-r\\b",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A nav's name.
    private static readonly Regex NavName = new Regex(
        "\\saria-label=\"(?<name>[^\"]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The rail sample, drawn: a nav inside the box that says data-nav="rail", which the rail: variant reads.
    private static readonly Regex RailSample = new Regex(
        "data-nav=\"rail\">\\s*<nav aria-label=\"Sample side nav, rail\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A link drawn as the current section's: one in the Main nav and in each example, and in each of the
    // two with branches both the page's own link and the branch's link for the rail, of which one shows.
    private static readonly Regex CurrentLink = new Regex(
        "<a [^>]*aria-current=\"page\"[^>]*\\bshadow-\\[inset_3px_0_0_var\\(--accent\\)\\][^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, every part drawn, three side navs named in order, the rail sample where the rail: variant reads it,
    /// and the Components link current in each.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheNavs()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        string navs = string.Join(
            " | ",
            NavTag.Matches(page.Body)
                .Where(static tag => SideNavLook.IsMatch(tag.Value))
                .Select(static tag => NavName.Match(tag.Value).Groups["name"].Value));
        bool rail = RailSample.IsMatch(page.Body);
        int current = CurrentLink.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, SideNavs, true, 8),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, navs, rail, current),
            "The page should arrive whole, its heading unfocused, its six navs drawn, each with its place current.");
    }

    /// <summary>
    /// Integration test to verify that the page loaded by a boosted link arrives whole with its heading focused.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByABoostedLink_FocusesTheHeading()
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
    /// Browser test to verify, in Edge, that a branch opens from the keyboard onto its links, and that in a narrow
    /// window, where every nav is a rail, the branch gives way to its plain link.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Branch_OpenedAndInARail_ShowsItsLinksOrOneLink()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            ILocator nav = page.Locator("nav[aria-label='Sample side nav, with branches']");
            ILocator branch = nav.Locator("summary").First;
            ILocator inside = nav.Locator("details").First.Locator("a").First;
            ILocator railLink = nav.Locator("a[title='Records']");
            await page.SetViewportSizeAsync(1280, 800).ConfigureAwait(false);
            await page.GotoAsync(Address).ConfigureAwait(false);
            bool closed = await inside.IsVisibleAsync().ConfigureAwait(false);

            // Act (When)
            await branch.PressAsync("Enter").ConfigureAwait(false);
            string wide = await ShownAsync(inside, railLink).ConfigureAwait(false);
            await page.SetViewportSizeAsync(800, 800).ConfigureAwait(false);
            string rail = await ShownAsync(inside, railLink).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (false, "the branch's links", "the one link"),
                (closed, wide, rail),
                "The branch should open onto its links, and be one link in the rail.");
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
    /// Says which of a branch's two forms shows.
    /// </summary>
    /// <param name="inside">A link inside the open branch.</param>
    /// <param name="railLink">The plain link that takes its place in the rail.</param>
    /// <returns>The form, or that both or neither show.</returns>
    private static async Task<string> ShownAsync(ILocator inside, ILocator railLink)
    {
        bool links = await inside.IsVisibleAsync().ConfigureAwait(false);
        bool one = await railLink.IsVisibleAsync().ConfigureAwait(false);
        if (links == one)
        {
            return links ? "both" : "neither";
        }

        return links ? "the branch's links" : "the one link";
    }

    #endregion Private Methods
}
