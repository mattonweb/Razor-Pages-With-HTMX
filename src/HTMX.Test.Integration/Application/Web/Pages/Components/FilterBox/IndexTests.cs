namespace HTMX.Test.Integration.Application.Web.Pages.Components.FilterBox;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Filter box page, at /components/filter-box, run through the whole application: a
/// list of invented projects under a filter box, drawn by the filter box's tag helper, which sits in the page's own
/// folder, that narrows the list by the query string and answers HTMX with the list's card alone.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/filter-box";

    // An element that still carries the filter-box attribute, which the tag helper takes away when it draws one. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnFilterBox = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+filter-box[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A filter box the tag helper drew: a form with the search role and the form's first utility, in whichever order
    // the element writes its attributes.
    private static readonly Regex DrawnFilterBox = new Regex(
        "<form(?=[^>]*\\srole=\"search\")(?=[^>]*\\sclass=\"relative flex\\b)[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The filter's box, and the value it holds.
    private static readonly Regex Box = new Regex(
        "<input(?=[^>]*\\sid=\"sample-filter\")(?=[^>]*\\svalue=\"(?<value>[^\"]*)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The link that clears the filter, back to the page's own address, in whichever order the element writes its
    // attributes.
    private static readonly Regex ClearFilter = new Regex(
        "<a(?=[^>]*\\shref=\"/components/filter-box\")[^>]*>Clear filter</a>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A project in the list, and its name.
    private static readonly Regex Project = new Regex(
        "<strong>(?<name>[A-Za-z]+)</strong><span>Led by ",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the filter box's tag helper, found by the application in its new folder, draws the box
    /// over every project, empty, leaving no element with the attribute that names it.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheFilterBoxWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnFilterBox.Count(page.Body);
        int drawn = DrawnFilterBox.Count(page.Body);
        Match box = Box.Match(page.Body);
        string value = box.Groups["value"].Value;
        int projects = Project.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (1, string.Empty, 12),
            (drawn, value, projects),
            "The filter box should be drawn, empty, over every project.");
    }

    /// <summary>
    /// Integration test to verify that a filter HTMX sends as you type gets the list's card alone, narrowed by it, with
    /// the box holding what was typed, and a cache told to keep it apart from the page.
    /// </summary>
    [TestMethod]
    public async Task Get_FilterSentByHtmx_AnswersTheSampleListNarrowedByIt()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, $"{Address}?filter=pat", HtmxRequest.Partial)
            .ConfigureAwait(false);
        bool sampleList = card.Body.Contains("id=\"sample-list\"", StringComparison.Ordinal);
        Match box = Box.Match(card.Body);
        string value = box.Groups["value"].Value;
        string projects = string.Join(" ", Project.Matches(card.Body).Select(match => match.Groups["name"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", false, true, "pat", "Atlas Granite"),
            (card.Status, card.Headers["Vary"], Html.IsWholePage(card.Body), sampleList, value, projects),
            "HTMX should get the list's card alone, narrowed to Pat's two projects, varying by its header.");
    }

    /// <summary>
    /// Integration test to verify that a filter that matches nothing says so, naming the filter, and offers to clear
    /// it, with no table left in the card.
    /// </summary>
    [TestMethod]
    public async Task Get_FilterMatchesNothing_SaysSoAndOffersToClearIt()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, $"{Address}?filter=zzz", HtmxRequest.Partial)
            .ConfigureAwait(false);
        bool said = card.Body.Contains("<h3>No projects match “zzz”</h3>", StringComparison.Ordinal);
        bool clear = ClearFilter.IsMatch(card.Body);
        bool table = card.Body.Contains("<table", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (said, clear, table),
            "The card should say nothing matches and offer Clear filter, in place of the table.");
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
