namespace HTMX.Test.Integration.Application.Web.Pages.Components.Toasts;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Toast page, at /components/toast, run through the whole application: an
/// invented reminder, sent and withdrawn, each answered with a toast drawn by the toast's tag helper, which sits in the
/// page's own folder, the card drawn again for HTMX and a redirect without it.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/toast";

    // Where Send posts.
    private const string SendAddress = "/components/toast?handler=Send";

    // Where the toast's Undo posts.
    private const string WithdrawAddress = "/components/toast?handler=Withdraw";

    // Where an example's button for a toast in a tone posts.
    private const string ShowAddress = "/components/toast?handler=Show";

    // What a sent reminder's toast says.
    private const string SentMessage = "Reminder sent to the workshop's 12 guests.";

    // What a withdrawn reminder's toast says.
    private const string WithdrawnMessage = "Reminder withdrawn.";

    // An element that still carries the toast attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+toast[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The layout's toast region, drawn and empty: a polite status region fixed above the bottom of the window. The
    // layout's templates for a failed request hold toasts too, but outside it.
    private static readonly Regex EmptyRegion = new Regex(
        "<div id=\"toasts\" role=\"status\" aria-live=\"polite\" class=\"pointer-events-none fixed bottom-6 [^\"]*\">"
        + "\\s*</div>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A toast, drawn, its message first.
    private static readonly Regex DrawnToast = new Regex(
        "<div data-toast class=\"[^\"]*\\banimate-toast\\b[^\"]*\">\\s*<span class=\"flex-1\">(?<message>[^<]+)</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A toast's Undo, which withdraws the reminder and replaces its card.
    private static readonly Regex Undo = new Regex(
        "<form method=\"post\" action=\"/components/toast\\?handler=Withdraw\" "
        + "hx-post=\"/components/toast\\?handler=Withdraw\" hx-target=\"#reminder\" hx-swap=\"outerHTML\">",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A warning toast's icon, drawn before its message and skipped by a screen reader.
    private static readonly Regex WarningIcon = new Regex(
        "<div data-toast class=\"[^\"]*text-warning-on-inverse[^\"]*\">\\s*<svg[^>]*aria-hidden=\"true\"[^>]*>"
        + "<use href=\"/icons\\.svg(?:\\?[^#\"]*)?#alert\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The card's button marked autofocus.
    private static readonly Regex FocusedSend = new Regex(
        "<button[^>]*\\sid=\"reminder-send\"[^>]*\\sautofocus",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every part drawn, the region empty, and the
    /// reminder not sent, with nothing focused.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheRegionAndTheReminder()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        bool unsent = page.Body.Contains("Send the reminder", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (true, true, false),
            (EmptyRegion.IsMatch(page.Body), unsent, FocusedSend.IsMatch(page.Body)),
            "The region should be drawn and empty, and the reminder not sent, with nothing focused.");
    }

    /// <summary>
    /// Integration test to verify that a send HTMX posts is answered with the card, sent, and a toast for the region
    /// whose Undo withdraws the reminder.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_SendByHtmx_AnswersTheCardAndAToastWithUndo()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser).ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, SendAddress, HtmxRequest.Partial, form).ConfigureAwait(false);
        bool card = answer.Body.StartsWith("<section id=\"reminder\"", StringComparison.Ordinal);
        bool sent = answer.Body.Contains("Send it again", StringComparison.Ordinal);
        bool region = answer.Body.Contains("<hx-partial hx-target=\"#toasts\"", StringComparison.Ordinal);
        string message = WebUtility.HtmlDecode(DrawnToast.Match(answer.Body).Groups["message"].Value);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, true, true),
            (answer.Status, Html.IsWholePage(answer.Body), card, sent),
            "HTMX should get the card alone, sent.");
        Assert.AreEqual(
            (true, SentMessage, true),
            (region, message, Undo.IsMatch(answer.Body)),
            "The answer should bring a toast for the region whose Undo withdraws the reminder.");
    }

    /// <summary>
    /// Integration test to verify that a withdrawal HTMX posts is answered with the card, not sent and holding the
    /// keyboard, and a toast with nothing to undo.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_WithdrawByHtmx_AnswersTheCardHoldingTheKeyboard()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser).ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, WithdrawAddress, HtmxRequest.Partial, form)
            .ConfigureAwait(false);
        bool unsent = answer.Body.Contains("Send the reminder", StringComparison.Ordinal);
        string message = WebUtility.HtmlDecode(DrawnToast.Match(answer.Body).Groups["message"].Value);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, true, WithdrawnMessage, false),
            (answer.Status, unsent, FocusedSend.IsMatch(answer.Body), message, Undo.IsMatch(answer.Body)),
            "HTMX should get the card, not sent and focused, and a toast with nothing to undo.");
    }

    /// <summary>
    /// Integration test to verify that an example's button HTMX posts is answered with a toast for the region alone,
    /// with its tone's icon.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_ShowByHtmx_AnswersTheToastWithItsIcon()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser).ConfigureAwait(false);
        KeyValuePair<string, string>[] warning = [.. form, new KeyValuePair<string, string>("tone", "Warning")];

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, ShowAddress, HtmxRequest.Partial, warning)
            .ConfigureAwait(false);
        bool region = answer.Body.Contains("<hx-partial hx-target=\"#toasts\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, true, true),
            (answer.Status, Html.IsWholePage(answer.Body), region, WarningIcon.IsMatch(answer.Body)),
            "HTMX should get the toast alone, for the region, with the warning's icon.");
    }

    /// <summary>
    /// Integration test to verify that a send posted without HTMX is redirected to the page, sent, which shows the
    /// toast it left with its Undo, the keyboard on the card's button.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_SendWithoutHtmx_RedirectsToThePageWithItsToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser).ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, SendAddress, HtmxRequest.None, form).ConfigureAwait(false);
        string location = answer.Headers["Location"];
        Answer page = await Requests.GetAsync(browser, location, HtmxRequest.None).ConfigureAwait(false);
        bool sent = page.Body.Contains("Send it again", StringComparison.Ordinal);
        string message = WebUtility.HtmlDecode(DrawnToast.Match(page.Body).Groups["message"].Value);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, "/components/toast?sent=true", true),
            (answer.Status, location, sent),
            "The send should redirect to the page, sent.");
        Assert.AreEqual(
            (SentMessage, true, true),
            (message, Undo.IsMatch(page.Body), FocusedSend.IsMatch(page.Body)),
            "The page should show the send's toast and its Undo, with the button focused.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Send says so in a toast with the keyboard left on the card's button, and
    /// that the toast's Undo withdraws the reminder and says so in a toast with the keyboard back on that button, with
    /// HTMX and without it. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task SendThenUndo_FromTheKeyboard_SayEachInAToast(string scripting)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.FocusAsync("#reminder-send").ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await edge.Toast.Filter(new LocatorFilterOptions { HasText = SentMessage }).WaitForAsync()
                .ConfigureAwait(false);
            string afterSend = await PageWaits.ForFocusAsync(page, "reminder-send").ConfigureAwait(false);
            await page.FocusAsync("#toast-undo").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await edge.Toast.Filter(new LocatorFilterOptions { HasText = WithdrawnMessage }).WaitForAsync()
                .ConfigureAwait(false);
            string afterUndo = await PageWaits.ForFocusAsync(page, "reminder-send").ConfigureAwait(false);
            string button = await page.InnerTextAsync("#reminder-send").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("reminder-send", "reminder-send", "Send the reminder"),
                (afterSend, afterUndo, button.Trim()),
                "Send and Undo should each say so in a toast and leave the keyboard on the card's button.");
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
    /// Builds the form Send and Undo post: the antiforgery token, read from the page, and nothing else.
    /// </summary>
    /// <param name="browser">The client, which keeps cookies as a browser does.</param>
    /// <returns>The form's fields.</returns>
    private static async Task<IEnumerable<KeyValuePair<string, string>>> FormAsync(HttpClient browser)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        return Html.Form(token, []);
    }

    #endregion Private Methods
}
