namespace HTMX.Test.Integration.Application.Web.Pages.Components.Toolbar;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Toolbar page, at /components/toolbar, run through the whole application: a list
/// of invented projects under a toolbar, drawn by the toolbar's tag helper, which sits in the page's own folder, that
/// holds a filter box and a status filter, each keeping the other's choice, and answers HTMX with the list's card
/// alone.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/toolbar";

    // An element that still carries the toolbar attribute, which the tag helper takes away when it draws one. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnToolbar = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+toolbar[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A toolbar the tag helper drew, by its first utilities, which holds the filter box, a form with the search role,
    // and then the status filter, the navigation landmark labelled Show.
    private static readonly Regex DrawnToolbar = new Regex(
        "<div class=\"flex flex-wrap items-center gap-3 border-b\\b[^\"]*\">\\s*"
        + "<form(?=[^>]*\\srole=\"search\")[^>]*>.*?</form>\\s*<nav(?=[^>]*\\saria-label=\"Show\")[^>]*>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // The hidden input that carries the view in the filter box's form, and the view.
    private static readonly Regex HiddenView = new Regex(
        "<input(?=[^>]*\\stype=\"hidden\")(?=[^>]*\\sname=\"status\")(?=[^>]*\\svalue=\"(?<view>[^\"]*)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A segment the segmented control's tag helper drew, by the height and growth only a segment has, and where it
    // goes, in whichever order the element writes its attributes. A class's > is written &gt;, so no > ends the
    // element early.
    private static readonly Regex Segment = new Regex(
        "<a(?=[^>]*\\sclass=\"[^\"]*\\bh-7 grow\\b)(?=[^>]*\\shref=\"(?<href>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The segment that says it is the current view, by the same utilities, and its id.
    private static readonly Regex CurrentSegment = new Regex(
        "<a(?=[^>]*\\sclass=\"[^\"]*\\bh-7 grow\\b)(?=[^>]*\\saria-current=\"page\")"
        + "(?=[^>]*\\sid=\"(?<id>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A segment's count, and its number.
    private static readonly Regex Count = new Regex(
        "<span class=\"text-xs font-normal tabular-nums\">(?<count>[^<]+)</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A project in the list, and its name.
    private static readonly Regex Project = new Regex(
        "<strong>(?<name>[A-Za-z]+)</strong><span>Led by ",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The heading of the empty state that takes the list's place, and its words.
    private static readonly Regex EmptyHeading = new Regex(
        "<h3>(?<heading>[^<]+)</h3>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The link that clears the filter, and where it goes, in whichever order the element writes its attributes.
    private static readonly Regex ClearFilter = new Regex(
        "<a(?=[^>]*\\shref=\"(?<href>[^\"]+)\")[^>]*>Clear filter</a>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the toolbar's tag helper, found by the application in its new folder, draws the row
    /// with the filter box first and the status filter after it, leaving no element with the attribute that names it,
    /// over the active projects, with no hidden view, since the default view has none in its address.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheToolbarWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnToolbar.Count(page.Body);
        int drawn = DrawnToolbar.Count(page.Body);
        int hidden = HiddenView.Count(page.Body);
        string current = Joined(CurrentSegment, "id", page.Body);
        string counts = Joined(Count, "count", page.Body);
        string projects = Joined(Project, "name", page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, 1, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, drawn, hidden),
            "The page should arrive whole, its heading unfocused, with one toolbar drawn and nothing left undrawn.");
        Assert.AreEqual(
            ("segment-active", "5 3 8", "Atlas Compass Delta Falcon Harbor"),
            (current, counts, projects),
            "Active should be current, each view counted, over the active projects.");
    }

    /// <summary>
    /// Integration test to verify that a filter and a view HTMX asks for from the sample list get the list's card
    /// alone, a cache told to keep it apart from the page, with the view in the filter box's form, the filter in each
    /// segment's link, the counts of the filter's matches, and the projects in the view that the filter matches.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_FilterAndStatusSentByHtmx_AnswersTheSampleListKeepingBoth()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string segments = $"{Address}?filter=pat {Address}?filter=pat&amp;status=archived "
            + $"{Address}?filter=pat&amp;status=all";

        // Act (When)
        Answer card = await Requests.GetAsync(browser, $"{Address}?filter=pat&status=archived", HtmxRequest.Partial)
            .ConfigureAwait(false);
        bool sampleList = card.Body.Contains("id=\"sample-list\"", StringComparison.Ordinal);
        string view = Joined(HiddenView, "view", card.Body);
        string links = Joined(Segment, "href", card.Body);
        string counts = Joined(Count, "count", card.Body);
        string projects = Joined(Project, "name", card.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", false, true),
            (card.Status, card.Headers["Vary"], Html.IsWholePage(card.Body), sampleList),
            "HTMX should get the sample list's card alone, varying by HX-Request-Type.");
        Assert.AreEqual(
            ("archived", segments, "1 1 2", "Ember"),
            (view, links, counts, projects),
            "The box should keep the view, the segments the filter, and the list show the archived match.");
    }

    /// <summary>
    /// Integration test to verify that a filter that matches nothing in the view gets an empty state that names the
    /// view, rather than a table with no rows, and a Clear filter link that keeps the view.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_FilterMatchingNothingInTheView_SaysSoAndKeepsTheView()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, $"{Address}?filter=atlas&status=archived", HtmxRequest.Partial)
            .ConfigureAwait(false);
        string heading = Joined(EmptyHeading, "heading", card.Body);
        string clear = Joined(ClearFilter, "href", card.Body);
        string counts = Joined(Count, "count", card.Body);
        int projects = Project.Count(card.Body);

        // Assert (Then)
        Assert.AreEqual(
            ("No archived projects match “atlas”", $"{Address}?status=archived", "1 0 1", 0),
            (heading, clear, counts, projects),
            "The empty state should name the view, and Clear filter keep it, while Active counts the match.");
    }

    /// <summary>
    /// Integration test to verify that the list a filter left empty offers Clear filter with the id HTMX names it by,
    /// and that the card HTMX gets for that link marks the filter box autofocus: the link is not in the card it asks
    /// for, so the keyboard goes on from the box, empty again, rather than from the page's body.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_ClearFilterSentByHtmx_FocusesTheFilterBox()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        Answer empty = await Requests.GetAsync(browser, $"{Address}?filter=zzz", HtmxRequest.Partial)
            .ConfigureAwait(false);
        string id = Html.ClearFilterId(empty.Body);
        string address = Html.ClearFilterAddress(empty.Body);
        Dictionary<string, string> sentBy = new Dictionary<string, string> { ["HX-Source"] = "a#" + id };

        // Act (When)
        Answer card = await Requests.GetAsync(browser, address, HtmxRequest.Partial, sentBy).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            ("sample-clear-filter", true),
            (id, Html.Focused(card.Body, "sample-filter")),
            "Clear filter should carry its id, and the card HTMX gets for it should put the keyboard in the box.");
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
