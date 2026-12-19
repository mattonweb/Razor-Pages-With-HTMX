namespace HTMX.Test.Integration.Application.Web.Pages.Components.Choices;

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
/// Contains integration tests for the Choices page, at /components/choices, run through the whole application:
/// invented meeting rooms narrowed by what each has, chosen as choices drawn by the choices' tag helper, which sits in
/// the page's own folder, with the choices in the query string and the sample's card alone for HTMX.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address, which its form also sends to.
    private const string Address = "/components/choices";

    // An element that still carries the choices attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+choices[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A choice, drawn as a pill around its checkbox, checked or not, by its key.
    private static readonly Regex DrawnChoice = new Regex(
        "<label class=\"[^\"]*\\bhas-checked:bg-accent-subtle\\b[^\"]*\">\\s*<input type=\"checkbox\" "
        + "id=\"has-(?<key>[a-z-]+)\" name=\"has\"\\s+value=\"\\k<key>\"(?<on> checked=\"checked\")?",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A room's row, by its name.
    private static readonly Regex Room = new Regex(
        "<strong>(?<name>[A-Z][a-z]+)</strong><span>Seats ",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The empty list's Clear choices link, by its id and where it leads.
    private static readonly Regex ClearChoices = new Regex(
        "<a(?=[^>]*\\sid=\"(?<id>[^\"]+)\")(?=[^>]*\\shref=\"(?<href>[^\"]+)\")[^>]*>Clear choices</a>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The form, which HTMX sends as a choice changes.
    private static readonly Regex Form = new Regex(
        "<form method=\"get\" action=\"/components/choices\" hx-get=\"/components/choices\" "
        + "hx-trigger=\"change, submit\" hx-push-url=\"true\">",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole, with every part drawn, four choices, none checked, in a
    /// form HTMX sends as one changes, and every room.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheChoicesAndEveryRoom()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("screen off, whiteboard off, video off, step-free off", true, 6),
            (Choices(page.Body), Form.IsMatch(page.Body), Room.Count(page.Body)),
            "The choices should start unchecked, in a form HTMX sends, over every room.");
    }

    /// <summary>
    /// Integration test to verify that choices HTMX sends are answered with the sample's card alone, varying by
    /// HX-Request-Type, the choices checked and the rooms that have both.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_ChoicesSentByHtmx_AnswersTheSampleAlone()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, $"{Address}?has=video&has=screen", HtmxRequest.Partial)
            .ConfigureAwait(false);
        bool alone = card.Body.StartsWith("<section id=\"sample-rooms\"", StringComparison.Ordinal);
        string rooms = string.Join(" ", Room.Matches(card.Body).Select(static match => match.Groups["name"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", false, true),
            (card.Status, card.Headers["Vary"], Html.IsWholePage(card.Body), alone),
            "HTMX should get the sample's card alone, varying by HX-Request-Type.");
        Assert.AreEqual(
            ("screen on, whiteboard off, video on, step-free off", "Harbor Orchard Summit"),
            (Choices(card.Body), rooms),
            "The two choices should be checked, over the rooms that have both.");
    }

    /// <summary>
    /// Integration test to verify that choices no room has all of get an empty state rather than a table with no rows,
    /// and a Clear choices link, with the id HTMX names it by, back to every room; and that the card HTMX gets for that
    /// link puts the keyboard on the first choice, since the link is not in the card it asks for.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_ChoicesNoRoomHas_SaysSoAndClearsToTheFirstChoice()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        Answer empty = await Requests
            .GetAsync(browser, $"{Address}?has=screen&has=whiteboard&has=step-free", HtmxRequest.Partial)
            .ConfigureAwait(false);
        Match clear = ClearChoices.Match(empty.Body);
        string id = clear.Groups["id"].Value;
        string address = clear.Groups["href"].Value;
        bool said = empty.Body.Contains("No room has all of these", StringComparison.Ordinal);
        Dictionary<string, string> sentBy = new Dictionary<string, string> { ["HX-Source"] = "a#" + id };

        // Act (When)
        Answer card = await Requests.GetAsync(browser, address, HtmxRequest.Partial, sentBy).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (true, 0, "sample-clear-choices", Address),
            (said, Room.Count(empty.Body), id, address),
            "The empty state should say so and offer Clear choices, by its id, back to every room.");
        Assert.AreEqual(
            (6, true),
            (Room.Count(card.Body), Html.Focused(card.Body, "has-screen")),
            "The card HTMX gets for Clear choices should show every room, the keyboard on the first choice.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Space checks a choice and the list shows only the rooms that have it, at
    /// an address that names it: as it changes with HTMX, the keyboard left on the choice, and by Apply with script
    /// off, which loads the page. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Space_OnAChoice_ShowsTheRoomsThatHaveIt(string scripting)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.FocusAsync("#has-whiteboard").ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("Space").ConfigureAwait(false);
            if (mode == Scripting.Off)
            {
                await page.ClickAsync("#sample-rooms button[type=submit]").ConfigureAwait(false);
            }

            await PageWaits.ForAddressAsync(page, $"{Address}?has=whiteboard").ConfigureAwait(false);
            IReadOnlyList<string> rooms = await page.Locator("#sample-rooms tbody strong").AllTextContentsAsync()
                .ConfigureAwait(false);
            bool on = await page.IsCheckedAsync("#has-whiteboard").ConfigureAwait(false);
            string focused = mode == Scripting.On
                ? await PageWaits.ForFocusAsync(page, "has-whiteboard").ConfigureAwait(false)
                : "a new page";

            // Assert (Then)
            Assert.AreEqual(
                ("Lantern Orchard Quarry", true, mode == Scripting.On ? "has-whiteboard" : "a new page"),
                (string.Join(" ", rooms), on, focused),
                "The rooms with a whiteboard should show, the choice checked, the keyboard on it when HTMX sent it.");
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
    /// Reads each choice drawn, in order, with whether it is checked.
    /// </summary>
    /// <param name="body">The page or the answer.</param>
    /// <returns>The choices, such as "screen on, whiteboard off".</returns>
    private static string Choices(string body)
    {
        return string.Join(
            ", ",
            DrawnChoice.Matches(body).Select(static match =>
                match.Groups["key"].Value + (match.Groups["on"].Success ? " on" : " off")));
    }

    #endregion Private Methods
}
