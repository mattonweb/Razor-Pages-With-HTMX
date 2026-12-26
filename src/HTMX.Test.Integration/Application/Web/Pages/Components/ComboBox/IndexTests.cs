namespace HTMX.Test.Integration.Application.Web.Pages.Components.ComboBox;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Combo box page, at /components/combo-box, run through the whole application:
/// every part drawn, the suggestions answered as a part, and, in Edge, a venue chosen with the arrow keys, text sent
/// without choosing, and the same form with script off.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/combo-box";

    // What a screen reader is told about the input: its role, whether its suggestions are open, and the one it is on.
    private const string State = "() => { const input = document.getElementById('venue'); return [input.role, "
        + "input.ariaExpanded, input.getAttribute('aria-activedescendant')].join(); }";

    // A suggestion in the open panel.
    private const string Suggestion = "#venue-suggestions:not([hidden]) [role=option]";

    // An element that still carries the combo-box attribute, which the tag helper takes away when it draws a part. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+combo-box[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole with every part drawn, its heading focused only when a
    /// boosted link loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public async Task Get_ThePage_DrawsEveryPart(string kind, bool focused)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, Enum.Parse<HtmxRequest>(kind)).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, focused, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, with every part drawn.");
    }

    /// <summary>
    /// Integration test to verify that HTMX gets the suggestions alone, and how many there are for the status line.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_Suggestions_AnswersThemAndTheirCount()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer answer = await Requests.GetAsync(browser, $"{Address}?handler=Suggest&venue=har", HtmxRequest.Partial)
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false),
            (answer.Status, Html.IsWholePage(answer.Body)),
            "HTMX should get a part of the page.");
        Assert.Contains(
            "<hx-partial hx-target=\"#venue-status\" hx-swap=\"innerHTML\">3 venues.</hx-partial>",
            answer.Body,
            "The answer should say how many match.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that typing opens the suggestions with none of them chosen, that the arrow keys
    /// move through them while the input keeps the focus, and that Enter fills it in and closes them.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task ArrowKeys_ThenEnter_ChooseASuggestion()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.FocusAsync("#venue").ConfigureAwait(false);
            await page.Keyboard.TypeAsync("har").ConfigureAwait(false);
            await page.Locator(Suggestion).First.WaitForAsync().ConfigureAwait(false);
            string typed = await page.EvaluateAsync<string>(State).ConfigureAwait(false);
            await page.Keyboard.PressAsync("ArrowDown").ConfigureAwait(false);
            await page.Keyboard.PressAsync("ArrowDown").ConfigureAwait(false);
            string moved = await page.EvaluateAsync<string>(State).ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            string chosen = await page.EvaluateAsync<string>(State).ConfigureAwait(false);
            string name = await page.InputValueAsync("#venue").ConfigureAwait(false);
            string id = await page.InputValueAsync("#venue-id").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("combobox,true,", "combobox,true,venue-option-10013", "combobox,false,", "Harbor View Suite", "10013"),
                (typed, moved, chosen, name, id),
                "The second suggestion should fill the input, and the suggestions close.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Escape closes the suggestions and keeps the text, and that the button in
    /// the input opens every venue.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Escape_WhileSuggestionsLoad_KeepsThemClosed()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.FocusAsync("#venue").ConfigureAwait(false);
            await page.Keyboard.TypeAsync("mill").ConfigureAwait(false);
            await page.Locator(Suggestion).First.WaitForAsync().ConfigureAwait(false);
            await page.Keyboard.PressAsync("Escape").ConfigureAwait(false);
            string closed = await page.EvaluateAsync<string>(State).ConfigureAwait(false);
            string text = await page.InputValueAsync("#venue").ConfigureAwait(false);
            await page.FillAsync("#venue", string.Empty).ConfigureAwait(false);
            await page.Locator("#venue-list [role=option]").Nth(7).WaitForAsync().ConfigureAwait(false);
            await page.Keyboard.PressAsync("Escape").ConfigureAwait(false);
            await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Show the venues" }).First.ClickAsync().ConfigureAwait(false);
            await page.Locator(Suggestion).First.WaitForAsync().ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "venue").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("combobox,false,", "mill", "venue"),
                (closed, text, focused),
                "Escape should close the suggestions alone, and the button open them with the keyboard in the input.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that text sent as it was typed is matched by the server, which asks which of two
    /// venues of one name is meant, with script on and with it off, when the field is a text input.
    /// </summary>
    /// <param name="scripting">How the browser runs script, by its name in <see cref="Scripting"/>.</param>
    /// <param name="role">The input's role, or <see langword="null"/> for a text input.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), "combobox", DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), null, DisplayName = "With script off")]
    public async Task Send_ANameTwoVenuesShare_AsksWhich(string scripting, string? role)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting)).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            string? drawn = await page.GetAttributeAsync("#venue", "role").ConfigureAwait(false);
            await page.FillAsync("#venue", "old mill").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Old Mill, Sampleton" }).ClickAsync().ConfigureAwait(false);
            await page.GetByText("Old Mill, Sampleton. Nothing was booked.").WaitForAsync().ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "venue").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (role, "venue"),
                (drawn, focused),
                "The venue pressed should be chosen, with the keyboard back in the input.");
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
}
