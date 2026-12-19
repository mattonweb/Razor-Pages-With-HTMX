namespace HTMX.Test.Integration.Application.Web.Pages.Components.BulkBar;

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
/// Contains integration tests for the Bulk bar page, at /components/bulk-bar, run through the whole application:
/// invented tasks in a grid with a selection column, and the bulk bar drawn by the bar's tag helper, which sits in the
/// page's own folder, whose actions keep their result in the address, answering HTMX with the card and a toast and
/// redirecting without it.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/bulk-bar";

    // An element that still carries the bulk-bar attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+bulk-bar[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A task's row: its title, the label of its box, and its status.
    private static readonly Regex Row = new Regex(
        "<label for=\"task-(?<id>[0-9]+)\">[^<]+</label></td>\\s*<td>[^<]+</td>\\s*"
        + "<td><span[^>]*>(?:<span[^>]*></span>)?(?<status>Open|Done)</span></td>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The bar: a region named by what it acts on, marked for the script that counts and the one that places toasts.
    private static readonly Regex Bar = new Regex(
        "<div role=\"region\" aria-label=\"Actions on the checked tasks\" class=\"[^\"]*\\bhidden\\b[^\"]*\" "
        + "data-bulk-bar data-bottom-bar>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // Clear, the form's reset button.
    private static readonly Regex ClearButton = new Regex(
        "<button type=\"reset\"[^>]*>Clear</button>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An action's button, by the handler its formaction names.
    private static readonly Regex Action = new Regex(
        "<button[^>]*type=\"submit\"\\s+formaction=\"/components/bulk-bar\\?handler=(?<handler>[A-Za-z]+)[^\"]*\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every part drawn, six open tasks in a form that
    /// posts, and the bar after them, hidden until a box is checked, with Clear and an action for each handler.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheTasksAndTheBar()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        bool clear = ClearButton.IsMatch(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("Open Open Open Open Open Open", true, true, "Done Reopen Archive"),
            (Statuses(page.Body), Bar.IsMatch(page.Body), clear, Handlers(page.Body)),
            "Six open tasks should show, then the bar, hidden, with Clear and its three actions.");
    }

    /// <summary>
    /// Integration test to verify that an action HTMX sends is answered with the sample's card alone, in the new state,
    /// the new address pushed, and a toast for the layout's region.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_DoneByHtmx_AnswersTheCardAndAToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, "10002", "10004")
            .ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests
            .PostAsync(browser, $"{Address}?handler=Done", HtmxRequest.Partial, form)
            .ConfigureAwait(false);
        bool alone = answer.Body.StartsWith("<section id=\"sample-tasks\"", StringComparison.Ordinal);
        bool toast = answer.Body.Contains("<hx-partial hx-target=\"#toasts\"", StringComparison.Ordinal)
            && answer.Body.Contains("Marked 2 tasks done.", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, "Open Done Open Done Open Open", $"{Address}?done=10002&done=10004", true),
            (answer.Status, alone, Statuses(answer.Body), answer.Headers["HX-Push-Url"], toast),
            "HTMX should get the card alone with two tasks done, the address pushed, and a toast.");
    }

    /// <summary>
    /// Integration test to verify that an action sent without HTMX redirects to the new address, which shows the grid
    /// without the tasks archived, and the toast.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_ArchiveWithoutHtmx_RedirectsToTheNewAddress()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, "10001").ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests
            .PostAsync(browser, $"{Address}?handler=Archive", HtmxRequest.None, form)
            .ConfigureAwait(false);
        string location = answer.Headers["Location"];
        Answer page = await Requests.GetAsync(browser, location, HtmxRequest.None).ConfigureAwait(false);
        bool toast = page.Body.Contains("Archived 1 task.", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, $"{Address}?archived=10001", 5, true),
            (answer.Status, location, Row.Count(page.Body), toast),
            "The post should redirect to the new address, which shows five tasks and the toast.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that checking two tasks shows the bar, and that Mark done marks them done, with
    /// a toast, at an address that names them: with HTMX, the bar counting them and the keyboard going to the sample's
    /// heading after, and with script off, the bar saying what it acts on, and the form loading the page.
    /// The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task MarkDone_TwoTasksChecked_MarksThemDone(string scripting)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.CheckAsync("#task-10002").ConfigureAwait(false);
            await page.CheckAsync("#task-10004").ConfigureAwait(false);
            ILocator bar = page.Locator("[data-bulk-bar]");
            string said = (await bar.Locator("span").First.InnerTextAsync().ConfigureAwait(false)).Trim();

            // Act (When)
            await bar.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Mark done" })
                .ClickAsync()
                .ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, $"{Address}?done=10002&done=10004").ConfigureAwait(false);
            IReadOnlyList<string> statuses = await page.Locator("#sample-tasks tbody td:nth-child(4)")
                .AllInnerTextsAsync()
                .ConfigureAwait(false);
            string toast = await page.Locator("[data-toast]").First.InnerTextAsync().ConfigureAwait(false);
            string focused = mode == Scripting.On
                ? await PageWaits.ForFocusAsync(page, "sample-tasks-heading").ConfigureAwait(false)
                : "a new page";

            // Assert (Then)
            Assert.AreEqual(
                (mode == Scripting.On ? "2 selected" : "Checked tasks", "Open Done Open Done Open Open", true),
                (said, string.Join(" ", statuses), toast.Contains("Marked 2 tasks done.", StringComparison.Ordinal)),
                "The bar should show, and Mark done mark both tasks done, with a toast.");
            Assert.AreEqual(
                mode == Scripting.On ? "sample-tasks-heading" : "a new page",
                focused,
                "With HTMX the keyboard should go to the sample's heading.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Clear unchecks every box and hides the bar, with no script, and that with
    /// script the keyboard goes to the first row's box, since the bar it was in is hidden. The console reports no
    /// error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With script")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Clear_TwoTasksChecked_UnchecksThemAndHidesTheBar(string scripting)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.CheckAsync("#task-10003").ConfigureAwait(false);
            await page.CheckAsync("#task-10005").ConfigureAwait(false);
            ILocator bar = page.Locator("[data-bulk-bar]");
            await bar.WaitForAsync().ConfigureAwait(false);

            // Act (When)
            await bar.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Clear" })
                .ClickAsync()
                .ConfigureAwait(false);
            await bar.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Hidden })
                .ConfigureAwait(false);
            int checkedBoxes = await page.Locator("#sample-tasks tbody input:checked").CountAsync()
                .ConfigureAwait(false);
            string focused = mode == Scripting.On
                ? await PageWaits.ForFocusAsync(page, "task-10001").ConfigureAwait(false)
                : "no script";

            // Assert (Then)
            Assert.AreEqual(
                (0, mode == Scripting.On ? "task-10001" : "no script"),
                (checkedBoxes, focused),
                "Clear should uncheck every box and hide the bar, the keyboard on the first box with script.");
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
    /// Builds the form an action posts: the antiforgery token, read from the page, and a box's value for each task.
    /// </summary>
    /// <param name="browser">The client, which keeps cookies as a browser does.</param>
    /// <param name="tasks">The ids of the tasks checked.</param>
    /// <returns>The form's fields.</returns>
    private static async Task<IEnumerable<KeyValuePair<string, string>>> FormAsync(
        HttpClient browser,
        params string[] tasks)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        return Html.Form(token, tasks.Select(static task => new KeyValuePair<string, string>("task", task)));
    }

    /// <summary>
    /// Reads each task's status, in order.
    /// </summary>
    /// <param name="body">The page or the answer.</param>
    /// <returns>The statuses, such as "Open Done".</returns>
    private static string Statuses(string body)
    {
        return string.Join(" ", Row.Matches(body).Select(static match => match.Groups["status"].Value));
    }

    /// <summary>
    /// Reads the handler each of the bar's actions names, in order.
    /// </summary>
    /// <param name="body">The page.</param>
    /// <returns>The handlers, such as "Done Reopen".</returns>
    private static string Handlers(string body)
    {
        return string.Join(" ", Action.Matches(body).Select(static match => match.Groups["handler"].Value));
    }

    #endregion Private Methods
}
