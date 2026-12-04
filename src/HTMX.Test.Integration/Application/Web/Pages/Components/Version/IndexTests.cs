namespace HTMX.Test.Integration.Application.Web.Pages.Components.Version;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Version badge page, at /components/version, run through the whole application:
/// an invented record's versions, newest first, and three longer numbers, drawn by the version badge's tag helper,
/// which sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/version";

    // An element that still carries the version attribute, which the tag helper takes away when it draws a badge. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnVersion = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+version[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A badge the tag helper drew, by the height only a badge has, and its number.
    private static readonly Regex DrawnBadge = new Regex(
        "<span class=\"inline-grid h-\\[22px\\][^\"]*\">(?<number>[^<]+)</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The current version's badge, by its fill, and its number.
    private static readonly Regex CurrentBadge = new Regex(
        "<span class=\"inline-grid h-\\[22px\\][^\"]*\\sbg-brand\\s[^\"]*\">(?<number>[^<]+)</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the version badge's tag helper, found by the application in its new folder, draws every
    /// badge, the versions newest first and then the longer numbers, with only the current version filled, leaving no
    /// element with the attribute that names it.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheBadgesWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnVersion.Count(page.Body);
        string badges = Joined(DrawnBadge, page.Body);
        string current = Joined(CurrentBadge, page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("v5 v4 v3 v2 v1 v3 v12 v128", "v5"),
            (badges, current),
            "Every badge should be drawn, the versions newest first, with only the current version filled.");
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
    /// Stops the application and deletes its database.
    /// </summary>
    public void Dispose()
    {
        this._application.Dispose();
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Reads the number of each badge a pattern finds, in order.
    /// </summary>
    /// <param name="pattern">The pattern.</param>
    /// <param name="html">The page.</param>
    /// <returns>The badges' numbers, joined by spaces.</returns>
    private static string Joined(Regex pattern, string html)
    {
        return string.Join(" ", pattern.Matches(html).Select(static match => match.Groups["number"].Value));
    }

    #endregion Private Methods
}
