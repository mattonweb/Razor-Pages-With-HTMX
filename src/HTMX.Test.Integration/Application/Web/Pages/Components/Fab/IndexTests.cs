namespace HTMX.Test.Integration.Application.Web.Pages.Components.Fab;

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
/// Contains integration tests for the Floating action button page, at /components/fab, run through the whole
/// application: a round button drawn by the floating action button's tag helper, which sits in the page's own folder,
/// whose dial posts an action that keeps nothing and says so in a toast, the button drawn again for HTMX.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/fab";

    // Where the dial's actions post.
    private const string ActAddress = "/components/fab?handler=Act";

    // What Log time's toast says.
    private const string TimeMessage = "Log time would log time against Atlas. Nothing was logged.";

    // An element that still carries the fab attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+fab[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The button, which opens the dial and raises a toast above it.
    private static readonly Regex Button = new Regex(
        "<button(?=[^>]*\\spopovertarget=\"fab-dial\")(?=[^>]*\\saria-label=\"New\")[^>]*\\sdata-bottom-bar",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The button marked autofocus.
    private static readonly Regex FocusedButton = new Regex(
        "<button(?=[^>]*\\spopovertarget=\"fab-dial\")[^>]*\\sautofocus",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The dial, a popover form that HTMX posts.
    private static readonly Regex Dial = new Regex(
        "<form(?=[^>]*\\sid=\"fab-dial\")(?=[^>]*\\spopover)[^>]*\\shx-post=\"/components/fab\\?handler=Act\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An action, by the value it posts.
    private static readonly Regex Action = new Regex(
        "<button[^>]*\\sname=\"quick\" value=\"(?<value>[A-Za-z]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every part drawn: the button, its dial with three
    /// actions, and the room at the page's end, with nothing focused.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheButtonAndItsDial()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string actions = string.Join(
            ",",
            Action.Matches(page.Body).Select(static match => match.Groups["value"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (true, false, true, "Note,Time,Review"),
            (Button.IsMatch(page.Body), FocusedButton.IsMatch(page.Body), Dial.IsMatch(page.Body), actions),
            "The button should open a dial of three actions, and nothing be focused.");
    }

    /// <summary>
    /// Integration test to verify that an action HTMX sends is answered with the button alone, holding the keyboard,
    /// and the toast for the toast region.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_AnActionByHtmx_AnswersTheButtonAndItsToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, "Time").ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, ActAddress, HtmxRequest.Partial, form).ConfigureAwait(false);
        bool holder = answer.Body.StartsWith("<div id=\"fab\">", StringComparison.Ordinal);
        bool toast = answer.Body.Contains("<hx-partial hx-target=\"#toasts\"", StringComparison.Ordinal)
            && answer.Body.Contains(TimeMessage, StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, true, true, true),
            (answer.Status, Html.IsWholePage(answer.Body), holder, FocusedButton.IsMatch(answer.Body), toast),
            "HTMX should get the button alone, focused, and the action's toast.");
    }

    /// <summary>
    /// Integration test to verify that an action sent without HTMX is redirected back to the page, which then shows
    /// the toast it left with the keyboard on the button, so that refreshing the page does not post again.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_AnActionWithoutHtmx_RedirectsToThePageWithItsToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, "Time").ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, ActAddress, HtmxRequest.None, form).ConfigureAwait(false);
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        bool toast = page.Body.Contains(TimeMessage, StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, Address, true, true),
            (answer.Status, answer.Headers["Location"], toast, FocusedButton.IsMatch(page.Body)),
            "The action should redirect back to the page, which shows its toast with the button focused.");
    }

    /// <summary>
    /// Integration test to verify that a post naming no action the dial has is refused.
    /// </summary>
    /// <param name="value">The value posted for the action.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow("", DisplayName = "No action")]
    [DataRow("Dance", DisplayName = "A name the dial has no action for")]
    [DataRow("7", DisplayName = "A number the dial has no action for")]
    public async Task Post_NoActionTheDialHas_AnswersBadRequest(string value)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, value).ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, ActAddress, HtmxRequest.Partial, form).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            HttpStatusCode.BadRequest,
            answer.Status,
            "A post with no action the dial has should be refused.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that the dial opens from the keyboard and Escape gives the keyboard back to
    /// the button, and that an action pressed with Enter says what it would have done in a toast, with the dial closed
    /// and the keyboard back on the button, with HTMX and without it. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Action_PressedFromTheKeyboard_SaysWhatItWouldHaveDoneWithTheButtonFocused(string scripting)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator button = page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "New", Exact = true });
            await button.FocusAsync().ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Tab").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Escape").ConfigureAwait(false);
            string escaped = await FocusedAsync(page).ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Tab").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Tab").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await edge.Toast.WaitForAsync().ConfigureAwait(false);
            string said = await edge.Toast.InnerTextAsync().ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "fab-button").ConfigureAwait(false);
            bool open = await page.EvaluateAsync<bool>(
                    "() => document.getElementById('fab-dial').matches(':popover-open')")
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("fab-button", true, "fab-button", false),
                (escaped, said.Contains(TimeMessage, StringComparison.Ordinal), focused, open),
                "Escape and Log time should each leave the dial closed and the keyboard on the button.");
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
    /// Builds the dial's form as an action posts it: the antiforgery token, read from the page, and the action.
    /// </summary>
    /// <param name="browser">The client, which keeps cookies as a browser does.</param>
    /// <param name="action">The value the action posts.</param>
    /// <returns>The form's fields.</returns>
    private static async Task<IEnumerable<KeyValuePair<string, string>>> FormAsync(HttpClient browser, string action)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        return Html.Form(token, [new KeyValuePair<string, string>("quick", action)]);
    }

    /// <summary>
    /// Reads the id of the element the keyboard is on.
    /// </summary>
    /// <param name="page">The page in Edge.</param>
    /// <returns>The id, or an empty string.</returns>
    private static Task<string> FocusedAsync(IPage page)
    {
        return page.EvaluateAsync<string>("() => document.activeElement?.id ?? ''");
    }

    #endregion Private Methods
}
