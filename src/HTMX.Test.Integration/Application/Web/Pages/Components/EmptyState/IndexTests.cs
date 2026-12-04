namespace HTMX.Test.Integration.Application.Web.Pages.Components.EmptyState;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Components.EmptyState;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Empty state page, at /components/empty-state, run through the whole application:
/// one empty state of each kind the application has, drawn by the empty state's tag helper, which sits in the page's
/// own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/empty-state";

    // An element that still carries the empty-state attribute, which the tag helper takes away when it draws one. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnEmptyState = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+empty-state[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An empty state the tag helper drew, by its first utilities, which opens with an icon hidden from screen readers
    // and then its heading, an h3 under the sample's card, and the heading's words.
    private static readonly Regex DrawnEmptyState = new Regex(
        "<div class=\"grid justify-items-center\\b[^\"]*\">\\s*<svg(?=[^>]*\\saria-hidden=\"true\")[^>]*>.*?</svg>"
        + "\\s*<h3>(?<heading>[^<]+)</h3>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // An action, a link, where it goes and its words, in whichever order the element writes its attributes.
    private static readonly Regex Action = new Regex(
        "<a(?=[^>]*\\sclass=\"inline-flex\\b)(?=[^>]*\\shref=\"(?<href>[^\"]+)\")[^>]*>(?<words>[^<]+)</a>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the empty state's tag helper, found by the application in its new folder, draws the
    /// three samples, each with its icon hidden and its heading under the card's, leaving no element with the attribute
    /// that names it, and that the two actions lead to the lists that are not empty.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheEmptyStatesWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string expected = $"No notes yet|No projects match “Zephyr”|No order has the number {IndexModel.MissingOrder}";

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnEmptyState.Count(page.Body);
        string headings = HeadingsIn(page.Body);
        string actions = ActionsIn(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (expected, "Clear filter /components/filter-box|Back to orders /components/pager"),
            (headings, actions),
            "The three empty states should be drawn, and the two actions should lead to lists that are not empty.");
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
    /// Reads the heading of each empty state the tag helper drew, in order.
    /// </summary>
    /// <param name="html">The page.</param>
    /// <returns>The headings' words, joined by bars.</returns>
    private static string HeadingsIn(string html)
    {
        return string.Join("|", DrawnEmptyState.Matches(html).Select(static match => match.Groups["heading"].Value));
    }

    /// <summary>
    /// Reads each action drawn as a button, in order: its words and where it goes.
    /// </summary>
    /// <param name="html">The page.</param>
    /// <returns>Each action's words and address, joined by bars.</returns>
    private static string ActionsIn(string html)
    {
        return string.Join("|", Action.Matches(html).Select(static match => Described(match)));
    }

    /// <summary>
    /// Says what an action is: its words, then where it goes.
    /// </summary>
    /// <param name="action">The action, as the pattern found it.</param>
    /// <returns>Its words and its address, a space apart.</returns>
    private static string Described(Match action)
    {
        string words = action.Groups["words"].Value;
        string href = action.Groups["href"].Value;
        return $"{words} {href}";
    }

    #endregion Private Methods
}
