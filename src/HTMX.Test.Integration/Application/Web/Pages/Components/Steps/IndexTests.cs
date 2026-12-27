namespace HTMX.Test.Integration.Application.Web.Pages.Components.Steps;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Steps page, at /components/steps, run through the whole application: the steps,
/// drawn by their tag helper, which sits in the page's own folder, above a form split into three steps that posts to
/// the page with HTMX and without it.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address, which the form posts to.
    private const string Address = "/components/steps";

    // The step's heading, which takes the keyboard when the form moves to another step.
    private const string StepHeading = "sample-step-heading";

    // An element that still carries the steps attribute, which the tag helper takes away when it draws one.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnStep = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+steps[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // Each drawn step, with what tells its state: aria-current, or the text out of sight after its label.
    private static readonly Regex DrawnStep = new Regex(
        "<li class=\"relative flex flex-1[^\"]*\"(?<current> aria-current=\"step\")?>(?<body>.*?)</li>",
        RegexOptions.CultureInvariant | RegexOptions.Singleline,
        TimeSpan.FromSeconds(1));

    // The step's heading, saying which step the form is on.
    private static readonly Regex StepTitle = new Regex(
        "<h3 id=\"sample-step-heading\"[^>]*>\\s*(?<title>[^<]+?)\\s*</h3>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The name carried in a hidden field, its attributes in whichever order the tag helper writes them.
    private static readonly Regex CarriedName = new Regex(
        "<input(?=[^>]*\\stype=\"hidden\")(?=[^>]*\\sname=\"Input.Name\")(?=[^>]*\\svalue=\"Harbor Lane\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, the steps drawn with the first current and the others to come, and a form whose default button is
    /// the hidden one that moves on, so that Enter never presses Back.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsTheFirstStep()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnStep.Count(page.Body);
        string states = StatesIn(page.Body);
        string title = StepTitle.Match(page.Body).Groups["title"].Value;
        string defaultButton = Html.DefaultButton(page.Body, Address);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            ("current|next|next", "Step 1 of 3: Name", "<button type=\"submit\" hidden>", false),
            (states, title, defaultButton, Html.Focused(page.Body, StepHeading)),
            "The form should be at its first step, unfocused, its default button the hidden one.");
    }

    /// <summary>
    /// Integration test to verify that a first step sent by HTMX with a name answers the form's card alone at the
    /// second step, the first done, the name carried in a hidden field, and the step's heading taking the keyboard.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_NameByHtmx_AnswersTheRegionStep()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, "1", "Harbor Lane", string.Empty)
            .ConfigureAwait(false);

        // Act (When)
        Answer card = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        string title = StepTitle.Match(card.Body).Groups["title"].Value;
        bool focused = Html.Focused(card.Body, StepHeading);
        bool carried = CarriedName.IsMatch(card.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, "done|current|next", "Step 2 of 3: Region", true, true),
            (card.Status, Html.IsWholePage(card.Body), StatesIn(card.Body), title, carried, focused),
            "HTMX should get the card alone at the region, the name carried and the step's heading focused.");
    }

    /// <summary>
    /// Integration test to verify that a first step sent by HTMX with no name answers 422 with the card still at the
    /// first step, its name field taking the keyboard rather than the step's heading.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_NoNameByHtmx_Answers422AtTheFirstStep()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, "1", string.Empty, string.Empty)
            .ConfigureAwait(false);

        // Act (When)
        Answer card = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        string title = StepTitle.Match(card.Body).Groups["title"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.UnprocessableEntity, "Step 1 of 3: Name", true, false),
            (card.Status, title, Html.Focused(card.Body, "Input_Name"), Html.Focused(card.Body, StepHeading)),
            "HTMX should get 422 at the first step, with the name field focused.");
    }

    /// <summary>
    /// Integration test to verify that Back at the review, sent by HTMX, answers the second step with the region
    /// chosen before still chosen.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_BackFromTheReviewByHtmx_AnswersTheRegionStillChosen()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        List<KeyValuePair<string, string>> form = [.. await FormAsync(browser, "3", "Harbor Lane", "4")
            .ConfigureAwait(false)];
        form.Add(new KeyValuePair<string, string>("Move", "back"));

        // Act (When)
        Answer card = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        string title = StepTitle.Match(card.Body).Groups["title"].Value;
        bool chosen = card.Body.Contains(
            "<option selected=\"selected\" value=\"4\">Europe</option>",
            StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "Step 2 of 3: Region", true),
            (card.Status, title, chosen),
            "Back should answer the region, with Europe still chosen.");
    }

    /// <summary>
    /// Integration test to verify that the review sent without HTMX is redirected back to the page, which then shows
    /// the toast it left and the form at its first step, so that refreshing the page does not post the form again.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_ReviewWithoutHtmx_RedirectsToThePageWithTheToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, "3", "Harbor Lane", "4")
            .ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.None, form).ConfigureAwait(false);
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        bool toast = page.Body.Contains(
            "Harbor Lane in Europe passed every step. Nothing was saved.",
            StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, Address, true, "current|next|next"),
            (answer.Status, answer.Headers["Location"], toast, StatesIn(page.Body)),
            "The form should redirect back to the page, which shows the toast and the first step.");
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
    /// Integration test to verify that a finished step's button takes the form back to it with the answers so far, the
    /// steps after it to come again.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_AFinishedStepByHtmx_AnswersThatStepWithItsAnswer()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        List<KeyValuePair<string, string>> form = [.. await FormAsync(browser, "3", "Harbor Lane", "4")
            .ConfigureAwait(false)];
        form.Add(new KeyValuePair<string, string>("ReturnTo", "1"));

        // Act (When)
        Answer card = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        string title = StepTitle.Match(card.Body).Groups["title"].Value;
        bool kept = card.Body.Contains("value=\"Harbor Lane\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "Step 1 of 3: Name", "current|next|next", true),
            (card.Status, title, StatesIn(card.Body), kept),
            "The form should be back at the name, which it still holds.");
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
    /// <param name="step">The step the form was on.</param>
    /// <param name="name">The workspace's name, or empty for none.</param>
    /// <param name="region">The region's number, or empty for none.</param>
    /// <returns>The form's fields, by name.</returns>
    private static async Task<IEnumerable<KeyValuePair<string, string>>> FormAsync(
        HttpClient browser,
        string step,
        string name,
        string region)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        Dictionary<string, string> fields = new Dictionary<string, string>
        {
            ["Input.Step"] = step,
            ["Input.Name"] = name,
            ["Input.Region"] = region,
        };
        return Html.Form(token, fields);
    }

    /// <summary>
    /// Reads the state of each drawn step, in order: current when it says aria-current, done when it says so out of
    /// sight, and next otherwise.
    /// </summary>
    /// <param name="html">The page or the card.</param>
    /// <returns>The states, joined by bars.</returns>
    private static string StatesIn(string html)
    {
        int start = html.IndexOf("id=\"sample-form\"", StringComparison.Ordinal);
        int end = html.IndexOf("</ol>", start, StringComparison.Ordinal);
        return string.Join("|", DrawnStep.Matches(html[start..end]).Select(static step => StateOf(step)));
    }

    /// <summary>
    /// Reads one drawn step's state.
    /// </summary>
    /// <param name="step">The step, as the pattern found it.</param>
    /// <returns>Its state.</returns>
    private static string StateOf(Match step)
    {
        if (step.Groups["current"].Success)
        {
            return "current";
        }

        return step.Groups["body"].Value.Contains("(done)", StringComparison.Ordinal) ? "done" : "next";
    }

    #endregion Private Methods
}
