namespace HTMX.Test.Integration.Application.Web.Pages.Components.ProgressBar;

using System;
using System.Net;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Progress bar page, at /components/progress-bar, run through the whole
/// application: invented tasks at three points on their way, each a field whose label says how far it has got, with a
/// bar drawn by the progress bar's tag helper, which sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/progress-bar";

    // An element that still carries the progress-bar attribute, which the tag helper takes away when it draws the bar.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnBar = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+progress-bar[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A bar, drawn, after the label that names it and says how far it has got: the label's own figures are the bar's.
    private static readonly Regex LabelledBar = new Regex(
        "<label for=\"(?<id>[a-z-]+)\">[^<]*: (?<label>[^<]+)</label>\\s*"
        + "<progress id=\"\\k<id>\" max=\"(?<max>\\d+)\" value=\"(?<value>\\d+)\" class=\"[^\"]*\\bh-2\\b[^\"]*\">",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // One selector list that names both browsers' part done, which each browser would drop whole.
    private static readonly Regex SharedRule = new Regex(
        "::-webkit-progress-value[^{]*,[^{]*::-moz-progress-bar|::-moz-progress-bar[^{]*,[^{]*::-webkit-progress-value",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, every bar drawn, and each named by a label that says the same as its bar.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheBars()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnBar.Count(page.Body);
        string said = string.Join(
            " | ",
            LabelledBar.Matches(page.Body).Select(static match => string.Concat(
                match.Groups["label"].Value, " = ", match.Groups["value"].Value, "/", match.Groups["max"].Value)));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, "0 of 10 steps done = 0/10 | 42% = 42/100 | 7 of 10 steps done = 7/10"),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, said),
            "The page should arrive whole, its heading unfocused, every bar drawn and named by a label that agrees.");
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
    /// Integration test to verify that the stylesheet draws the part done in each browser's own pseudo-element, each
    /// in a rule of its own, since a browser drops a whole rule for one selector it does not know.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task GetStylesheet_ThePartDone_DrawsItInEachBrowsersOwnRule()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        string stylesheet = await browser.GetStringAsync(new Uri("/css/app.css", UriKind.Relative))
            .ConfigureAwait(false);
        bool webkit = stylesheet.Contains("::-webkit-progress-value", StringComparison.Ordinal);
        bool gecko = stylesheet.Contains("::-moz-progress-bar", StringComparison.Ordinal);
        bool shared = SharedRule.IsMatch(stylesheet);

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (webkit, gecko, shared),
            "The stylesheet should draw the part done for Edge and for Firefox, never in one rule.");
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
