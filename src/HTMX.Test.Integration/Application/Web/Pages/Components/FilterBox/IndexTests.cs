namespace HTMX.Test.Integration.Application.Web.Pages.Components.FilterBox;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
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
    /// Integration test to verify that the list a filter left empty offers Clear filter with the id HTMX names it by,
    /// and that the card HTMX gets for that link marks the filter box autofocus: the link is not in the card it asks
    /// for, so the keyboard goes on from the box, empty again, rather than from the page's body.
    /// </summary>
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
    /// Browser test to verify, in Edge, that Clear filter, pressed from the keyboard in the list a filter left empty,
    /// puts the keyboard in the filter box, empty again, once HTMX has drawn the list and taken the filter out of the
    /// address: the link is not in the list it asks for, and without the box's autofocus the keyboard was left on the
    /// page's body. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task ClearFilter_PressedFromTheKeyboard_PutsTheKeyboardInTheFilterBox()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync($"{Address}?filter=zzz").ConfigureAwait(false);
            ILocator clear = page.GetByRole(
                AriaRole.Link,
                new PageGetByRoleOptions { Name = "Clear filter", Exact = true });
            ILocator project = page.GetByRole(AriaRole.Cell).First;

            // Act (When)
            await clear.PressAsync("Enter").ConfigureAwait(false);
            await project.WaitForAsync().ConfigureAwait(false);
            try
            {
                PageWaitForFunctionOptions fiveSeconds = new PageWaitForFunctionOptions { Timeout = 5000 };
                await page.WaitForFunctionAsync(
                        "() => document.activeElement?.id === 'sample-filter'", null, fiveSeconds)
                    .ConfigureAwait(false);
            }
            catch (TimeoutException)
            {
                // The keyboard went somewhere else, which the test reads below and reports.
            }

            string[] left = await page.EvaluateAsync<string[]>(
                    "() => [document.activeElement?.id ?? '', document.activeElement?.value ?? '', location.search]")
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("sample-filter", string.Empty, string.Empty),
                (left[0], left[1], left[2]),
                "The keyboard should be in the filter box, empty again, and the address hold no filter.");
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
}
