namespace HTMX.Test.Integration.Application.Web.Pages.Components.FormActions;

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
/// Contains integration tests for the Form action bar page, at /components/form-actions, run through the whole
/// application: a long form that edits an invented project and ends with the bar, drawn by the bar's tag helper in
/// the page's own folder, whose Save changes, Duplicate and Archive each keep nothing and say so in a toast, with HTMX
/// and without it, and, in Edge, where the keyboard and the window are left, where the toast sits against the bar,
/// what Enter in a field presses, and the bar in a narrow window.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address, and its record actions' handlers.
    private const string Address = "/components/form-actions";
    private const string DuplicateAddress = "/components/form-actions?handler=Duplicate";
    private const string ArchiveAddress = "/components/form-actions?handler=Archive";

    // What each button's toast says.
    private const string SavedMessage = "Save changes would save Atlas. Nothing was saved.";
    private const string DuplicatedMessage = "Duplicate would copy Atlas into a new project. Nothing was copied.";
    private const string ArchivedMessage = "Archive would archive Atlas. Nothing was archived.";

    // How far the bar's right edge is from Save's, and how far below Duplicate's top Save's is, rounded.
    private const string BarEdges =
        "() => { const save = document.getElementById('sample-save').getBoundingClientRect();"
        + " const duplicate = document.getElementById('sample-duplicate').getBoundingClientRect();"
        + " const bar = document.getElementById('sample-duplicate').parentElement.getBoundingClientRect();"
        + " return [Math.round(bar.right - save.right), Math.round(save.top - duplicate.top)]; }";

    // How far the toast region's bottom is above the bar's top while the bar sticks, and above the window's bottom
    // once the page has scrolled to its end, the bar far above; each read two frames on, by when the region is placed.
    private const string ToastClearance =
        "async () => { const frames = () => new Promise(r => requestAnimationFrame(() => requestAnimationFrame(r)));"
        + " const bar = document.getElementById('sample-duplicate').parentElement;"
        + " const toasts = document.getElementById('toasts'); await frames();"
        + " const aboveBar = bar.getBoundingClientRect().top - toasts.getBoundingClientRect().bottom;"
        + " window.scrollTo(0, document.documentElement.scrollHeight); await frames();"
        + " const aboveBottom = document.documentElement.clientHeight - toasts.getBoundingClientRect().bottom;"
        + " return [Math.round(aboveBar), Math.round(aboveBottom)]; }";

    // How the bar is placed: sticky, or static where it stays after the fields.
    private const string BarPosition =
        "() => getComputedStyle(document.getElementById('sample-duplicate').parentElement).position";

    // How much wider than the window the page is: more than nothing, and the window scrolls sideways.
    private const string WiderThanTheWindow =
        "() => document.documentElement.scrollWidth - document.documentElement.clientWidth";

    // An element that still carries the form-actions attribute, which the tag helper takes away when it draws the bar
    // or its end group. Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnBar = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+form-actions[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A bar the tag helper drew, by the utilities it starts with.
    private static readonly Regex DrawnBar = new Regex(
        "\\sclass=\"sticky bottom-4 ",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A bar the tag helper marked as a bar at the bottom of the window, which the toasts rise above.
    private static readonly Regex MarkedBar = new Regex(
        "<div(?=[^>]*\\sclass=\"sticky bottom-4 )(?=[^>]*\\sdata-bottom-bar[\\s>])[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An end group the tag helper drew, by its utilities.
    private static readonly Regex DrawnEnd = new Regex(
        "\\sclass=\"ml-auto flex flex-wrap gap-2\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A button that belongs to the record actions' form, and its id.
    private static readonly Regex RecordAction = new Regex(
        "<button(?=[^>]*\\sform=\"sample-record-actions\")(?=[^>]*\\sid=\"(?<id>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The record actions' form, which holds the antiforgery token and nothing else.
    private static readonly Regex RecordActionsForm = new Regex(
        "<form id=\"sample-record-actions\"[^>]*><input name=\"__RequestVerificationToken\" type=\"hidden\" "
        + "value=\"[^\"]+\" /></form>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the bar's tag helper, found by the application in its new folder, draws the bar, marked
    /// as a bar at the bottom of the window, and its end group, leaving no element with the attribute; and that
    /// Duplicate and Archive belong to a form of their own, which holds the antiforgery token and nothing else.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheBarWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string recordActions = string.Join(
            " ",
            RecordAction.Matches(page.Body).Select(static match => match.Groups["id"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnBar.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (1, 1, 1),
            (DrawnBar.Count(page.Body), MarkedBar.Count(page.Body), DrawnEnd.Count(page.Body)),
            "The bar, marked as a bar at the bottom of the window, and its end group should be drawn once each.");
        Assert.AreEqual(
            ("sample-duplicate sample-archive", true),
            (recordActions, RecordActionsForm.IsMatch(page.Body)),
            "Duplicate and Archive should belong to a form of their own.");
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
    /// Integration test to verify that each button HTMX sends is answered with the sample form alone and, for the
    /// toast region, the toast that says what the button would have done.
    /// </summary>
    /// <param name="address">Where the button posts.</param>
    /// <param name="message">What its toast should say.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(Address, SavedMessage, DisplayName = "Save changes")]
    [DataRow(DuplicateAddress, DuplicatedMessage, DisplayName = "Duplicate")]
    [DataRow(ArchiveAddress, ArchivedMessage, DisplayName = "Archive")]
    public async Task Post_AButtonByHtmx_AnswersTheFormAndItsToast(string address, string message)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser).ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, address, HtmxRequest.Partial, form).ConfigureAwait(false);
        bool sampleForm = answer.Body.Contains("id=\"sample-form\"", StringComparison.Ordinal);
        bool toast = answer.Body.Contains("<hx-partial hx-target=\"#toasts\"", StringComparison.Ordinal)
            && answer.Body.Contains(message, StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, true, true),
            (answer.Status, Html.IsWholePage(answer.Body), sampleForm, toast),
            "HTMX should get the form alone and the button's toast.");
    }

    /// <summary>
    /// Integration test to verify that each button sent without HTMX is redirected back to the page, which then shows
    /// the toast it left, so that refreshing the page does not post again.
    /// </summary>
    /// <param name="address">Where the button posts.</param>
    /// <param name="message">What its toast should say.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(Address, SavedMessage, DisplayName = "Save changes")]
    [DataRow(DuplicateAddress, DuplicatedMessage, DisplayName = "Duplicate")]
    [DataRow(ArchiveAddress, ArchivedMessage, DisplayName = "Archive")]
    public async Task Post_AButtonWithoutHtmx_RedirectsToThePageWithItsToast(string address, string message)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser).ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, address, HtmxRequest.None, form).ConfigureAwait(false);
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        bool toast = page.Body.Contains(message, StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, Address, true),
            (answer.Status, answer.Headers["Location"], toast),
            "The button should redirect back to the page, which shows its toast.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a button of the bar says in a toast what it would have done. With HTMX,
    /// which draws the form again, the keyboard is back on the button and the window has not moved, though the button
    /// is in the bar, stuck above the window's bottom. Without HTMX the browser posts the button's form and loads the
    /// page the redirect leads to, with the keyboard at its start. The console reports no error.
    /// </summary>
    /// <param name="button">The button's words.</param>
    /// <param name="message">What its toast should say.</param>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <param name="focused">The id of the element the keyboard should be on, or empty for the page itself.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow("Save changes", SavedMessage, nameof(Scripting.On), "sample-save", DisplayName = "Save, with HTMX")]
    [DataRow("Duplicate", DuplicatedMessage, nameof(Scripting.On), "sample-duplicate", DisplayName = "Duplicate")]
    [DataRow("Archive", ArchivedMessage, nameof(Scripting.On), "sample-archive", DisplayName = "Archive, with HTMX")]
    [DataRow("Archive", ArchivedMessage, nameof(Scripting.WithoutHtmx), "", DisplayName = "Archive, without HTMX")]
    [DataRow("Archive", ArchivedMessage, nameof(Scripting.Off), "", DisplayName = "Archive, with script off")]
    public async Task Press_AButton_SaysWhatItWouldHaveDone(
        string button,
        string message,
        string scripting,
        string focused)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator pressed = page.GetByRole(
                AriaRole.Button,
                new PageGetByRoleOptions { Name = button, Exact = true });

            // Act (When)
            await pressed.ClickAsync().ConfigureAwait(false);
            await edge.Toast.WaitForAsync().ConfigureAwait(false);
            string said = await edge.Toast.InnerTextAsync().ConfigureAwait(false);
            string[] left = await page.EvaluateAsync<string[]>(
                    "() => [document.activeElement.id, String(window.scrollY)]")
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (true, focused, "0"),
                (said.Contains(message, StringComparison.Ordinal), left[0], left[1]),
                $"The toast should say what {button} would have done, the keyboard and the window where expected.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a toast never covers the bar: Duplicate, pressed while the bar sticks
    /// above the window's bottom, has its toast rise to sit 8px above the bar, and once the page has scrolled to its
    /// end, the bar far above, the toast is back 24px above the window's bottom. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Press_AButtonWhileTheBarSticks_RaisesTheToastAboveTheBar()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator duplicate = page.GetByRole(
                AriaRole.Button,
                new PageGetByRoleOptions { Name = "Duplicate", Exact = true });

            // Act (When)
            await duplicate.ClickAsync().ConfigureAwait(false);
            await edge.Toast.WaitForAsync().ConfigureAwait(false);
            int[] clearance = await page.EvaluateAsync<int[]>(ToastClearance).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (8, 24),
                (clearance[0], clearance[1]),
                "The toast should sit 8px above the stuck bar, then 24px above the window's bottom once clear of it.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Enter in a field presses Save changes, the form's default button, and not
    /// Duplicate, which comes first in the bar but belongs to the record actions' form: with HTMX and without it. The
    /// console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.WithoutHtmx), DisplayName = "Without HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Enter_InAField_PressesSaveChanges(string scripting)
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
            await page.Locator("#Project_Name").PressAsync("Enter").ConfigureAwait(false);
            await edge.Toast.WaitForAsync().ConfigureAwait(false);
            string said = await edge.Toast.InnerTextAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.IsTrue(
                said.Contains(SavedMessage, StringComparison.Ordinal),
                "Enter in a field should press Save changes: " + said);
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that in a window 320px wide the bar's buttons wrap inside the window, which
    /// does not scroll sideways, with the end group on a row below the record actions and still at the bar's right
    /// end, 16px of padding and the 1px border from its edge, and that the bar, narrower than md, does not stick but
    /// stays after the fields. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Load_InAWindow320PixelsWide_WrapsTheBarAfterTheFields()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.SetViewportSizeAsync(320, 600).ConfigureAwait(false);

            // Act (When)
            await page.GotoAsync(Address).ConfigureAwait(false);
            int wider = await page.EvaluateAsync<int>(WiderThanTheWindow).ConfigureAwait(false);
            int[] edges = await page.EvaluateAsync<int[]>(BarEdges).ConfigureAwait(false);
            string position = await page.EvaluateAsync<string>(BarPosition).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (0, 17, true, "static"),
                (wider, edges[0], edges[1] > 0, position),
                "The bar should wrap inside the window, its end group lower at the right end, and stay after the fields.");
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
    /// Builds a form as the browser would post it: the antiforgery token from the page, which is all the record
    /// actions' form holds, and all a button needs, since none of them keeps what was typed.
    /// </summary>
    /// <param name="browser">The browser, which keeps the token's cookie.</param>
    /// <returns>The form's fields, by name.</returns>
    private static async Task<IEnumerable<KeyValuePair<string, string>>> FormAsync(HttpClient browser)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        return Html.Form(token, []);
    }

    #endregion Private Methods
}
