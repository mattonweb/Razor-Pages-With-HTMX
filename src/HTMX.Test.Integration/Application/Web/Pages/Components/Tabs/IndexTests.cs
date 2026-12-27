namespace HTMX.Test.Integration.Application.Web.Pages.Components.Tabs;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Tabs page, at /components/tabs, run through the whole application: a sample
/// record whose tabs, drawn by the tabs' tag helper, which sits in the page's own folder, each show one of its sections
/// by the query string, and answer HTMX with the record's card alone.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/tabs";

    // An element that still carries the tabs attribute, which the tabs' tag helper takes away when it draws one. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnTabs = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+tabs[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A tab the tag helper drew, by the bar only a tab has, and its id, in whichever order the element writes them. A
    // class's > is written &gt;, so no > ends the element early.
    private static readonly Regex DrawnTab = new Regex(
        "<a(?=[^>]*\\sclass=\"-mb-px\\b)(?=[^>]*\\sid=\"(?<id>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The tab that says its section is the one shown, by the same utility, and its id.
    private static readonly Regex CurrentTab = new Regex(
        "<a(?=[^>]*\\sclass=\"-mb-px\\b)(?=[^>]*\\saria-current=\"page\")"
        + "(?=[^>]*\\sid=\"(?<id>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A tab's count the tag helper drew, and its number.
    private static readonly Regex DrawnCount = new Regex(
        "<span class=\"min-w-5 rounded-full\\b[^\"]*\">(?<count>[^<]+)</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An entry in the History or Notes section, by the line that says when it was written.
    private static readonly Regex Entry = new Regex(
        "(?:Saved|Written) <time datetime=\"(?<day>[0-9-]+)\">",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the tabs' tag helper, found by the application in its new folder, draws the record's
    /// three tabs with their counts, Details current, leaving no element with the attribute that names the tabs or one
    /// of their parts, over the record's details.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheTabsWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnTabs.Count(page.Body);
        string sample = Html.Card(page.Body, "sample-record");
        string tabs = Joined(DrawnTab, "id", sample);
        string current = Joined(CurrentTab, "id", sample);
        string counts = Joined(DrawnCount, "count", sample);
        bool details = page.Body.Contains("<dd>pat@example.com</dd>", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("tab-details tab-history tab-notes", "tab-details", "3 4", true),
            (tabs, current, counts, details),
            "The three tabs should be drawn with their counts, Details current, over the record's details.");
    }

    /// <summary>
    /// Integration test to verify that a section HTMX asks for from the sample record gets the record's card alone,
    /// with that section's tab current and as many entries as its count says, and a cache told to keep it apart from
    /// the page.
    /// </summary>
    [TestMethod]
    public async Task Get_SectionSentByHtmx_AnswersTheSampleRecordWithThatSection()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, $"{Address}?section=notes", HtmxRequest.Partial)
            .ConfigureAwait(false);
        bool sampleRecord = card.Body.Contains("id=\"sample-record\"", StringComparison.Ordinal);
        string current = Joined(CurrentTab, "id", card.Body);
        int entries = Entry.Count(card.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", false, true, "tab-notes", 4),
            (card.Status, card.Headers["Vary"], Html.IsWholePage(card.Body), sampleRecord, current, entries),
            "HTMX should get the record's card alone, Notes current with its four notes, varying by its header.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a tab of the vertical example swaps the example alone, puts its section in
    /// the address and keeps the keyboard, and that the tabs are a column in a wide window and a row in a narrow one.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Press_AVerticalTab_SwapsTheExampleAndKeepsTheKeyboard()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            const string InAColumn =
                "() => { const [first, second] = document.querySelectorAll('#workspace-settings a');"
                + " return second.offsetTop > first.offsetTop && second.offsetLeft === first.offsetLeft; }";
            await page.SetViewportSizeAsync(1280, 800).ConfigureAwait(false);
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.EvaluateAsync("() => { document.querySelector('h1').dataset.kept = 'yes'; }")
                .ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#setting-members").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, Address + "?setting=members").ConfigureAwait(false);
            await page.Locator("#setting-members[aria-current='page']").WaitForAsync().ConfigureAwait(false);
            await PageWaits.ForFocusAsync(page, "setting-members").ConfigureAwait(false);
            int kept = await page.Locator("h1[data-kept]").CountAsync().ConfigureAwait(false);
            bool column = await page.EvaluateAsync<bool>(InAColumn).ConfigureAwait(false);
            await page.SetViewportSizeAsync(560, 800).ConfigureAwait(false);
            bool narrowColumn = await page.EvaluateAsync<bool>(InAColumn).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (1, true, false),
                (kept, column, narrowColumn),
                "Only the example should be swapped, and its tabs be a column where there is room for one.");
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
