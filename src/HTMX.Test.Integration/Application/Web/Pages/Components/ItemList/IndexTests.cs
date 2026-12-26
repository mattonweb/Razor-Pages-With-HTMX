namespace HTMX.Test.Integration.Application.Web.Pages.Components.ItemList;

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
/// Contains integration tests for the List page, at /components/list, run through the whole application: the
/// invented people and notes, drawn by the list's tag helper, which sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/list";

    // What the list's end says that makes it ask for more as it comes into view, as an attribute, not as the HTMX
    // section's words, which quote it.
    private const string Revealed = " hx-trigger=\"revealed\"";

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

    // The organization Load more names, the last of the items the page shows, in its HTMX address.
    private static readonly Regex LastItem = new Regex(
        "shown=20&amp;after=(\\d+)",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the list's tag helper, found by the application in its new folder, draws the first two
    /// examples, a ul of five people, each with its actions, and an ol of three notes with none, leaving no element with the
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
        string[] lists = [.. DrawnList.Matches(page.Body).Take(2).Select(static list => Described(list))];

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
    /// Integration test to verify that only the growing list's end asks for more as it comes into view, at the next
    /// ten's address marked as a scrolled load, and that at a hundred items nothing does.
    /// </summary>
    /// <param name="shown">How many items the address asks for.</param>
    /// <param name="growing">How many items should ask for more.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(10, 1, DisplayName = "Ten items")]
    [DataRow(100, 0, DisplayName = "A hundred items")]
    public async Task Get_ThePage_OnlyTheListsEndGrowsIt(int shown, int growing)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, $"{Address}?shown={shown}", HtmxRequest.None)
            .ConfigureAwait(false);
        int asking = page.Body.Split(Revealed).Length - 1;
        string expected = $"<div id=\"more-next\" hx-get=\"/components/list?shown={shown + 10}&amp;after=";
        bool endAsks = page.Body.Contains(expected, StringComparison.Ordinal);
        bool scrolled = page.Body.Contains("&amp;scrolled=True\"", StringComparison.OrdinalIgnoreCase);

        // Assert (Then)
        Assert.AreEqual(
            (growing, growing == 1, growing == 1),
            (asking, endAsks, scrolled),
            "Only the list's end should ask for more, as a scrolled load, and nothing at a hundred.");
    }

    /// <summary>
    /// Integration test to verify that a load the list's end sends answers the next ten with no item taking the
    /// keyboard, and writes what came into the status line, where a load Load more sends puts the keyboard on the first
    /// new item and writes nothing there; both draw the pager and the list's end again and name the new address.
    /// </summary>
    /// <param name="scrolled">Whether the last item sent the load, rather than a press of Load more.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(true, DisplayName = "The list's end, as it comes into view")]
    [DataRow(false, DisplayName = "Load more, pressed")]
    public async Task Get_ALoadByHtmx_TakesTheKeyboardOnlyWhenPressed(bool scrolled)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string last = LastItem.Match(page.Body).Groups[1].Value;
        string marker = scrolled ? "&scrolled=true" : string.Empty;

        // Act (When)
        Answer more = await Requests.GetAsync(browser, $"{Address}?shown=20&after={last}{marker}", HtmxRequest.Partial)
            .ConfigureAwait(false);
        bool first = more.Body.Contains("<li id=\"more-11\"", StringComparison.Ordinal);
        bool focused = more.Body.Contains("autofocus", StringComparison.Ordinal);
        bool said = more.Body.Contains("hx-target=\"#more-status\"", StringComparison.Ordinal);
        bool redrawn = more.Body.Contains("hx-target=\"#more-pager\"", StringComparison.Ordinal)
            && more.Body.Contains("hx-target=\"#more-next\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (false, true, !scrolled, scrolled, true, "/components/list?shown=20"),
            (Html.IsWholePage(more.Body), first, focused, said, redrawn, more.Headers["HX-Replace-Url"]),
            "Only a pressed load should take the keyboard, and only a scrolled one write to the status line.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that scrolling the growing list's last item into view adds the next ten after
    /// it, moves no keyboard, says what came in the status line, and puts the new count in the address. The console
    /// reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Scroll_ToTheLastItem_AddsTheNextTenWithoutMovingTheKeyboard()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            int before = await page.Locator("#more-rows > li").CountAsync().ConfigureAwait(false);

            // Act (When)
            await page.Locator("#more-10").ScrollIntoViewIfNeededAsync().ConfigureAwait(false);
            await page.Locator("#more-11").WaitForAsync().ConfigureAwait(false);
            await page.WaitForURLAsync("**?shown=20").ConfigureAwait(false);
            string focused = await page.EvaluateAsync<string>("() => document.activeElement.tagName")
                .ConfigureAwait(false);
            string? said = await page.Locator("#more-status").TextContentAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (10, "BODY", "Organizations 11 to 20 added; 20 of 946 shown."),
                (before, focused, said?.Trim()),
                "Ten items should come after the tenth, the keyboard stay put, and the status line say so.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that the keyboard on the last item's link, which brings the item into view,
    /// goes on into the items that load brings with Tab, since they come after it.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Tab_FromTheLastItem_GoesOnIntoTheNewItems()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.Locator("#more-10 a").FocusAsync().ConfigureAwait(false);
            await page.Locator("#more-11").WaitForAsync().ConfigureAwait(false);
            await page.Keyboard.PressAsync("Tab").ConfigureAwait(false);
            string? item = await page.EvaluateAsync<string?>("() => document.activeElement.closest('li')?.id")
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                "more-11",
                item,
                "Tab from the tenth item should go on to the eleventh.");
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that pressing Load more adds the next ten and puts the keyboard on the first
    /// of them, leaving no request behind to add them again, and that the list stops growing at a hundred items however
    /// far it is scrolled, its end asking for no more and the pager then saying where the rest are.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task LoadMoreThenScroll_ToTheEnd_StopsAtAHundredItems()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.Locator("#more-link").ClickAsync().ConfigureAwait(false);
            await page.Locator("#more-20").WaitForAsync().ConfigureAwait(false);
            string? pressed = await page.EvaluateAsync<string?>("() => document.activeElement.closest('li')?.id")
                .ConfigureAwait(false);
            for (int shown = 20; shown < 100; shown += 10)
            {
                await page.Locator($"#more-{shown}").ScrollIntoViewIfNeededAsync().ConfigureAwait(false);
                await page.Locator($"#more-{shown + 1}").WaitForAsync().ConfigureAwait(false);
            }

            await page.Locator("#more-100").ScrollIntoViewIfNeededAsync().ConfigureAwait(false);
            await page.WaitForURLAsync("**?shown=100").ConfigureAwait(false);
            int items = await page.Locator("#more-rows > li").CountAsync().ConfigureAwait(false);
            int asking = await page.Locator("#more-next[hx-get]").CountAsync().ConfigureAwait(false);
            string? pager = await page.Locator("#more-pager").TextContentAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("more-11", 100, 0, true),
                (pressed, items, asking, pager?.Contains("The list stops at 100", StringComparison.Ordinal)),
                "Load more should take the keyboard to item 11, and the list stop at a hundred, saying so.");
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a switch in a row saves with a toast, at once with HTMX, keeping the
    /// keyboard, and by Apply with script off. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <param name="focused">The id of the element the keyboard should be on, empty for the page itself.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), "setting-mentions", DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), "", DisplayName = "With script off")]
    public async Task Turn_ASettingOn_Saves(string scripting, string focused)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("label[for='setting-mentions']").ConfigureAwait(false);
            if (mode == Scripting.Off)
            {
                await page.ClickAsync("#digest-form [type='submit']").ConfigureAwait(false);
            }

            await edge.Toast.WaitForAsync().ConfigureAwait(false);
            string? said = await edge.Toast.TextContentAsync().ConfigureAwait(false);
            int on = await page.Locator("#digest-form :checked").CountAsync().ConfigureAwait(false);
            string keyboard = await PageWaits.ForFocusAsync(page, focused).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Saved: 2 of 3 settings on. Nothing was kept.", 2, focused),
                (said?.Trim(), on, keyboard),
                "The setting should be saved, the toast say so, and the switch keep the keyboard with HTMX.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a supplier pressed in the list becomes its one current row, with the
    /// details beside it, at an address of its own, with HTMX and with script off. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Press_ASupplier_ShowsItsDetails(string scripting)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#supplier-10003").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, $"{Address}?supplier=10003").ConfigureAwait(false);
            string? current = await page.Locator("#supplier-browser [aria-current]").TextContentAsync()
                .ConfigureAwait(false);
            string? shown = await page.Locator("#supplier-shown-name").TextContentAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Placeholder Parts", "Placeholder Parts"),
                (current, shown),
                "The supplier pressed should be the current row, its details beside it.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Integration test to verify that the people chosen, posted by HTMX with the form's token, come back as the form
    /// alone, still chosen, with a toast.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task PostInvite_ByHtmx_AnswersTheFormAndAToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form =
            Html.Form(token, [new KeyValuePair<string, string>("person", "10002")]);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, $"{Address}?handler=Invite", HtmxRequest.Partial, form)
            .ConfigureAwait(false);
        int chosen = answer.Body.Split("checked=\"checked\"").Length - 1;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, 1),
            (answer.Status, Html.IsWholePage(answer.Body), chosen),
            "HTMX should get the form alone, with one person chosen.");
        Assert.Contains(
            "1 person chosen. No invitation was sent.",
            answer.Body,
            "The answer should carry the toast.");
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
