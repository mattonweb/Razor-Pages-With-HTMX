namespace HTMX.Test.Integration.Application.Web.Pages.Components.Swap;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Swap page, at /components/swap, run through the whole application: invented
/// sessions, each with a star button drawn by the swap's tag helper, which sits in the page's own folder, in a form
/// that posts the state it turns the session to and is answered alone to HTMX, for a morph.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/swap";

    // An element that still carries the swap attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+swap[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A star button, by its session's number: the state it turns the session to, and whether it says it is pressed.
    private static readonly Regex StarButton = new Regex(
        "<button(?=[^>]*\\sid=\"star-(?<id>\\d+)\")(?=[^>]*\\svalue=\"(?<next>true|false)\")"
        + "(?=[^>]*\\saria-pressed=\"(?<pressed>true|false)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A star button's form, by its session's number, answered for a morph.
    private static readonly Regex MorphedForm = new Regex(
        "<form(?=[^>]*\\sid=\"star-(?<id>\\d+)-form\")(?=[^>]*\\shx-swap=\"outerMorph\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with every part drawn,
    /// the first session starred and the others not, each button turning its session the other way.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsEachSessionsStar()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        string stars = Stars(page.Body);
        int forms = MorphedForm.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, 4),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, forms),
            "The page should arrive whole, its heading unfocused, nothing undrawn, and four forms for a morph.");
        Assert.AreEqual(
            "10001:true>false,10002:false>true,10003:false>true,10004:false>true",
            stars,
            "The first session should be starred and the others not, each button turning its session over.");
    }

    /// <summary>
    /// Integration test to verify that a star posted by HTMX is answered with the button's form alone, starred, and
    /// kept, so that the page loaded after shows it.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_StarredByHtmx_AnswersTheFormAndKeepsIt()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await StarFormAsync(browser).ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string answered = MorphedForm.Match(answer.Body).Groups["id"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, "10002", "10002:true>false"),
            (answer.Status, Html.IsWholePage(answer.Body), answered, Stars(answer.Body)),
            "HTMX should get the session's form alone, its button pressed.");
        Assert.AreEqual(
            "10001:true>false,10002:true>false,10003:false>true,10004:false>true",
            Stars(page.Body),
            "The page loaded after should show the star kept.");
    }

    /// <summary>
    /// Integration test to verify that a star posted without HTMX is redirected back to the page, at the session.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_WithoutHtmx_RedirectsToTheSession()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await StarFormAsync(browser).ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.None, form).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, "/components/swap#star-10002"),
            (answer.Status, answer.Headers["Location"]),
            "The post should redirect to the page, at the session's button.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that the button of words says what a press does next, at the same width, with
    /// the keyboard still on it when HTMX sent it. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Press_TheWords_ChangesTheButtonsName(string scripting)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator button = page.Locator("#follow-workshop");
            LocatorBoundingBoxResult? before = await button.BoundingBoxAsync().ConfigureAwait(false);
            await button.FocusAsync().ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            PageGetByRoleOptions named = new PageGetByRoleOptions { Name = "Unfollow", Exact = true };
            await page.GetByRole(AriaRole.Button, named).WaitForAsync().ConfigureAwait(false);
            LocatorBoundingBoxResult? after = await button.BoundingBoxAsync().ConfigureAwait(false);
            string focused = mode == Scripting.On
                ? await PageWaits.ForFocusAsync(page, "follow-workshop").ConfigureAwait(false)
                : "a new page";

            // Assert (Then)
            Assert.AreEqual(
                (before?.Width, mode == Scripting.On ? "follow-workshop" : "a new page"),
                (after?.Width, focused),
                "The button should keep its width, and the keyboard when HTMX sent it.");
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
    /// Builds the form the second session's star button sends to star it, with the page's antiforgery token.
    /// </summary>
    /// <param name="browser">The browser, which keeps the antiforgery cookie.</param>
    /// <returns>The form's fields.</returns>
    private static async Task<IEnumerable<KeyValuePair<string, string>>> StarFormAsync(HttpClient browser)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        return Html.Form(token, new Dictionary<string, string> { ["session"] = "10002", ["starred"] = "true" });
    }

    /// <summary>
    /// Reads each star button: its session's number, whether it is pressed and the state it turns the session to.
    /// </summary>
    /// <param name="html">The page or the answer.</param>
    /// <returns>The buttons, such as <c>10001:true&gt;false</c>, separated by commas.</returns>
    private static string Stars(string html)
    {
        List<string> stars = [];
        foreach (Match button in StarButton.Matches(html))
        {
            stars.Add($"{button.Groups["id"].Value}:{button.Groups["pressed"].Value}>{button.Groups["next"].Value}");
        }

        return string.Join(",", stars);
    }

    #endregion Private Methods
}
