namespace HTMX.Test.Integration.Application.Web.Pages.Components.Card;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Card page, at /components/card, run through the whole application: the card and
/// each of its parts, drawn by the card's tag helper, which sits in the page's own folder.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/card";

    // An element that still carries the card attribute, which the card's tag helper takes away when it draws one.
    private static readonly Regex UndrawnCard = new Regex(
        "<[a-z]+\\b[^>]*\\scard[=\\s>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A card the tag helper drew, by the shadow only the card itself has: the whole class name, not one under a
    // variant, such as the pressed theme button's aria-pressed:shadow-card in the header.
    private static readonly Regex DrawnCard = new Regex(
        "class=\"(?:[^\"]*\\s)?shadow-card(?=[\\s\"])",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the card's tag helper, found by the application in its new folder, draws the page's
    /// seven cards, leaving no element with the attribute that names a card or one of its parts.
    /// </summary>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsEveryCardWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnCard.Count(page.Body);
        int drawn = DrawnCard.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, 31),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, drawn),
            "The page should arrive whole, its heading unfocused, with its 31 cards drawn by the tag helper.");
    }

    /// <summary>
    /// Integration test to verify that a note written with HTMX answers the note's card with HX-Trigger naming the
    /// event, and that the notes' card, asked for in part as it asks when it hears the event, then holds the note.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_NoteByHtmx_RaisesTheEventTheNotesCardAnswers()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form =
            Html.Form(token, [new KeyValuePair<string, string>("Input.Text", "Call the depot about Thursday.")]);

        // Act (When)
        Answer written = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        Answer notes = await Requests.GetAsync(browser, Address, HtmxRequest.Partial).ConfigureAwait(false);
        bool alone = !Html.IsWholePage(notes.Body) && notes.Body.Contains("id=\"notes-card\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "notes-changed", HttpStatusCode.OK, true),
            (written.Status, written.Headers["HX-Trigger"], notes.Status, alone),
            "The note should raise the event, and the notes' card answer alone.");
        Assert.Contains(
            "Call the depot about Thursday.",
            notes.Body,
            "The notes' card should hold the note.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a note written in the note's card shows in the notes' card, which loads
    /// itself again when it hears the event, while the keyboard stays in the note's field, ready for the next. The
    /// console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Write_ANote_ShowsItInTheOtherCard()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator note = page.Locator("#Input_Text");

            // Act (When)
            await note.FillAsync("Call the depot about Thursday.").ConfigureAwait(false);
            await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Write the note" })
                .ClickAsync()
                .ConfigureAwait(false);
            await page.Locator("#notes-card").GetByText("Call the depot about Thursday.").WaitForAsync()
                .ConfigureAwait(false);
            string focused = await page.EvaluateAsync<string>("() => document.activeElement?.id ?? ''")
                .ConfigureAwait(false);
            string field = await note.InputValueAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Input_Text", string.Empty),
                (focused, field),
                "The note's field should be empty again and keep the keyboard.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Integration test to verify that HTMX asking for a tab gets the order's card alone, at that tab.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_TabAskedForByHtmx_AnswersTheOrdersCard()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, Address + "?tab=items", HtmxRequest.Partial)
            .ConfigureAwait(false);
        bool alone = card.Body.TrimStart().StartsWith("<section id=\"order-card\"", StringComparison.Ordinal);
        bool items = card.Body.Contains("Two sample mugs", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, true),
            (card.Status, alone, items),
            "HTMX should get the order's card alone, showing its items.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that pressing a tab in the card's header shows its part of the order at an
    /// address that names it: with HTMX, the keyboard staying on the tab, and with script off, which loads the page.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Tab_InTheHeader_ShowsItsPart(string scripting)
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
            await page.ClickAsync("#order-tab-items").ConfigureAwait(false);
            await page.Locator("#order-card").GetByText("Two sample mugs").WaitForAsync().ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, $"{Address}?tab=items").ConfigureAwait(false);
            string? current = await page.Locator("#order-card [aria-current=page]").GetAttributeAsync("id")
                .ConfigureAwait(false);
            string focused = mode == Scripting.On
                ? await PageWaits.ForFocusAsync(page, "order-tab-items").ConfigureAwait(false)
                : "order-tab-items";

            // Assert (Then)
            Assert.AreEqual(
                ("order-tab-items", "order-tab-items"),
                (current, focused),
                "The tab pressed should be the current one and keep the keyboard.");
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
