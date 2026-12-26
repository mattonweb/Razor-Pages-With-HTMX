namespace HTMX.Test.Integration.Application.Web.Pages.Components.Pager;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Pager page, at /components/pager, run through the whole application: a list of
/// invented orders under a pager, drawn by the pager's tag helper, which sits in the page's own folder, that pages by
/// key, its Previous and Next taking the page's main content with HTMX; and, in its HTMX section, the same orders in a
/// list that grows by Load more.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/pager";

    // A script that reads how many lines the page numbers take, the narrowest one's width, and how far the window
    // scrolls sideways.
    private const string NumbersLayout =
        "() => { const items = [...document.querySelectorAll('#numbered-orders li')]; "
        + "const boxes = items.map(l => l.getBoundingClientRect()); "
        + "const page = document.documentElement; "
        + "return [new Set(boxes.map(b => Math.round(b.top + b.height / 2))).size, "
        + "Math.min(...boxes.map(b => b.width)), page.scrollWidth - page.clientWidth]; }";

    // An element that still carries the pager attribute, which the pager's tag helper takes away when it draws one.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPager = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+pager[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A pager the tag helper drew at the foot of its card, by its line above it and its columns.
    private static readonly Regex DrawnPager = new Regex(
        "<footer(?=[^>]*\\sclass=\"border-t grid\\b)[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // Previous or Next as a link, by its rel, and where it goes, in whichever order the element writes them, but not
    // the numbered orders', whose addresses name a page by its number.
    private static readonly Regex PageLink = new Regex(
        "<a(?=[^>]*\\srel=\"(?<rel>prev|next)\")(?=[^>]*\\shref=\"(?<href>(?![^\"]*\\?at=)[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // Previous or Next with nowhere to go, which is not a link.
    private static readonly Regex Unavailable = new Regex(
        "<span(?=[^>]*\\saria-disabled=\"true\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An order in the list, and its number.
    private static readonly Regex Order = new Regex(
        "<strong>Order (?<number>[0-9]+)</strong>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The growing list's rows, by the ids that number them.
    private static readonly Regex GrownRow = new Regex(
        "<tr id=\"more-[0-9]+\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // Load more as a link, where it goes without HTMX and what it sends with HTMX, in whichever order it writes them.
    private static readonly Regex LoadMore = new Regex(
        "<a(?=[^>]*\\shref=\"(?<href>[^\"]+)\")(?=[^>]*\\shx-get=\"(?<get>[^\"]+)\")[^>]*>Load more</a>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the pager's tag helper, found by the application in its new folder, draws the pager
    /// under the first ten orders, and again under the growing list, leaving no element with the attribute that names
    /// the pager or one of its parts, with Next a link to the page after them and Previous not a link.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsThePagerWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPager.Count(page.Body);
        int pagers = DrawnPager.Count(page.Body);
        string orders = Range(page.Body);
        bool summary = page.Body.Contains(
            "Showing <strong>10</strong> of <strong>128</strong>",
            StringComparison.Ordinal);
        string links = Links(page.Body);
        int unavailable = Unavailable.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (2, "10001-10010", true, "next /components/pager?after=10010", 3),
            (pagers, orders, summary, links, unavailable),
            "A pager should be drawn under each list, with Next a link and Previous, here and in both examples, not.");
    }

    /// <summary>
    /// Integration test to verify that a page HTMX asks for as Next does, whole, since Next takes the page's main
    /// content, shows the orders after the cursor at the size asked for, with its heading focused, and Previous and
    /// Next keeping that size.
    /// </summary>
    [TestMethod]
    public async Task Get_PageSentByHtmx_AnswersTheWholePageAtThatPage()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, $"{Address}?after=10010&size=25", HtmxRequest.Boosted)
            .ConfigureAwait(false);
        string orders = Range(page.Body);
        bool summary = page.Body.Contains(
            "Showing <strong>25</strong> of <strong>128</strong>",
            StringComparison.Ordinal);
        bool selected = page.Body.Contains("<option value=\"25\" selected=\"selected\">", StringComparison.Ordinal);
        string links = Links(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, true),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body)),
            "HTMX should get the whole page, its heading focused.");
        Assert.AreEqual(
            (
                "10011-10035",
                true,
                true,
                "prev /components/pager?before=10011&amp;size=25 next /components/pager?after=10035&amp;size=25"),
            (orders, summary, selected, links),
            "The page should hold the 25 orders after the cursor, with Previous and Next keeping the size.");
    }

    /// <summary>
    /// Integration test to verify that each sample's links keep the other's place: Previous, Next and Rows per page
    /// carry how many rows the growing list shows, and Load more where the paged list lies, going without HTMX to the
    /// first new row and naming with HTMX the last row's order.
    /// </summary>
    [TestMethod]
    public async Task Get_PagedAndGrown_EachSampleKeepsTheOthersPlace()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, $"{Address}?after=10010&shown=30", HtmxRequest.None)
            .ConfigureAwait(false);
        Match more = LoadMore.Match(page.Body);
        bool kept = page.Body.Contains("<input type=\"hidden\" name=\"shown\" value=\"30\">", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (
                30,
                "prev /components/pager?before=10011&amp;shown=30 next /components/pager?after=10020&amp;shown=30",
                true),
            (GrownRow.Count(page.Body), Links(page.Body), kept),
            "The growing list should show 30 rows, and Previous, Next and Rows per page keep them.");
        Assert.AreEqual(
            (
                "/components/pager?after=10010&amp;shown=40#more-31",
                "/components/pager?after=10010&amp;shown=40&amp;last=10030"),
            (more.Groups["href"].Value, more.Groups["get"].Value),
            "Load more should keep the paged list's place, and with HTMX name the last row's order.");
    }

    /// <summary>
    /// Integration test to verify that HTMX's Load more, naming the last row's order, answers the next ten, from row
    /// 11, the first taking the keyboard, with the pager under them in an hx-partial, the paged list's pager in another,
    /// its Next carrying the new count, and the page's new address.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadMoreByHtmx_AnswersTheNextTen()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer more = await Requests.GetAsync(browser, $"{Address}?shown=20&last=10010", HtmxRequest.Partial)
            .ConfigureAwait(false);

        bool whole = Html.IsWholePage(more.Body);
        int rows = GrownRow.Count(more.Body);
        bool first = more.Body.Contains("<tr id=\"more-11\">", StringComparison.Ordinal);
        bool focused = more.Body.Contains("tabindex=\"-1\" autofocus=\"autofocus\"", StringComparison.Ordinal);
        bool pager = more.Body.Contains("<hx-partial hx-target=\"#more-footer\"", StringComparison.Ordinal);
        bool paged = more.Body.Contains("<hx-partial hx-target=\"#sample-orders-footer\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, 10, "10011-10020", "/components/pager?shown=20"),
            (more.Status, whole, rows, Range(more.Body), more.Headers["HX-Replace-Url"]),
            "Load more should answer rows 11 to 20 alone, with the new address.");
        Assert.AreEqual(
            (true, true, true, true, "next /components/pager?after=10010&amp;shown=20"),
            (first, focused, pager, paged, Links(more.Body)),
            "Row 11 should come first and take the keyboard, and both pagers be drawn again, Next keeping the count.");
    }

    /// <summary>
    /// Integration test to verify that the growing list stops at a hundred rows, where its pager says, in Load more's
    /// place, that the pager above pages through them all.
    /// </summary>
    [TestMethod]
    public async Task Get_AHundredShown_SaysWhereTheRestAre()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, $"{Address}?shown=100", HtmxRequest.None).ConfigureAwait(false);

        bool stops = page.Body.Contains("The list stops at 100;", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (100, false, true),
            (GrownRow.Count(page.Body), LoadMore.IsMatch(page.Body), stops),
            "A hundred rows should show, with no Load more, and the pager say where the rest are.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that pressing Load more adds the next ten under the tenth row, puts the
    /// keyboard on the first of them, and puts the new count in the address and in the paged list's Next. The console
    /// reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Press_LoadMore_AddsTheNextTenAndTakesTheKeyboardToThem()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.Locator("#more-footer a").ClickAsync().ConfigureAwait(false);
            await page.Locator("#more-20").WaitForAsync().ConfigureAwait(false);
            await page.WaitForURLAsync("**?shown=20").ConfigureAwait(false);
            int rows = await page.Locator("#more-rows tr").CountAsync().ConfigureAwait(false);
            string? row = await page.EvaluateAsync<string?>("() => document.activeElement.closest('tr')?.id")
                .ConfigureAwait(false);
            string? summary = await page.Locator("#more-footer p").TextContentAsync().ConfigureAwait(false);
            string? next = await page.Locator("#sample-orders-footer a[rel=next]").GetAttributeAsync("href")
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (20, "more-11", "Showing 20 of 128", "/components/pager?after=10010&shown=20"),
                (rows, row, summary?.Trim(), next),
                "Ten rows should come after the tenth, the keyboard go to the first, and both pagers count them.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a page number shows its page and keeps the keyboard, with HTMX and with
    /// script off, and that Next, on the last page no longer a link, gives the keyboard to the current number. The
    /// console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <param name="focused">The id of the element the keyboard should be on, empty for the page itself.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), "page-26", DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), "", DisplayName = "With script off")]
    public async Task Press_NumbersThenNext_KeepsTheKeyboardInThePager(string scripting, string focused)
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
            await page.ClickAsync("#page-26").ConfigureAwait(false);
            await page.Locator("#page-26[aria-current='page']").WaitForAsync().ConfigureAwait(false);
            await page.ClickAsync("#page-25").ConfigureAwait(false);
            await page.Locator("#page-25[aria-current='page']").WaitForAsync().ConfigureAwait(false);
            await page.ClickAsync("#page-next").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, $"{Address}?at=26").ConfigureAwait(false);
            await page.Locator("#page-26[aria-current='page']").WaitForAsync().ConfigureAwait(false);
            string keyboard = await PageWaits.ForFocusAsync(page, focused).ConfigureAwait(false);
            string? range = await page.Locator("#numbered-orders [aria-current]").GetAttributeAsync("aria-label")
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (focused, "Page 26"),
                (keyboard, range),
                "The last page should show, the keyboard on its number with HTMX.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that in a window 320px wide the page numbers stay on one line under the arrows,
    /// each at least 24px wide, and the window does not scroll sideways.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Load_OnAPhone_KeepsTheNumbersOnOneLine()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.SetViewportSizeAsync(320, 800).ConfigureAwait(false);

            // Act (When)
            await page.GotoAsync($"{Address}?at=12").ConfigureAwait(false);
            double[] measured = await page.EvaluateAsync<double[]>(NumbersLayout).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (1.0, true, 0.0),
                (measured[0], measured[1] >= 24, measured[2]),
                "The numbers should share a line, wide enough to press, and nothing scroll sideways.");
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
    /// Reads the numbers of the first and last orders in a page's paged list, or in an answer to Load more.
    /// </summary>
    /// <param name="body">The page, or the answer.</param>
    /// <returns>The first and last numbers, such as 10001-10010, or an empty text when it lists none.</returns>
    private static string Range(string body)
    {
        // The options, the examples and the growing list come after the paged list, and list the same orders.
        int options = body.IndexOf("id=\"options-heading\"", StringComparison.Ordinal);
        string list = options < 0 ? body : body[..options];
        string[] numbers = [.. Order.Matches(list).Select(match => match.Groups["number"].Value)];
        return numbers.Length == 0 ? string.Empty : $"{numbers[0]}-{numbers[numbers.Length - 1]}";
    }

    /// <summary>
    /// Reads Previous's and Next's links in a page, in order.
    /// </summary>
    /// <param name="body">The page.</param>
    /// <returns>Each link's rel and where it goes, joined by spaces.</returns>
    private static string Links(string body)
    {
        return string.Join(
            " ",
            PageLink.Matches(body).Select(match => $"{match.Groups["rel"].Value} {match.Groups["href"].Value}"));
    }

    #endregion Private Methods
}
