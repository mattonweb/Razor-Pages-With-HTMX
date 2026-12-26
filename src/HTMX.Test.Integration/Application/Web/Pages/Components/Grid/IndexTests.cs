namespace HTMX.Test.Integration.Application.Web.Pages.Components.Grid;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Grid page, at /components/grid, run through the whole application: its grids,
/// drawn by the grid's tag helper, which sits in the page's own folder; its sample grid, which sorts by the query
/// string and answers HTMX with its card alone; its Options table, a stacking grid, whose rows stack on a narrow card;
/// its report, whose header and first column stay in place; its suppliers, whose columns are chosen and exported; and
/// its stock grid, whose rows' forms each post with the row's field, which names the form from another cell.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/grid";

    // The address the Mock mugs row's form posts to, and the same with the sample grid sorted by its items.
    private const string MugsSave = "/components/grid?item=10003&handler=Save";
    private const string SortedMugsSave = "/components/grid?sort=items&dir=descending&item=10003&handler=Save";

    // The Options table's caption, which names it for assistive technology.
    private const string OptionsCaption = "The grid's options, with the attribute that names each and what it does";

    // A script that reads the Options table as Edge drew it: how many of its rows have their last cell, the sentence,
    // under their first, how many rows it has, and how far its frame scrolls sideways.
    private const string OptionsLayout =
        "() => { const table = document.querySelector('[aria-labelledby=options-heading] table'); "
        + "const rows = Array.from(table.tBodies[0].rows); const frame = table.parentElement; "
        + "const under = rows.filter(row => row.lastElementChild.getBoundingClientRect().top "
        + ">= row.firstElementChild.getBoundingClientRect().bottom).length; "
        + "return [under, rows.length, frame.scrollWidth - frame.clientWidth]; }";

    // A script that says whether the report's frame has scrolled both ways.
    private const string Scrolled =
        "() => { const f = document.getElementById('depot-frame'); return f.scrollTop > 0 && f.scrollLeft > 0; }";

    // A script that reads how far a column header is from the top of the report's frame and a row's header
    // from its left.
    private const string StickyOffsets =
        "() => { const f = document.getElementById('depot-frame'); const r = f.getBoundingClientRect(); "
        + "return [f.querySelector('thead th:last-child').getBoundingClientRect().top - r.top, "
        + "f.querySelector('tbody th').getBoundingClientRect().left - r.left]; }";

    // An element that still carries the grid attribute, which the grid's tag helper takes away when it draws one. Each
    // attribute before it is read whole, its value too, so that a class named grid, Tailwind's, does not count.
    private static readonly Regex UndrawnGrid = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+grid[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A table the tag helper drew, by the utilities only the table itself has.
    private static readonly Regex DrawnTable = new Regex(
        "<table class=\"(?:isolate )?w-full border-(?:collapse|separate)\\b",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A sample's name in the sample grid's title cell, which only a sample with no record page draws in a strong.
    private static readonly Regex SampleTitle = new Regex(
        "<strong>(?<name>[^<]+)</strong><span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the grid's tag helper, found by the application in its new folder, draws the page's
    /// nine tables, leaving no element with the attribute that names a grid or one of its parts.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsEveryGridWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnGrid.Count(page.Body);
        int drawn = DrawnTable.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, 9),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, drawn),
            "The page should arrive whole, its heading unfocused, with its nine tables drawn by the tag helper.");
    }

    /// <summary>
    /// Integration test to verify that a sort HTMX sends from the sample grid gets the grid's card alone, with its rows
    /// in the order asked for and its column's header saying so, and a cache told to keep it apart from the page.
    /// </summary>
    [TestMethod]
    public async Task Get_SortSentByHtmx_AnswersTheSampleGridSorted()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        string sorted = $"{Address}?sort=items&dir=descending";
        Answer card = await Requests.GetAsync(browser, sorted, HtmxRequest.Partial).ConfigureAwait(false);
        IEnumerable<string> names = SampleTitle.Matches(card.Body).Select(static match => match.Groups["name"].Value);
        string order = string.Join(", ", names);
        bool sampleGrid = card.Body.Contains("id=\"sample-grid\"", StringComparison.Ordinal);
        bool headerSorted = card.Body.Contains("aria-sort=\"descending\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", false, true, true),
            (card.Status, card.Headers["Vary"], Html.IsWholePage(card.Body), sampleGrid, headerSorted),
            "HTMX should get the sample grid's card alone, its Items header sorted, varying by HX-Request-Type.");
        Assert.AreEqual(
            "Drew Stub, Pat Example, Alex Placeholder, Casey Mockup, Jordan Demo",
            order,
            "The rows should come with the most items first.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that the Options table, a stacking grid, keeps its columns on a wide card and
    /// stacks its rows on a narrow one: in a window 1280px wide each row's cells sit side by side, and in a window
    /// 320px wide each row's last cell, the sentence, sits under the others. In neither does its frame scroll
    /// sideways, and in both Edge still gives a screen reader the table, its rows, its column headers and its cells.
    /// The console reports no error.
    /// </summary>
    /// <param name="width">The window's width, in pixels.</param>
    /// <param name="stacked">Whether the rows should stack.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(1280, false, DisplayName = "A window 1280px wide")]
    [DataRow(320, true, DisplayName = "A window 320px wide")]
    public async Task Load_InAWindow_StacksTheOptionsRowsOnANarrowCard(int width, bool stacked)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.SetViewportSizeAsync(width, 800).ConfigureAwait(false);

            // Act (When)
            await page.GotoAsync(Address).ConfigureAwait(false);
            int[] measured = await page.EvaluateAsync<int[]>(OptionsLayout).ConfigureAwait(false);
            TableRoles roles = await AccessibilityTree.ReadTableAsync(page, OptionsCaption).ConfigureAwait(false);
            int rows = measured[1];
            TableRoles expected = new TableRoles { Tables = 1, Rows = rows + 1, ColumnHeaders = 3, Cells = rows * 3 };

            // Assert (Then)
            Assert.AreEqual(
                (stacked ? rows : 0, 0),
                (measured[0], measured[2]),
                "Each row's sentence should sit under its other cells on a narrow card only, and nothing scroll.");
            Assert.AreEqual(
                expected,
                roles,
                "Edge should give a screen reader the table, its rows, column headers and cells, however drawn.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Integration test to verify that a stock row's form, posted with its field and its token as HTMX sends them,
    /// saves the count and answers with the row alone and a toast.
    /// </summary>
    [TestMethod]
    public async Task PostSave_CountByHtmx_AnswersTheRowAndAToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await CountAsync(browser, "15").ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, MugsSave, HtmxRequest.Partial, form).ConfigureAwait(false);
        bool row = answer.Body.TrimStart().StartsWith("<tr", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, true),
            (answer.Status, Html.IsWholePage(answer.Body), row),
            "HTMX should get the row, not a page.");
        Assert.Contains(
            "Mock mugs: 15 on hand.",
            answer.Body,
            "The answer should carry the toast that says what was saved.");
    }

    /// <summary>
    /// Integration test to verify that a count out of range, posted without HTMX, answers 422 with the whole page, in
    /// which only the row it was posted for is marked, and the sample grid is still sorted as it was.
    /// </summary>
    [TestMethod]
    public async Task PostSave_CountOutOfRangeWithoutHtmx_MarksOnlyItsRowAndKeepsTheSort()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await CountAsync(browser, "1500").ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, SortedMugsSave, HtmxRequest.None, form)
            .ConfigureAwait(false);
        int marked = answer.Body.Split("aria-invalid=\"true\"").Length - 1;
        bool sorted = answer.Body.Contains("aria-sort=\"descending\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.UnprocessableEntity, true, 1, true),
            (answer.Status, Html.IsWholePage(answer.Body), marked, sorted),
            "The page should come back refused, with one field marked and the sample grid sorted as it was.");
        Assert.Contains(
            "aria-describedby=\"on-hand-10003-error\"",
            answer.Body,
            "The Mock mugs row's field should be the one marked, naming its message.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Enter in a stock row's field, which names a form in another cell, sends
    /// that form on a page whose sample grid is sorted: the count is saved, the toast says so, and the address keeps
    /// the sort, with HTMX and with script off, when the browser posts the form itself and follows the redirect back
    /// to the stock grid. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <param name="fragment">What the address should end with after the save.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), "", DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), "#stock", DisplayName = "With script off")]
    public async Task Enter_InAStockRowsField_SavesAndKeepsTheSort(string scripting, string fragment)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            string sorted = $"{Address}?sort=items&dir=descending";
            await page.GotoAsync(sorted).ConfigureAwait(false);
            ILocator field = page.Locator("#on-hand-10003");

            // Act (When)
            await field.FillAsync("15").ConfigureAwait(false);
            await field.PressAsync("Enter").ConfigureAwait(false);
            await edge.Toast.WaitForAsync().ConfigureAwait(false);
            string? said = await edge.Toast.TextContentAsync().ConfigureAwait(false);
            Uri now = new Uri(page.Url);

            // Assert (Then)
            StockShelf shelf = this._application.Services.GetRequiredService<StockShelf>();
            Assert.AreEqual(
                ("Mock mugs: 15 on hand.", 15, sorted + fragment),
                (said?.Trim(), shelf.Find(10003)?.OnHand, now.PathAndQuery + now.Fragment),
                "The count should be saved, the toast say so, and the address keep the sort.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a stock row's save swaps that row alone: a count typed in another row and
    /// not saved stays there, and the keyboard comes back to the Save that was pressed.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Press_SaveOnAStockRow_LeavesTheOtherRowsAsTyped()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.Locator("#on-hand-10001").FillAsync("77").ConfigureAwait(false);
            await page.Locator("#on-hand-10003").FillAsync("15").ConfigureAwait(false);

            // Act (When)
            await page.Locator("#save-10003").ClickAsync().ConfigureAwait(false);
            await edge.Toast.WaitForAsync().ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "save-10003").ConfigureAwait(false);
            string typed = await page.Locator("#on-hand-10001").InputValueAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("save-10003", "77"),
                (focused, typed),
                "The keyboard should come back to Save, and the other row keep what was typed in it.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Integration test to verify that the export is a CSV file the browser saves, with the columns its address names.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task GetExport_Columns_AnswersTheFile()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer file = await Requests.GetAsync(browser, $"{Address}?handler=Export&columns=site", HtmxRequest.None)
            .ConfigureAwait(false);
        bool attached = file.Headers["Content-Disposition"].StartsWith("attachment;", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "text/csv; charset=utf-8", true),
            (file.Status, file.Headers["Content-Type"], attached),
            "The browser should get a CSV file to save.");
        Assert.Contains(
            "Supplier,Site\r\nExample Freight,North quay\r\n",
            file.Body,
            "The file should hold the column named.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a column chosen in the menu shows in the grid, in the export link and in
    /// the address: at once with HTMX, the menu staying open, and by Apply with script off. The console reports no
    /// error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <param name="open">How many menus should be open after it.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), 1, DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), 0, DisplayName = "With script off")]
    public async Task Choose_AColumn_ShowsAndExportsIt(string scripting, int open)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.ClickAsync("#columns-open").ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#columns-menu [value='email']").ConfigureAwait(false);
            if (mode == Scripting.Off)
            {
                await page.ClickAsync("#columns-menu [type='submit']").ConfigureAwait(false);
            }

            string columns = "columns=&columns=status&columns=site&columns=lead&columns=email";
            await PageWaits.ForAddressAsync(page, $"{Address}?{columns}").ConfigureAwait(false);
            int shown = await page.Locator("#supplier-grid thead th").CountAsync().ConfigureAwait(false);
            string? export = await page.GetAttributeAsync("#supplier-export", "href").ConfigureAwait(false);
            int menus = await page.Locator(":popover-open").CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (5, $"{Address}?handler=Export&{columns}", open),
                (shown, export, menus),
                "The grid and the export should have the column, and the menu stay open with HTMX.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that the report's header and first column stay in place as its frame scrolls
    /// both ways by the keyboard.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Scroll_TheReport_KeepsItsHeaderAndFirstColumn()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.SetViewportSizeAsync(500, 800).ConfigureAwait(false);
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.Locator("#depot-frame").FocusAsync().ConfigureAwait(false);
            await page.Keyboard.PressAsync("ArrowDown").ConfigureAwait(false);
            await page.Keyboard.PressAsync("ArrowRight").ConfigureAwait(false);
            await page.WaitForFunctionAsync(Scrolled).ConfigureAwait(false);
            double[] offsets = await page.EvaluateAsync<double[]>(StickyOffsets).ConfigureAwait(false);

            // Assert (Then)
            Assert.IsLessThan(
                1,
                offsets.Max(Math.Abs),
                "The header should stay at the frame's top and the first column at its left.");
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
    /// Fills in a stock row's form as the page draws it: the count, and the antiforgery token.
    /// </summary>
    /// <param name="browser">The browser that will post it.</param>
    /// <param name="count">The count typed.</param>
    /// <returns>The form's fields.</returns>
    private static async Task<IEnumerable<KeyValuePair<string, string>>> CountAsync(HttpClient browser, string count)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        return Html.Form(token, [new KeyValuePair<string, string>("Input.OnHand", count)]);
    }

    #endregion Private Methods
}
