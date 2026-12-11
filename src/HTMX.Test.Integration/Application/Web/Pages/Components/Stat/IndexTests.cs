namespace HTMX.Test.Integration.Application.Web.Pages.Components.Stat;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Stat page, at /components/stat, run through the whole application: the figures
/// for a period, drawn by the stat's tag helper, which sits in the page's own folder, in a card whose segments choose
/// the period, and which HTMX asks for alone.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address, and the year's view.
    private const string Address = "/components/stat";
    private const string YearAddress = "/components/stat?period=year";

    // An element that still carries the stat attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+stat[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A drawn tile: its label, its figure, and its change in words.
    private static readonly Regex Tile = new Regex(
        "<dt class=\"[^\"]*\">(?<label>[^<]+)</dt>\\s*<dd class=\"[^\"]*\">(?<figure>[^<]+)</dd>\\s*"
        + "<dd class=\"[^\"]*\">(?:\\s*<svg[^>]*>.*?</svg>)?\\s*(?<change>[^<]+?)\\s*</dd>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // The segment of the period shown.
    private static readonly Regex CurrentSegment = new Regex(
        "<a(?=[^>]*\\saria-current=\"page\")[^>]*\\sid=\"(?<id>segment-[a-z]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, every part drawn, and this month's four figures, each with its change in words.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsThisMonthsFigures()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        string current = CurrentSegment.Match(page.Body).Groups["id"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, "segment-month"),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, current),
            "The page should arrive whole, its heading unfocused, nothing left undrawn, in this month's view.");
        Assert.AreEqual(
            "New organizations=12 (Up 3 on last month)|Contacts added=47 (Up 6 on last month)|"
            + "Notes written=96 (Down 14 on last month)|Open requests=5 (Down 2 on last month)",
            TilesIn(page.Body),
            "Each of this month's figures should be drawn with its change.");
    }

    /// <summary>
    /// Integration test to verify that a segment followed by HTMX gets the card alone, in the period it names, with a
    /// cache told to keep it apart from the page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_YearAskedForByHtmx_AnswersTheCardAlone()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, YearAddress, HtmxRequest.Partial).ConfigureAwait(false);
        string current = CurrentSegment.Match(card.Body).Groups["id"].Value;
        string first = Tile.Match(card.Body).Groups["figure"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", false, "segment-year", "131"),
            (card.Status, card.Headers["Vary"], Html.IsWholePage(card.Body), current, first),
            "HTMX should get the card alone, in the year's view.");
    }

    /// <summary>
    /// Integration test to verify that a period's view loaded by Back arrives whole, in that period, with its heading
    /// focused, so that the keyboard starts at the top of the page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_YearRestoredByBack_AnswersTheWholePageInTheYear()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, YearAddress, HtmxRequest.HistoryRestore).ConfigureAwait(false);
        string current = CurrentSegment.Match(page.Body).Groups["id"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, true, "segment-year"),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), current),
            "Back should get the whole page in the year, its heading focused.");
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
    /// Reads each tile: its label, figure and change.
    /// </summary>
    /// <param name="html">The page or the card.</param>
    /// <returns>The tiles, joined by bars.</returns>
    private static string TilesIn(string html)
    {
        return string.Join("|", Tile.Matches(html).Select(static tile => Described(tile)));
    }

    /// <summary>
    /// Says what one tile shows.
    /// </summary>
    /// <param name="tile">The tile, as the pattern found it.</param>
    /// <returns>Its label, its figure and, in brackets, its change.</returns>
    private static string Described(Match tile)
    {
        return tile.Groups["label"].Value + "=" + tile.Groups["figure"].Value + " (" + tile.Groups["change"].Value + ")";
    }

    #endregion Private Methods
}
