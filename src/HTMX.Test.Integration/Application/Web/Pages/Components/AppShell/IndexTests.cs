namespace HTMX.Test.Integration.Application.Web.Pages.Components.AppShell;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the App shell page, at /components/app-shell, run through the whole application:
/// the frame around every page, which is the page's sample, drawn in the layout by the app shell's tag helper, which
/// sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/app-shell";

    // An element that still carries the app-shell attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+app-shell[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The root element, drawn: it stops the window scrolling while the full nav fills a narrow window.
    private static readonly Regex Root = new Regex(
        "<html lang=\"en\" data-theme=\"[a-z]+\" class=\"menu:overflow-hidden\">",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // Each landmark of the shell, drawn, in the order the layout writes them: the header, the nav and the main content.
    // With no cookie the shell's data-nav is empty, so that the window's width decides between the full nav and a rail.
    private static readonly Regex Landmarks = new Regex(
        "<div id=\"app-shell\" data-nav=\"\" class=\"grid min-h-screen [^\"]*\">\\s*"
        + "<header class=\"sticky top-0 [^\"]*\">.*?</header>\\s*"
        + "<nav id=\"app-nav\" aria-label=\"Main\" class=\"sticky top-header [^\"]*\">.*?</nav>\\s*"
        + "<main id=\"main\" class=\"col-start-2 [^\"]*\">",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // The skip link, drawn, the first thing in the body.
    private static readonly Regex SkipLink = new Regex(
        "<body hx-boost:inherited=\"true\">\\s*<a href=\"#main\" class=\"absolute [^\"]*\\bfocus:top-2\\b[^\"]*\">"
        + "Skip to content</a>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, inside a shell whose every part is drawn: the root, the skip link first in the body, and the header,
    /// the nav and the main content in that order.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheShellAroundIt()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        bool root = Root.IsMatch(page.Body);
        bool skipLink = SkipLink.IsMatch(page.Body);
        bool landmarks = Landmarks.IsMatch(page.Body);
        (int Undrawn, bool Root, bool SkipLink, bool Landmarks) shell = (undrawn, root, skipLink, landmarks);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, (0, true, true, true)),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), shell),
            "The page should arrive whole, its heading unfocused, in a shell with every part drawn and in order.");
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
    /// Stops the application and deletes its database.
    /// </summary>
    public void Dispose()
    {
        this._application.Dispose();
    }

    #endregion Public Methods
}
