namespace HTMX.Test.Integration.Application.Web.Pages.Components.ItemList;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the List page, at /components/list, run through the whole application: the
/// invented people and notes, drawn by the list's tag helper, which sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/list";

    // An element that still carries the list attribute, which the tag helper takes away when it draws one. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnList = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+list[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A list the tag helper drew, by its first utilities: the ul or ol, and everything up to its end.
    private static readonly Regex DrawnList = new Regex(
        "<(?<tag>ul|ol) class=\"m-0 list-none\\b[^\"]*\">(?<rows>.*?)</\\k<tag>>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // A row's main part the tag helper drew, and its title's words.
    private static readonly Regex Title = new Regex(
        "<div class=\"min-w-0 flex-1\\b[^\"]*\">\\s*<strong>(?<title>[^<]+)</strong>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A row's actions the tag helper drew.
    private static readonly Regex Actions = new Regex(
        "<div class=\"flex shrink-0\\b",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the list's tag helper, found by the application in its new folder, draws both samples,
    /// a ul of five people, each with its actions, and an ol of three notes with none, leaving no element with the
    /// attribute that names it.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheListsWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string people = "Alex Placeholder|Casey Mockup|Drew Stub|Jordan Demo|Pat Example";
        string notes =
            "Moved the Atlas launch to the spring|Asked Group B for the sample numbers|Started the Atlas project";

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnList.Count(page.Body);
        string[] lists = [.. DrawnList.Matches(page.Body).Select(static list => Described(list))];

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            $"ul {people} 5 actions || ol {notes} 0 actions",
            string.Join(" || ", lists),
            "The people should be a ul with actions on each row, and the notes an ol with none.");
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
    /// Says what a drawn list holds: its element, its rows' titles in order, and how many rows have actions.
    /// </summary>
    /// <param name="list">The list, as the pattern found it.</param>
    /// <returns>The element's name, the titles joined by bars, and the count of rows with actions.</returns>
    private static string Described(Match list)
    {
        string rows = list.Groups["rows"].Value;
        string titles = string.Join("|", Title.Matches(rows).Select(static title => title.Groups["title"].Value));
        int actions = Actions.Count(rows);
        return $"{list.Groups["tag"].Value} {titles} {actions} actions";
    }

    #endregion Private Methods
}
