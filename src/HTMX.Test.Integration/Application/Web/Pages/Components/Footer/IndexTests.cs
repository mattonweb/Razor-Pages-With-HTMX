namespace HTMX.Test.Integration.Application.Web.Pages.Components.Footer;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Footer page, at /components/footer, run through the whole application: the foot
/// of a front page for this application, its product and its groups of links, drawn by the footer's tag helper, which
/// sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/footer";

    // An element that still carries the footer attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+footer[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A group of links: a navigation landmark named by the heading it points to, that heading, and its title.
    private static readonly Regex Group = new Regex(
        "<nav aria-labelledby=\"(?<id>footer-[a-z]+)\"[^>]*>\\s*<h3 id=\"\\k<id>\"[^>]*>(?<title>[^<]+)</h3>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The link that leaves the application: a new tab, which it says out of sight.
    private static readonly Regex LeavingLink = new Regex(
        "<a href=\"https://github\\.com/[^\"]+\" target=\"_blank\" rel=\"noopener\"[^>]*>\\s*Source on GitHub"
        + "<span class=\"sr-only\"> \\(opens in a new tab\\)</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, every part drawn, each group a navigation landmark named by its heading, and the link that leaves
    /// the application saying it opens a new tab.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheFooter()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        string groups = string.Join(",", Group.Matches(page.Body).Select(static group => group.Groups["title"].Value));
        bool leaving = LeavingLink.IsMatch(page.Body);
        bool line = page.Body.Contains("<nav aria-label=\"Sample footer\">", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("Records,Components,Project", true, true),
            (groups, leaving, line),
            "The groups should be named by headings, the line by a label, and the source link say it opens a new tab.");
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
