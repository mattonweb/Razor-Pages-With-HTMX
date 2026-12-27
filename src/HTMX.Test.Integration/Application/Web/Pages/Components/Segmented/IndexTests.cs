namespace HTMX.Test.Integration.Application.Web.Pages.Components.Segmented;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Segmented control page, at /components/segmented, run through the whole
/// application: a status filter, drawn by the segmented control's tag helper, which sits in the page's own folder, over
/// a list of invented projects that shows the view the query string names and answers HTMX with its card alone.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/segmented";

    // An element that still carries the segmented attribute, which the segmented control's tag helper takes away when
    // it draws one. Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnSegmented = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+segmented[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A segment the tag helper drew, by the height and growth only a segment has, and its id, in whichever order the
    // element writes them. A class's > is written &gt;, so no > ends the element early.
    private static readonly Regex DrawnSegment = new Regex(
        "<a(?=[^>]*\\sclass=\"[^\"]*\\bh-7 grow\\b)(?=[^>]*\\sid=\"(?<id>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The segment that says it is the current view, by the same utilities, and its id.
    private static readonly Regex CurrentSegment = new Regex(
        "<a(?=[^>]*\\sclass=\"[^\"]*\\bh-7 grow\\b)(?=[^>]*\\saria-current=\"page\")"
        + "(?=[^>]*\\sid=\"(?<id>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A segment's count the tag helper drew, and its number.
    private static readonly Regex DrawnCount = new Regex(
        "<span class=\"text-xs font-normal tabular-nums\">(?<count>[^<]+)</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A project's name in the sample list's title cell.
    private static readonly Regex ProjectTitle = new Regex(
        "<strong>(?<name>[^<]+)</strong><span>Led by ",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the segmented control's tag helper, found by the application in its new folder, draws
    /// the three segments with their counts, Active current, leaving no element with the attribute that names the
    /// control or one of its parts, over the active projects.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheSegmentedControlWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnSegmented.Count(page.Body);
        string segments = Joined(DrawnSegment, "id", page.Body);
        string current = Joined(CurrentSegment, "id", page.Body);
        string counts = Joined(DrawnCount, "count", Html.Card(page.Body, "sample-list"));
        string projects = Joined(ProjectTitle, "name", page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("segment-active segment-archived segment-all", "segment-active", "4 2 6", "Atlas Compass Harbor Meadow"),
            (segments, current, counts, projects),
            "The three segments should be drawn with their counts, Active current, over the active projects.");
    }

    /// <summary>
    /// Integration test to verify that a view HTMX asks for from the sample list gets the list's card alone, with that
    /// view's segment current and its projects, and a cache told to keep it apart from the page.
    /// </summary>
    [TestMethod]
    public async Task Get_StatusSentByHtmx_AnswersTheSampleListInThatView()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, $"{Address}?status=archived", HtmxRequest.Partial)
            .ConfigureAwait(false);
        bool sampleList = card.Body.Contains("id=\"sample-list\"", StringComparison.Ordinal);
        string current = Joined(CurrentSegment, "id", card.Body);
        string projects = Joined(ProjectTitle, "name", card.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", false, true, "segment-archived", "Beacon Lantern"),
            (card.Status, card.Headers["Vary"], Html.IsWholePage(card.Body), sampleList, current, projects),
            "HTMX should get the sample list's card alone, Archived current, varying by HX-Request-Type.");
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
    /// Reads what one group of a pattern finds in a text, in order, each as often as it is found.
    /// </summary>
    /// <param name="pattern">The pattern.</param>
    /// <param name="group">The name of the group to read.</param>
    /// <param name="text">The text.</param>
    /// <returns>What the group found, in order, joined by spaces.</returns>
    private static string Joined(Regex pattern, string group, string text)
    {
        return string.Join(" ", pattern.Matches(text).Select(match => match.Groups[group].Value));
    }

    #endregion Private Methods
}
