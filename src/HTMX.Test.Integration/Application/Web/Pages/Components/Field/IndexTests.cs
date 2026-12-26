namespace HTMX.Test.Integration.Application.Web.Pages.Components.Field;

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
/// Contains integration tests for the Field page, at /components/field, run through the whole application: a form
/// that starts an invented project, drawn by the field's tag helper, with each invalid control tied to its message by
/// the two tag helpers beside it in the page's own folder, refused and passed with HTMX and without it, its name
/// checked as it is typed, and, in Edge, where the keyboard goes.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address, and its name check's.
    private const string Address = "/components/field";
    private const string CheckNameAddress = "/components/field?handler=CheckName";

    // The message the Name field shows when another project has the name.
    private const string NameTakenMessage = "Another project already has this name.";

    // A script that reads what the stylesheet adds after Name's label, which is required: its asterisk.
    private const string AfterNamesLabel =
        "() => getComputedStyle(document.querySelector('label[for=Input_Name]'), '::after').content";

    // An element that still carries the field attribute, which the tag helper takes away when it draws a field or one
    // of its parts. Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnField = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+field[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A field the tag helper drew, by the utilities it starts with.
    private static readonly Regex DrawnField = new Regex(
        "\\sclass=\"grid min-w-0 content-start gap-1 ",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A hint the tag helper drew, and its id.
    private static readonly Regex DrawnHint = new Regex(
        "<p(?=[^>]*\\sclass=\"text-sm text-fg-muted\")(?=[^>]*\\sid=\"(?<id>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A message the tag helper drew, and the id its own tag helper gave it, in whichever order the element writes
    // them, beside the class the framework adds.
    private static readonly Regex DrawnMessage = new Regex(
        "<span(?=[^>]*\\sclass=\"[^\"]*\\btext-danger empty:hidden)(?=[^>]*\\sid=\"(?<id>[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // One of the form's controls marked invalid, its id, the description it names, and whether it says autofocus.
    private static readonly Regex InvalidControl = new Regex(
        "<(?:input|select)(?=[^>]*\\saria-invalid=\"true\")(?=[^>]*\\sid=\"(?<id>Input_[^\"]+)\")"
        + "(?=[^>]*\\saria-describedby=\"(?<described>[^\"]+)\")"
        + "(?<focused>(?=[^>]*\\sautofocus(?:=\"autofocus\")?[\\s/>]))?[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The summary, an alert that says autofocus, and the first message in the list it holds.
    private static readonly Regex FocusedSummary = new Regex(
        "<div(?=[^>]*\\srole=\"alert\")(?=[^>]*\\sautofocus=\"autofocus\")[^>]*>"
        + "\\s*<ul>\\s*<li>(?<message>[^<]+)</li>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // One of the form's controls that says it is required, and its id.
    private static readonly Regex RequiredControl = new Regex(
        "<(?:input|select|textarea)(?=[^>]*\\saria-required=\"true\")"
        + "(?=[^>]*\\sid=\"(?<id>Input_[^\"]+)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The Name field's control, empty and saying autofocus, as a form that passed draws it again.
    private static readonly Regex FocusedEmptyName = new Regex(
        "<input(?=[^>]*\\sid=\"Input_Name\")(?=[^>]*\\sautofocus=\"autofocus\")(?=[^>]*\\svalue=\"\")",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the field's tag helper, found by the application in its new folder, draws each of the
    /// form's seven fields and the examples' eight, their hints and their messages, each of the form's with the id its own
    /// tag helper gives it, leaving no element with the attribute that names the field or one of its parts, and none
    /// of the form's controls invalid.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheFormWithTheTagHelpers()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string messages = "Input_Name-error Input_Code-error Input_Kind-error Input_Starts-error Input_Ends-error "
            + "look-invalid-message";

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnField.Count(page.Body);
        int drawn = DrawnField.Count(page.Body);
        int invalid = InvalidControl.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (15, "code-hint ends-hint owner-hint status-hint look-hint-words", messages, 0),
            (drawn, Joined(DrawnHint, page.Body), Joined(DrawnMessage, page.Body), invalid),
            "The fields, their hints and their messages should be drawn, with none of the form's invalid.");
    }

    /// <summary>
    /// Integration test to verify that the form's required controls, Name, Kind and Starts, say they are required, as
    /// a screen reader announces them, and no other control does.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_SaysWhichControlsAreRequired()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "Input_Name Input_Kind Input_Starts"),
            (page.Status, Joined(RequiredControl, page.Body)),
            "Name, Kind and Starts should say they are required, and no other control.");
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
    /// Integration test to verify that an empty form HTMX sends is refused with 422 and the form's card alone, each
    /// required control marked invalid and naming its message, the first alone saying autofocus, and each message
    /// saying what to do.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_EmptyFormByHtmx_MarksEachRequiredControl()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, string.Empty, string.Empty)
            .ConfigureAwait(false);

        // Act (When)
        Answer card = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        bool sampleForm = card.Body.Contains("id=\"sample-form\"", StringComparison.Ordinal);
        string marked = string.Join(
            " ",
            InvalidControl.Matches(card.Body).Select(static match => Described(match)));
        bool said = card.Body.Contains("Enter a name.", StringComparison.Ordinal)
            && card.Body.Contains("Choose a kind.", StringComparison.Ordinal)
            && card.Body.Contains("Enter the day it starts.", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.UnprocessableEntity, false, true),
            (card.Status, Html.IsWholePage(card.Body), sampleForm),
            "HTMX should get the form's card alone with 422.");
        Assert.AreEqual(
            ("Input_Name:Input_Name-error:focused Input_Kind:Input_Kind-error Input_Starts:Input_Starts-error", true),
            (marked, said),
            "Each required control should be marked and name its message, the first focused, each message said.");
    }

    /// <summary>
    /// Integration test to verify that a form sent without HTMX whose project ends before it starts is refused with
    /// 422 and the whole page, its summary an alert that says autofocus and holds the message, with no control
    /// marked invalid, since neither day is wrong alone.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_EndsBeforeStartsWithoutHtmx_FocusesTheSummary()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, "Lantern Two", "2027-02-01")
            .ConfigureAwait(false);

        // Act (When)
        Answer page = await Requests.PostAsync(browser, Address, HtmxRequest.None, form).ConfigureAwait(false);
        string summary = FocusedSummary.Match(page.Body).Groups["message"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.UnprocessableEntity, true, "The project ends before it starts. Change either day.", 0),
            (page.Status, Html.IsWholePage(page.Body), summary, InvalidControl.Count(page.Body)),
            "The page should come back with the summary focused, and no control marked.");
    }

    /// <summary>
    /// Integration test to verify that a form HTMX sends that passes is answered with the form's card, empty again
    /// with the Name field saying autofocus, and, for the toast region, the toast that says nothing was saved.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_FormPassesByHtmx_AnswersTheEmptyFormAndAToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, "Lantern Two", "2027-04-01")
            .ConfigureAwait(false);

        // Act (When)
        Answer card = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        bool toast = card.Body.Contains("<hx-partial hx-target=\"#toasts\"", StringComparison.Ordinal)
            && card.Body.Contains("Lantern Two passed every check. Nothing was saved.", StringComparison.Ordinal);
        bool nameFocused = FocusedEmptyName.IsMatch(card.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, true, true),
            (card.Status, Html.IsWholePage(card.Body), toast, nameFocused),
            "HTMX should get the empty form with Name focused, and the toast.");
    }

    /// <summary>
    /// Integration test to verify that a form sent without HTMX that passes is redirected back to the page, which then
    /// shows the toast it left, so that refreshing the page does not post the form again.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_FormPassesWithoutHtmx_RedirectsToThePageWithTheToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, "Lantern Two", "2027-04-01")
            .ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.None, form).ConfigureAwait(false);
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        bool toast = page.Body.Contains("Lantern Two passed every check. Nothing was saved.", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, Address, true),
            (answer.Status, answer.Headers["Location"], toast),
            "The form should redirect back to the page, which shows the toast.");
    }

    /// <summary>
    /// Integration test to verify that the name check answers 200 with the Name field alone, marked when another
    /// project has the name, with its message a polite live region, and with no control saying autofocus.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task PostCheckName_TakenName_AnswersTheFieldMarkedWithoutFocus()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await FormAsync(browser, "atlas", string.Empty)
            .ConfigureAwait(false);

        // Act (When)
        Answer field = await Requests.PostAsync(browser, CheckNameAddress, HtmxRequest.Partial, form)
            .ConfigureAwait(false);
        Match control = InvalidControl.Match(field.Body);
        bool said = field.Body.Contains(NameTakenMessage, StringComparison.Ordinal);
        bool live = field.Body.Contains("aria-live=\"polite\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, "Input_Name:Input_Name-error", true, true),
            (field.Status, Html.IsWholePage(field.Body), Described(control), said, live),
            "The check should answer with the Name field marked, no control focused, its message a live region.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Start project pressed on an empty form puts the keyboard on Name, the
    /// first invalid control, which says it is invalid and shows its message: with HTMX, which replaces the form's
    /// card, and without it, when the browser posts the form and loads the page that comes back. The console reports
    /// nothing but the 422 itself.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.WithoutHtmx), DisplayName = "Without HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task StartProject_EmptyForm_PutsTheKeyboardOnTheFirstInvalidControl(string scripting)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator startProject = page.GetByRole(
                AriaRole.Button,
                new PageGetByRoleOptions { Name = "Start project", Exact = true });
            ILocator nameMessage = page.Locator(
                "#Input_Name-error",
                new PageLocatorOptions { HasText = "Enter a name." });

            // Act (When)
            await startProject.ClickAsync().ConfigureAwait(false);
            await nameMessage.WaitForAsync().ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "Input_Name").ConfigureAwait(false);
            string? invalid = await page.Locator("#Input_Name").GetAttributeAsync("aria-invalid").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Input_Name", "true"),
                (focused, invalid),
                "The keyboard should be on Name, which should say it is invalid.");
            Assert.IsEmpty(
                edge.ConsoleErrors.Where(static error => !error.Contains("422", StringComparison.Ordinal)),
                "The console should report nothing but the 422: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a name another project has is marked while it is typed, with no button
    /// pressed, and that the keyboard stays in the field, where the typing goes on. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Type_ATakenName_MarksItAndKeepsTheKeyboard()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator name = page.Locator("#Input_Name");
            ILocator taken = page.Locator("#Input_Name-error", new PageLocatorOptions { HasText = NameTakenMessage });

            // Act (When)
            await name.ClickAsync().ConfigureAwait(false);
            await name.PressSequentiallyAsync("Atlas").ConfigureAwait(false);
            await taken.WaitForAsync().ConfigureAwait(false);
            string[] focused = await page.EvaluateAsync<string[]>(
                    "() => [document.activeElement.id, document.activeElement.value]")
                .ConfigureAwait(false);
            string? invalid = await name.GetAttributeAsync("aria-invalid").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Input_Name", "Atlas", "true"),
                (focused[0], focused[1], invalid),
                "Name should be marked as taken, with the keyboard still in it.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a required control's asterisk is only its look: Name's label still shows
    /// it, and Edge gives a screen reader a text box named Name, without it, that is required, since the control itself
    /// says so. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Load_ARequiredControl_IsNamedWithoutItsAsterisk()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;

            // Act (When)
            await page.GotoAsync(Address).ConfigureAwait(false);
            string afterLabel = await page.EvaluateAsync<string>(AfterNamesLabel).ConfigureAwait(false);
            AccessibleNode control = await AccessibilityTree.ReadNodeAsync(page, "#Input_Name").ConfigureAwait(false);
            AccessibleNode expected = new AccessibleNode { Role = "textbox", Name = "Name", Required = true };

            // Assert (Then)
            Assert.IsTrue(
                afterLabel.Contains('*', StringComparison.Ordinal),
                $"The label should show the asterisk: {afterLabel}.");
            Assert.AreEqual(
                expected,
                control,
                "The control should be named without the asterisk, and say it is required.");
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
    /// Builds the form as the browser would post it: a client project that starts on 1 March 2027, with the
    /// antiforgery token from the page.
    /// </summary>
    /// <param name="browser">The browser, which keeps the token's cookie.</param>
    /// <param name="name">The name typed, or empty for none; empty also leaves Kind and Starts empty.</param>
    /// <param name="ends">The day it ends, such as <c>2027-04-01</c>, or empty for none.</param>
    /// <returns>The form's fields, by name.</returns>
    private static async Task<IEnumerable<KeyValuePair<string, string>>> FormAsync(
        HttpClient browser,
        string name,
        string ends)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        bool empty = name.Length == 0;
        Dictionary<string, string> fields = new Dictionary<string, string>
        {
            ["Input.Name"] = name,
            ["Input.Code"] = string.Empty,
            ["Input.Kind"] = empty ? string.Empty : "2",
            ["Input.Starts"] = empty ? string.Empty : "2027-03-01",
            ["Input.Ends"] = ends,
        };
        return Html.Form(token, fields);
    }

    /// <summary>
    /// Says what an invalid control is: its id, the description it names, and whether it says autofocus.
    /// </summary>
    /// <param name="control">The control, as the pattern found it.</param>
    /// <returns>Its id and description, a colon apart, and then ":focused" for one that says autofocus.</returns>
    private static string Described(Match control)
    {
        string focused = control.Groups["focused"].Success ? ":focused" : string.Empty;
        return $"{control.Groups["id"].Value}:{control.Groups["described"].Value}{focused}";
    }

    /// <summary>
    /// Reads the ids a pattern finds in a text, in order.
    /// </summary>
    /// <param name="pattern">The pattern, whose group <c>id</c> holds each id.</param>
    /// <param name="text">The text.</param>
    /// <returns>The ids, in order, joined by spaces.</returns>
    private static string Joined(Regex pattern, string text)
    {
        return string.Join(" ", pattern.Matches(text).Select(static match => match.Groups["id"].Value));
    }

    #endregion Private Methods
}
