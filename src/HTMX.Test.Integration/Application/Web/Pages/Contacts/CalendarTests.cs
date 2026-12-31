namespace HTMX.Test.Integration.Application.Web.Pages.Contacts;

using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests and browser tests for the Calendar tab of a contact's page: whose appointments it shows,
/// and that everything opened from it comes back to it, with HTMX and without script.
/// </summary>
/// <remarks>
/// The seed puts appointments 10001, with Ainsley Archetype (10001), and 10003, with someone else at the same
/// organization, on the day the application starts. Bellamy Benchmark (10002) works for Mockup Media, which is
/// archived, and appointment 10006 is with them.
/// </remarks>
[TestClass]
public sealed class CalendarTests : IDisposable
{
    #region Private Fields

    private const string Address = "/contacts/10001/calendar";

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the tab shows its contact's appointments and not their colleagues', without the
    /// organization filter, and that HTMX gets the tab's content alone.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_TheTab_ShowsOnlyItsContactsAppointments()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        Answer part = await Requests.GetAsync(browser, Address, HtmxRequest.Partial).ConfigureAwait(false);
        bool theirs = page.Body.Contains("id=\"appointment-10001\"", StringComparison.Ordinal);
        bool others = page.Body.Contains("id=\"appointment-10003\"", StringComparison.Ordinal);
        bool filter = page.Body.Contains("id=\"calendar-organization\"", StringComparison.Ordinal);
        bool header = part.Body.Contains("id=\"status-action\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, true, false, false),
            (page.Status, Html.IsWholePage(page.Body), theirs, others, filter),
            "The tab should show only its contact's appointments, with no filter for the organization.");
        Assert.AreEqual(
            (HttpStatusCode.OK, false, true),
            (part.Status, Html.IsWholePage(part.Body), header),
            "HTMX should get the tab's content, header and all, whose forms keep the address.");
    }

    /// <summary>
    /// Integration test to verify that the tab of a contact whose organization is archived offers no new appointment,
    /// and still offers what can be done with one they have.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_AnArchivedOrganizationsContact_AddsNothing()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer closed = await Requests
            .GetAsync(browser, "/contacts/10002/calendar?appointment=10006", HtmxRequest.None)
            .ConfigureAwait(false);
        Answer open = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        bool moves = closed.Body.Contains("id=\"calendar-panel-move\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (false, true, true),
            (Adds(closed.Body), moves, Adds(open.Body)),
            "Only a contact of an active organization should take new appointments, and either should let one be moved.");
    }

    /// <summary>
    /// Integration test to verify that the Calendar tab of an identifier that names no contact says so, with 404.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_NoSuchContact_AnswersNotFound()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, "/contacts/99999/calendar", HtmxRequest.None)
            .ConfigureAwait(false);
        bool saysSo = page.Body.Contains("Contact not found", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.NotFound, true),
            (page.Status, saysSo),
            "The page should say that there is no such contact.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that an appointment added from the tab starts with the contact and their
    /// organization, and that adding it, following the toast's link, deleting it and Undo all stay on the tab, with HTMX
    /// and with script off.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task AddDeleteAndUndo_FromTheTab_ComeBackToIt(string scripting)
    {
        // Arrange (Given)
        const string month = Address + "?month=2027-03";
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(month).ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#calendar-new").ConfigureAwait(false);
            string organization = await page.InputValueAsync("#Input_Organization").ConfigureAwait(false);
            string contact = await page.InputValueAsync("#Input_ContactId").ConfigureAwait(false);
            await page.FillAsync("#Input_Title", "Count the archetypes").ConfigureAwait(false);
            await page.PressAsync("#Input_Title", "Enter").ConfigureAwait(false);
            await page.Locator("#toast-link").WaitForAsync().ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, month).ConfigureAwait(false);
            await page.ClickAsync("#toast-link").ConfigureAwait(false);
            string title = await page.InnerTextAsync("#calendar-panel-heading").ConfigureAwait(false);
            await page.ClickAsync("#calendar-panel-delete").ConfigureAwait(false);
            await page.Locator("#toast-undo").WaitForAsync().ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, month).ConfigureAwait(false);
            await page.ClickAsync("#toast-undo").ConfigureAwait(false);
            await page.Locator("#toast-link").WaitForAsync().ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, month).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Placeholder Logistics", "10001", "Count the archetypes"),
                (organization, contact, title),
                "The form should start with the contact, and the tab show what was added.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that archiving the contact takes New appointment away, that opening an
    /// appointment then puts the keyboard on the panel's close link, though the tab's delete dialog asks for it too, and
    /// that Escape gives it back to the line.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task OpenALine_OnceTheContactIsArchived_FocusesThePanel()
    {
        // Arrange (Given)
        const string line = "appointment-10001";
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.ClickAsync("#status-action").ConfigureAwait(false);
            await page.Locator("#toast-undo").WaitForAsync().ConfigureAwait(false);
            int adds = await page.Locator("#calendar-new").CountAsync().ConfigureAwait(false);
            await page.FocusAsync("#" + line).ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            string opened = await PageWaits.ForFocusAsync(page, "calendar-panel-close").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Escape").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, Address).ConfigureAwait(false);
            string closed = await PageWaits.ForFocusAsync(page, line).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (0, "calendar-panel-close", line),
                (adds, opened, closed),
                "The panel should take the keyboard as it opens, and give it back as it closes.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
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
    /// Says whether a tab offers a new appointment, on the card or on any of its days.
    /// </summary>
    /// <param name="body">The page.</param>
    /// <returns><see langword="true"/> when it offers either.</returns>
    private static bool Adds(string body)
    {
        return body.Contains("id=\"calendar-new\"", StringComparison.Ordinal)
            || body.Contains("id=\"add-", StringComparison.Ordinal);
    }

    #endregion Private Methods
}
