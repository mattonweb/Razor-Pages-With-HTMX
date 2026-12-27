namespace HTMX.Test.Integration.Application.Web.Pages.Components.ThemeController;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the theme controller, run through the whole application: the control in every
/// page's header, drawn by the tag helper that sits in its page's own folder, the root element each page is drawn with
/// from the cookie, and the handler at /components/theme-controller that every control posts to.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address, which is also the handler's.
    private const string Address = "/components/theme-controller";

    // An element that still carries the theme-controller attribute, which the tag helper takes away when it draws a
    // part. Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+theme-controller[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The root element's mode.
    private static readonly Regex RootTheme = new Regex(
        "<html[^>]*\\sdata-theme=\"(?<theme>[a-z]*)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The control's pressed button.
    private static readonly Regex Pressed = new Regex(
        "<button(?=[^>]*\\sid=\"theme-(?<theme>[a-z]+)\")(?=[^>]*\\saria-pressed=\"true\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The address a press without HTMX goes back to.
    private static readonly Regex ReturnUrl = new Regex(
        "<input type=\"hidden\" name=\"returnUrl\" value=\"(?<url>[^\"]*)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded with no choice made arrives whole, every part drawn, its root
    /// saying system and System pressed, and the control going back to the page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_NoChoiceMade_DrawsTheSystemsMode()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, 0, "system", "system", Address),
            (page.Status, Html.IsWholePage(page.Body), undrawn, Theme(page), PressedOf(page), ReturnUrlOf(page)),
            "The page should arrive whole, nothing undrawn, in the system's mode, going back to itself.");
    }

    /// <summary>
    /// Integration test to verify that any page asked for with the cookie is drawn in the mode it keeps from the start,
    /// with that mode pressed in the header and the page's own address to go back to.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_DarkKept_DrawsEveryPageDark()
    {
        // Arrange (Given)
        WebApplicationFactoryClientOptions options = new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = false,
        };
        HttpClient browser = this._application.CreateClient(options);
        Dictionary<string, string> cookie = new Dictionary<string, string> { ["Cookie"] = "theme=dark" };

        // Act (When)
        Answer page = await Requests.GetAsync(browser, "/organizations?sort=name", HtmxRequest.None, cookie)
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "dark", "dark", "/organizations?sort=name"),
            (page.Status, Theme(page), PressedOf(page), ReturnUrlOf(page)),
            "The page should be drawn dark, Dark pressed, going back to its own address.");
    }

    /// <summary>
    /// Integration test to verify that a choice posted by HTMX is kept in a secure cookie and answered with the control
    /// alone, the choice pressed and said for the script.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_LightByHtmx_AnswersTheControlAndKeepsIt()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await ChoiceFormAsync(browser, "light").ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        string cookies = answer.Headers["Set-Cookie"];
        bool kept = cookies.Contains("theme=light;", StringComparison.Ordinal)
            && cookies.Contains("secure", StringComparison.Ordinal);
        bool said = answer.Body.Contains("data-theme-choice=\"light\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, "light", true, true, "/users"),
            (answer.Status, Html.IsWholePage(answer.Body), PressedOf(answer), said, kept, ReturnUrlOf(answer)),
            "HTMX should get the control alone, Light pressed and said, and the cookie keep it.");
    }

    /// <summary>
    /// Integration test to verify that a choice posted without HTMX is redirected back to the page it was pressed on.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_WithoutHtmx_RedirectsBack()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await ChoiceFormAsync(browser, "dark").ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.None, form).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, "/users"),
            (answer.Status, answer.Headers["Location"]),
            "The post should redirect to the page the control was pressed on.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that the menu and the control in the header agree whichever is used, the menu
    /// left open and the keyboard on the choice. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Choose_InTheMenuThenTheHeader_KeepsTheTwoInStep()
    {
        // Arrange (Given)
        Scripting mode = Scripting.On;
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.ClickAsync("#theme-menu-open").ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("label:has(#theme-menu-dark)").ConfigureAwait(false);
            await page.Locator("#theme-menu-open[aria-label='Theme: Dark']").WaitForAsync().ConfigureAwait(false);
            string? root = await page.GetAttributeAsync("html", "data-theme").ConfigureAwait(false);
            string? pressed = await page.GetAttributeAsync("#theme-dark", "aria-pressed").ConfigureAwait(false);
            bool open = await page.IsVisibleAsync("#theme-menu").ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "theme-menu-dark").ConfigureAwait(false);
            await page.ClickAsync("#theme-light").ConfigureAwait(false);
            await page.Locator("#theme-menu-open[aria-label='Theme: Light']").WaitForAsync().ConfigureAwait(false);
            bool light = await page.IsCheckedAsync("#theme-menu-light").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("dark", "true", true, "theme-menu-dark", true),
                (root, pressed, open, focused, light),
                "The menu should turn the page and the header dark and stay open, and follow the header to light.");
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
    /// Builds the form a button of the control sends from the Users page, with the page's antiforgery token.
    /// </summary>
    /// <param name="browser">The browser, which keeps the antiforgery cookie.</param>
    /// <param name="theme">The mode the button names.</param>
    /// <returns>The form's fields.</returns>
    private static async Task<IEnumerable<KeyValuePair<string, string>>> ChoiceFormAsync(
        HttpClient browser,
        string theme)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, "/users").ConfigureAwait(false);
        return Html.Form(token, new Dictionary<string, string> { ["returnUrl"] = "/users", ["theme"] = theme });
    }

    /// <summary>
    /// Reads the mode the page's root element says.
    /// </summary>
    /// <param name="answer">The page.</param>
    /// <returns>The mode, or an empty string when the root says none.</returns>
    private static string Theme(Answer answer)
    {
        return RootTheme.Match(answer.Body).Groups["theme"].Value;
    }

    /// <summary>
    /// Reads which of the control's buttons is pressed.
    /// </summary>
    /// <param name="answer">The page or the answer.</param>
    /// <returns>The mode it names, or an empty string when none is.</returns>
    private static string PressedOf(Answer answer)
    {
        return Pressed.Match(answer.Body).Groups["theme"].Value;
    }

    /// <summary>
    /// Reads the address the control sends a press without HTMX back to.
    /// </summary>
    /// <param name="answer">The page or the answer.</param>
    /// <returns>The address, decoded from the page's HTML.</returns>
    private static string ReturnUrlOf(Answer answer)
    {
        return WebUtility.HtmlDecode(ReturnUrl.Match(answer.Body).Groups["url"].Value);
    }

    #endregion Private Methods
}
