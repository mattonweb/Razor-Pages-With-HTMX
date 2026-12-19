namespace HTMX.Test.Integration.Application.Web.Pages.Components.Switch;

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
/// Contains integration tests for the Switch page, at /components/switch, run through the whole application: three
/// invented notification settings, each a switch drawn by the switch's tag helper, which sits in the page's own folder,
/// saved as a switch changes, the form drawn again for HTMX and a redirect without it.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address, which its form also posts to.
    private const string Address = "/components/switch";

    // An element that still carries the switch attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+switch[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A switch, drawn inside its label: a checkbox with the switch role and no validation, on or off, by its name.
    private static readonly Regex DrawnSwitch = new Regex(
        "<label class=\"[^\"]*\\bmin-h-control\\b[^\"]*\">\\s*<input role=\"switch\" type=\"checkbox\""
        + "(?<on> checked=\"checked\")? id=\"Input_(?<name>[A-Za-z]+)\" name=\"Input\\.\\k<name>\" value=\"true\" "
        + "class=\"[^\"]*\\bappearance-none\\b[^\"]*\" />",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The form, which HTMX sends as a switch changes.
    private static readonly Regex Form = new Regex(
        "<form id=\"settings-form\" method=\"post\" action=\"/components/switch\" novalidate "
        + "hx-post=\"/components/switch\" hx-trigger=\"change, submit\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every part drawn and three switches, as the sample
    /// starts them, none marked required, in a form HTMX sends as one changes.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheSwitches()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string switches = Switches(page.Body);
        bool required = page.Body.Contains(" data-val-required=", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("Email on, Weekly off, Mentions on", false, true),
            (switches, required, Form.IsMatch(page.Body)),
            "The switches should start as the sample has them, none required, in a form HTMX sends.");
    }

    /// <summary>
    /// Integration test to verify that settings HTMX sends are answered with the form alone, the switches as sent, and
    /// a toast for the layout's region that says how many are on.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_SettingsByHtmx_AnswersTheFormAndAToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser).ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        bool alone = answer.Body.StartsWith("<form id=\"settings-form\"", StringComparison.Ordinal);
        bool toast = answer.Body.Contains("<hx-partial hx-target=\"#toasts\"", StringComparison.Ordinal)
            && answer.Body.Contains("Saved: 1 of 3 notifications on.", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, "Email off, Weekly on, Mentions off", true),
            (answer.Status, alone, Switches(answer.Body), toast),
            "HTMX should get the form alone, the switches as sent, and a toast that says one is on.");
    }

    /// <summary>
    /// Integration test to verify that settings sent without HTMX are redirected back to the page, which shows them as
    /// sent, with the toast, so that refreshing the page does not post again.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_SettingsWithoutHtmx_RedirectsToThePageWithThemAndTheToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser).ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.None, form).ConfigureAwait(false);
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        bool toast = page.Body.Contains("Saved: 1 of 3 notifications on.", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, Address, "Email off, Weekly on, Mentions off", true),
            (answer.Status, answer.Headers["Location"], Switches(page.Body), toast),
            "The post should redirect back to the page, which shows the switches as sent and the toast.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Space turns a switch, and that the setting is saved and said in a toast:
    /// as it turns with HTMX, the keyboard left on the switch, and by Apply with script off, which loads the page
    /// again. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Space_OnASwitch_SavesItWithAToast(string scripting)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.FocusAsync("#Input_Weekly").ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("Space").ConfigureAwait(false);
            if (mode == Scripting.Off)
            {
                await page.ClickAsync("#settings-form button[type=submit]").ConfigureAwait(false);
            }

            await edge.Toast.Filter(new LocatorFilterOptions { HasText = "Saved: 3 of 3 notifications on." })
                .WaitForAsync()
                .ConfigureAwait(false);
            bool on = await page.IsCheckedAsync("#Input_Weekly").ConfigureAwait(false);
            string focused = mode == Scripting.On
                ? await PageWaits.ForFocusAsync(page, "Input_Weekly").ConfigureAwait(false)
                : "a new page";

            // Assert (Then)
            Assert.AreEqual(
                (true, mode == Scripting.On ? "Input_Weekly" : "a new page"),
                (on, focused),
                "The switch should be on and saved, with the keyboard still on it when HTMX sent it.");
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
    /// Reads each switch drawn, in order, with whether it is on.
    /// </summary>
    /// <param name="body">The page or the answer.</param>
    /// <returns>The switches, such as "Email on, Weekly off, Mentions on".</returns>
    private static string Switches(string body)
    {
        return string.Join(
            ", ",
            DrawnSwitch.Matches(body).Select(static match =>
                match.Groups["name"].Value + (match.Groups["on"].Success ? " on" : " off")));
    }

    /// <summary>
    /// Builds the form as a browser posts it with only Weekly on: the antiforgery token, read from the page, Weekly's
    /// checkbox, and the hidden false the form adds for each.
    /// </summary>
    /// <param name="browser">The client, which keeps cookies as a browser does.</param>
    /// <returns>The form's fields.</returns>
    private static async Task<IEnumerable<KeyValuePair<string, string>>> FormAsync(HttpClient browser)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        KeyValuePair<string, string>[] fields =
        [
            new KeyValuePair<string, string>("Input.Weekly", "true"),
            new KeyValuePair<string, string>("Input.Email", "false"),
            new KeyValuePair<string, string>("Input.Weekly", "false"),
            new KeyValuePair<string, string>("Input.Mentions", "false"),
        ];
        return Html.Form(token, fields);
    }

    #endregion Private Methods
}
