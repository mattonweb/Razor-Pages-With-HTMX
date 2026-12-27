namespace HTMX.Test.Integration.Application.Web.Pages.Components.Rating;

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
/// Contains integration tests for the Rating page, at /components/rating, run through the whole application: a form
/// whose stars, drawn by the rating's tag helper, which sits in the page's own folder, are radio buttons that HTMX
/// sends as they change, and a score shown as an image.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address, which the form posts to.
    private const string Address = "/components/rating";

    // An element that still carries the rating attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+rating[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A star's radio, named by its score, and whether it is checked, its attributes in whichever order they are.
    private static readonly Regex StarRadio = new Regex(
        "<input(?=[^>]*\\stype=\"radio\")(?=[^>]*\\saria-label=\"(?<name>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A star's label, drawn, after its radio, its attributes in whichever order they are.
    private static readonly Regex StarLabel = new Regex(
        "<label(?=[^>]*\\sclass=\"[^\"]*\\bgroup-has-\\[:checked\\]/rating:text-warning\\b)(?=[^>]*\\sfor=\"score-[1-5]\")",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The form, and how HTMX sends it.
    private static readonly Regex HtmxForm = new Regex(
        "<form(?=[^>]*\\sid=\"rating-form\")(?=[^>]*\\shx-trigger=\"change, submit\")(?=[^>]*\\shx-swap=\"outerHTML\")",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, every part drawn, a form HTMX sends as it changes, five stars named by their scores with none chosen,
    /// and a score shown as one image named by the score.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheStarsWithNoneChosen()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        string named = string.Join("|", StarRadio.Matches(page.Body).Select(static radio => radio.Groups["name"].Value));
        int labels = StarLabel.Count(page.Body);
        bool chosen = page.Body.Contains("checked=\"checked\"", StringComparison.Ordinal);
        bool shown = page.Body.Contains("role=\"img\" aria-label=\"Rated 4 out of 5\"", StringComparison.Ordinal);
        bool sendable = HtmxForm.IsMatch(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, true),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, sendable),
            "The page should arrive whole, its heading unfocused, nothing left undrawn, with the form HTMX sends.");
        Assert.AreEqual(
            ("1 out of 5|2 out of 5|3 out of 5|4 out of 5|5 out of 5", 5, false, true),
            (named, labels, chosen, shown),
            "Five stars should be named by their scores, none chosen, and the score shown named as an image.");
    }

    /// <summary>
    /// Integration test to verify that a score sent by HTMX gets the form alone with that star chosen, and, for the
    /// toast region, the toast that says what was recorded.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_ScoreByHtmx_AnswersTheFormAndAToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, "4").ConfigureAwait(false);

        // Act (When)
        Answer card = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        string chosen = Regex.Match(
            card.Body,
            "<input(?=[^>]*\\schecked=\"checked\")[^>]*\\svalue=\"(?<score>[1-5])\"",
            RegexOptions.CultureInvariant,
            TimeSpan.FromSeconds(1)).Groups["score"].Value;
        bool toast = card.Body.Contains("<hx-partial hx-target=\"#toasts\"", StringComparison.Ordinal)
            && card.Body.Contains("Recorded 4 out of 5. Nothing was saved.", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, true, "4", true),
            (card.Status, Html.IsWholePage(card.Body), HtmxForm.IsMatch(card.Body), chosen, toast),
            "HTMX should get the form alone with the fourth star chosen, and the toast.");
    }

    /// <summary>
    /// Integration test to verify that Clear rating comes with a score, after the button Enter presses, which sends the
    /// score, and that pressing it answers the form with no star chosen and without the button.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_ClearByHtmx_AnswersTheFormWithNoStarChosen()
    {
        // Arrange (Given)
        const string clearButton = "name=\"Clear\" value=\"true\"";
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, "4").ConfigureAwait(false);
        Answer scored = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        int enter = scored.Body.IndexOf("<button type=\"submit\" hidden", StringComparison.Ordinal);
        int clear = scored.Body.IndexOf(clearButton, StringComparison.Ordinal);

        // Act (When)
        form = form.Append(new KeyValuePair<string, string>("Clear", "true"));
        Answer card = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        bool chosen = card.Body.Contains("checked=\"checked\"", StringComparison.Ordinal);
        bool left = card.Body.Contains(clearButton, StringComparison.Ordinal);

        // Assert (Then)
        Assert.IsTrue(
            enter >= 0 && enter < clear,
            "Clear rating should come with a score, after the button Enter presses.");
        Assert.AreEqual(
            (HttpStatusCode.OK, false, false, true),
            (card.Status, chosen, left, Html.Focused(card.Body, "score-1")),
            "The form should come back with no star chosen, the button gone and the first star focused.");
    }

    /// <summary>
    /// Integration test to verify that the form sent without HTMX and with no score answers 422 with the whole page,
    /// its first star taking the keyboard and the fieldset described by the message.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_NoScoreWithoutHtmx_Answers422WithTheFirstStarFocused()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, string.Empty).ConfigureAwait(false);

        // Act (When)
        Answer page = await Requests.PostAsync(browser, Address, HtmxRequest.None, form).ConfigureAwait(false);
        bool described = page.Body.Contains("aria-describedby=\"Input_Score-error\"", StringComparison.Ordinal)
            && page.Body.Contains("Choose a rating.", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.UnprocessableEntity, true, true, true),
            (page.Status, Html.IsWholePage(page.Body), Html.Focused(page.Body, "score-1"), described),
            "The page should come back with 422, its first star focused and the fieldset described by the message.");
    }

    /// <summary>
    /// Integration test to verify that a score sent without HTMX is redirected back to the page, which then shows the
    /// score chosen and the toast, so that refreshing the page does not post the form again.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_ScoreWithoutHtmx_RedirectsToThePageWithTheScore()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, "2").ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.None, form).ConfigureAwait(false);
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        bool chosen = Regex.IsMatch(
            page.Body,
            "<input(?=[^>]*\\schecked=\"checked\")(?=[^>]*\\svalue=\"2\")",
            RegexOptions.CultureInvariant,
            TimeSpan.FromSeconds(1));
        bool toast = page.Body.Contains("Recorded 2 out of 5. Nothing was saved.", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, Address, true, true),
            (answer.Status, answer.Headers["Location"], chosen, toast),
            "The form should redirect back to the page, which shows the score chosen and the toast.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Clear rating takes back a score just given, and leaves the page with it:
    /// the keyboard goes to the first star when HTMX sent it. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Click_ClearRating_TakesTheScoreBack(string scripting)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.FocusAsync("#score-3").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Space").ConfigureAwait(false);
            if (mode == Scripting.Off)
            {
                PageGetByRoleOptions apply = new PageGetByRoleOptions { Name = "Apply", Exact = true };
                await page.GetByRole(AriaRole.Button, apply).ClickAsync().ConfigureAwait(false);
            }

            // Act (When)
            ILocator clear = page.Locator("#rating-form button[name=Clear]");
            await clear.ClickAsync().ConfigureAwait(false);
            await edge.Toast.Filter(new LocatorFilterOptions { HasText = "Rating cleared." })
                .WaitForAsync()
                .ConfigureAwait(false);
            int chosen = await page.Locator("#rating-form input:checked").CountAsync().ConfigureAwait(false);
            int left = await clear.CountAsync().ConfigureAwait(false);
            string focused = mode == Scripting.On
                ? await PageWaits.ForFocusAsync(page, "score-1").ConfigureAwait(false)
                : "a new page";

            // Assert (Then)
            Assert.AreEqual(
                (0, 0, mode == Scripting.On ? "score-1" : "a new page"),
                (chosen, left, focused),
                "No star should be chosen, the button gone, and the keyboard on the first star when HTMX sent it.");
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
    /// Builds the form as the browser would post it, with the antiforgery token from the page.
    /// </summary>
    /// <param name="browser">The browser, which keeps the token's cookie.</param>
    /// <param name="score">The score chosen, or empty for none.</param>
    /// <returns>The form's fields, by name.</returns>
    private static async Task<IEnumerable<KeyValuePair<string, string>>> FormAsync(HttpClient browser, string score)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        Dictionary<string, string> fields = [];
        if (score.Length > 0)
        {
            fields["Input.Score"] = score;
        }

        return Html.Form(token, fields);
    }

    #endregion Private Methods
}
