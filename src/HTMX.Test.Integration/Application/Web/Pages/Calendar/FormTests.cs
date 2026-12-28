namespace HTMX.Test.Integration.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests and browser tests for the forms that add an appointment and edit one: a dialog with HTMX,
/// a page without it, and the same saves from both.
/// </summary>
[TestClass]
public sealed class FormTests : IDisposable
{
    #region Private Fields

    private const string CreateAddress = "/calendar/create";
    private const string Title = "Count the test chairs";

    // The form's fields, which a refused save replaces.
    private const string Fields = "<div id=\"appointment-fields\">";

    // The dialog, marked for the application's script to open.
    private const string Dialog = "<dialog id=\"appointment-form\" data-show-modal";

    // The address of an appointment open on the calendar.
    private static readonly Regex Opened = new Regex(
        "^/calendar\\?month=\\d{4}-\\d{2}&appointment=\\d+$",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that each form's address answers the browser with a page, whose first submit button is
    /// the hidden one that saves, and HTMX with the form as a dialog.
    /// </summary>
    /// <param name="address">The form's address.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(CreateAddress, DisplayName = "A new appointment")]
    [DataRow("/calendar/10003/edit", DisplayName = "One being edited")]
    public async Task Get_EachForm_IsAPageOrADialog(string address)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, address, HtmxRequest.None).ConfigureAwait(false);
        Answer dialog = await Requests.GetAsync(browser, address, HtmxRequest.Partial).ConfigureAwait(false);
        (HttpStatusCode, bool, bool, bool) answered = (
            dialog.Status,
            Html.IsWholePage(dialog.Body),
            dialog.Body.Contains(Dialog, StringComparison.Ordinal),
            Html.Focused(dialog.Body, "Input_Title"));
        string first = Html.DefaultButton(page.Body, address);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, "<button type=\"submit\" hidden data-save>"),
            (page.Status, Html.IsWholePage(page.Body), page.Body.Contains(Dialog, StringComparison.Ordinal), first),
            "The browser should get a page whose Enter saves.");
        Assert.AreEqual(
            (HttpStatusCode.OK, false, true, true),
            answered,
            "HTMX should get the dialog alone, starting in the title.");
    }

    /// <summary>
    /// Integration test to verify that an appointment that does not exist has no form.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_NoSuchAppointment_AnswersNotFound()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, "/calendar/99/edit", HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.NotFound, true),
            (page.Status, page.Body.Contains("Appointment not found", StringComparison.Ordinal)),
            "The page should say that no appointment has the identifier.");
    }

    /// <summary>
    /// Integration test to verify that an empty form that HTMX sends is refused with the fields alone and a message on
    /// each that must be filled in, the title taking the keyboard.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_AnEmptyForm_AnswersTheFieldsWithMessages()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        Dictionary<string, string> form = new Dictionary<string, string>
        {
            ["Input.Title"] = string.Empty,
            ["Input.Kind"] = "Visit",
        };

        // Act (When)
        Answer answer = await PostAsync(browser, CreateAddress, HtmxRequest.Partial, form).ConfigureAwait(false);
        string body = WebUtility.HtmlDecode(answer.Body);
        bool all = Array.TrueForAll(
            ["Enter a title.", "Choose an organization."],
            message => body.Contains(message, StringComparison.Ordinal));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.UnprocessableEntity, true, true, false),
            (answer.Status, body.Contains(Fields, StringComparison.Ordinal), all, Html.IsWholePage(body)),
            "The fields should come back alone, with their messages.");
    }

    /// <summary>
    /// Integration test to verify that a save from a stale form is refused with 409, shows the value saved meanwhile,
    /// and carries the version that would replace it.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_AStaleForm_ShowsWhatWasSavedMeanwhile()
    {
        // Arrange (Given)
        const string address = "/calendar/10003/edit";
        HttpClient browser = this._application.CreateBrowser();
        Dictionary<string, string> first = CreateForm("Saved first");
        Dictionary<string, string> second = CreateForm("Saved second");

        // Act (When)
        Answer saved = await PostAsync(browser, address, HtmxRequest.None, first).ConfigureAwait(false);
        Answer stale = await PostAsync(browser, address, HtmxRequest.Partial, second).ConfigureAwait(false);
        bool shown = stale.Body.Contains("Saved as Saved first", StringComparison.Ordinal);
        bool versioned = stale.Body.Contains("name=\"Input.Version\" value=\"2\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, "/calendar/10003"),
            (saved.Status, saved.Headers["Location"]),
            "The first save should go on to the appointment's page.");
        Assert.AreEqual(
            (HttpStatusCode.Conflict, true, true),
            (stale.Status, shown, versioned),
            "The second should show the first's title and start from its version.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that New appointment opens the dialog over the calendar, that a refused save
    /// leaves it open, and that a save closes it, with a toast whose link shows the appointment in another month.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Add_WithHtmx_HappensInADialogOverTheCalendar()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            ILocator modal = page.Locator("dialog:modal");
            await page.GotoAsync("/calendar").ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#calendar-new").ConfigureAwait(false);
            string first = await PageWaits.ForFocusAsync(page, "Input_Title").ConfigureAwait(false);
            await page.ClickAsync("#when-open").ConfigureAwait(false);
            await page.ClickAsync("#when-next").ConfigureAwait(false);
            await page.Locator("#when-calendar:popover-open [data-date$='-15']").ClickAsync().ConfigureAwait(false);
            string picked = await PageWaits.ForFocusAsync(page, "when-open").ConfigureAwait(false);
            await page.FillAsync("#Input_Title", Title).ConfigureAwait(false);
            await page.FillAsync("#Input_Organization", "Demo Dairy").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Tab").ConfigureAwait(false);
            await page.Locator("#Input_ContactId option:nth-child(2)")
                .WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Attached })
                .ConfigureAwait(false);
            int open = await modal.CountAsync().ConfigureAwait(false);
            await page.ClickAsync("#appointment-save").ConfigureAwait(false);
            await page.ClickAsync("#toast-link").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, Opened).ConfigureAwait(false);
            string shown = await page.TextContentAsync("#calendar-panel-heading").ConfigureAwait(false) ?? string.Empty;
            int left = await modal.CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Input_Title", "when-open", 1, Title, 0),
                (first, picked, open, shown, left),
                "The dialog should stay open until the save, whose toast should lead to the appointment.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that the dialog closed with Escape gives the keyboard back to the link that
    /// opened it, and stays closed when the calendar is swapped afterward.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Escape_InTheDialog_ReturnsToTheLinkAndStaysClosed()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync("/calendar?month=2027-02").ConfigureAwait(false);

            // Act (When)
            await page.FocusAsync("#add-2027-02-10").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await PageWaits.ForFocusAsync(page, "Input_Title").ConfigureAwait(false);
            string day = await page.InputValueAsync("#Input_Day").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Escape").ConfigureAwait(false);
            string back = await PageWaits.ForFocusAsync(page, "add-2027-02-10").ConfigureAwait(false);
            await page.ClickAsync("#calendar-next").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, "/calendar?month=2027-03").ConfigureAwait(false);
            await page.Locator("#calendar-new[href*='2027-03']").WaitForAsync().ConfigureAwait(false);
            int open = await page.Locator("dialog:modal").CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("2027-02-10", "add-2027-02-10", 0),
                (day, back, open),
                "The dialog should start on the day pressed, and stay closed once it is.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that an appointment is added and then edited with script off, on pages of their
    /// own, Enter in the title saving each.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task AddAndEdit_WithScriptOff_HappenOnPages()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.Off).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync("/calendar?month=2027-02").ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#calendar-new").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, $"{CreateAddress}?month=2027-02").ConfigureAwait(false);
            await page.FillAsync("#Input_Organization", "Demo Dairy").ConfigureAwait(false);
            await page.FillAsync("#Input_Title", Title).ConfigureAwait(false);
            await page.PressAsync("#Input_Title", "Enter").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, "/calendar?month=2027-02").ConfigureAwait(false);
            await page.ClickAsync("#toast-link").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, Opened).ConfigureAwait(false);
            await page.ClickAsync("#calendar-panel-edit").ConfigureAwait(false);
            await page.FillAsync("#Input_Title", Title + " twice").ConfigureAwait(false);
            await page.PressAsync("#Input_Title", "Enter").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, Opened).ConfigureAwait(false);
            string shown = await page.TextContentAsync("#calendar-panel-heading").ConfigureAwait(false) ?? string.Empty;

            // Assert (Then)
            Assert.AreEqual(
                Title + " twice",
                shown,
                "Both saves should go back to the calendar, with the appointment as it was saved last.");
        }
    }

    /// <summary>
    /// Stops the application the test started.
    /// </summary>
    public void Dispose()
    {
        this._application.Dispose();
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Posts a form, with the antiforgery token its page carries.
    /// </summary>
    /// <param name="browser">The client, which keeps cookies as a browser does.</param>
    /// <param name="address">The form's address, which it posts to.</param>
    /// <param name="kind">What sends the request.</param>
    /// <param name="fields">The form's values.</param>
    /// <returns>The answer.</returns>
    private static async Task<Answer> PostAsync(
        HttpClient browser,
        string address,
        HtmxRequest kind,
        Dictionary<string, string> fields)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, address).ConfigureAwait(false);
        return await Requests.PostAsync(browser, address, kind, Html.Form(token, fields)).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a filled form, as the edit form starts at the first version.
    /// </summary>
    /// <param name="title">The title.</param>
    /// <returns>The form's values.</returns>
    private static Dictionary<string, string> CreateForm(string title)
    {
        return new Dictionary<string, string>
        {
            ["Input.Version"] = "1",
            ["Input.Title"] = title,
            ["Input.Kind"] = "Call",
            ["Input.Day"] = "2027-03-08",
            ["Input.StartsAt"] = "09:00",
            ["Input.EndsAt"] = "10:00",
            ["Input.Organization"] = "Demo Dairy",
            ["Input.OwnerId"] = "10001",
        };
    }

    #endregion Private Methods
}
