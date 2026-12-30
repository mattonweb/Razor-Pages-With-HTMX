namespace HTMX.Test.Integration.Application.Web.Pages.Organizations;

using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests and browser tests for the Calendar tab of an organization's page: whose appointments it
/// shows, and that everything opened from it comes back to it, with HTMX and without script.
/// </summary>
/// <remarks>
/// The seed puts appointments 10001 and 10003, with Placeholder Logistics (10003), and 10002, with Demo Dairy, on the
/// day the application starts. Mockup Media (10009) is archived, and appointment 10006 is with it.
/// </remarks>
[TestClass]
public sealed class CalendarTests : IDisposable
{
    #region Private Fields

    private const string Address = "/organizations/10003/calendar";
    private const string ArchivedAddress = "/organizations/10009/calendar";

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the tab shows its organization's appointments and no one else's, without the
    /// organization filter, and that HTMX gets the tab's content alone.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_TheTab_ShowsOnlyItsOrganizationsAppointments()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        Answer part = await Requests.GetAsync(browser, Address, HtmxRequest.Partial).ConfigureAwait(false);
        bool theirs = page.Body.Contains("id=\"appointment-10001\"", StringComparison.Ordinal);
        bool others = page.Body.Contains("id=\"appointment-10002\"", StringComparison.Ordinal);
        bool filter = page.Body.Contains("id=\"calendar-organization\"", StringComparison.Ordinal);
        bool header = part.Body.Contains("id=\"status-action\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, true, false, false),
            (page.Status, Html.IsWholePage(page.Body), theirs, others, filter),
            "The tab should show only its organization's appointments, with no filter for the organization.");
        Assert.AreEqual(
            (HttpStatusCode.OK, false, true),
            (part.Status, Html.IsWholePage(part.Body), header),
            "HTMX should get the tab's content, header and all, whose forms keep the address.");
    }

    /// <summary>
    /// Integration test to verify that an archived organization's tab offers no new appointment, and still offers what
    /// can be done with one it has.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_AnArchivedOrganizationsTab_AddsNothing()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer archived = await Requests
            .GetAsync(browser, $"{ArchivedAddress}?appointment=10006", HtmxRequest.None)
            .ConfigureAwait(false);
        Answer active = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        bool moves = archived.Body.Contains("id=\"calendar-panel-move\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (false, true, true),
            (Adds(archived.Body), moves, Adds(active.Body)),
            "Only an active organization should take new appointments, and either should let one be moved.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that an appointment added from the tab starts with the tab's organization, and
    /// that adding it, following the toast's link, deleting it and Undo all stay on the tab, with HTMX and with script
    /// off.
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
            await page.FillAsync("#Input_Title", "Count the placeholders").ConfigureAwait(false);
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
                ("Placeholder Logistics", "Count the placeholders"),
                (organization, title),
                "The form should start with the tab's organization, and the tab show what was added.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Next month leaves the keyboard on its link, and that archiving the
    /// organization afterwards keeps the month and takes New appointment away.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Archive_AfterNextMonth_KeepsTheMonth()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync($"{Address}?month=2027-02").ConfigureAwait(false);
            await page.FocusAsync("#calendar-next").ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, $"{Address}?month=2027-03").ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "calendar-next").ConfigureAwait(false);
            await page.ClickAsync("#status-action").ConfigureAwait(false);
            await page.Locator("#toast-undo").WaitForAsync().ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, $"{Address}?month=2027-03").ConfigureAwait(false);
            string month = await page.InnerTextAsync("#calendar-month").ConfigureAwait(false);
            int adds = await page.Locator("#calendar-new").CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("calendar-next", "March 2027", 0),
                (focused, month, adds),
                "The month should stay, and an archived organization take no new appointments.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that opening an appointment on an archived organization's tab puts the keyboard
    /// on the panel's close link, though the tab's delete dialog asks for it too, and that Escape gives it back to the
    /// line.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task OpenALine_OnAnArchivedOrganizationsTab_FocusesThePanel()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(ArchivedAddress).ConfigureAwait(false);
            string line = await page.Locator("a[id^=appointment-]:visible").First.GetAttributeAsync("id")
                .ConfigureAwait(false) ?? string.Empty;
            await page.FocusAsync("#" + line).ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            string opened = await PageWaits.ForFocusAsync(page, "calendar-panel-close").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Escape").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, ArchivedAddress).ConfigureAwait(false);
            string closed = await PageWaits.ForFocusAsync(page, line).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("calendar-panel-close", line),
                (opened, closed),
                "The panel should take the keyboard as it opens, and give it back as it closes.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify that another month, swapped in with the whole tab, leaves the window where it was, though
    /// the browser would rather follow the old month down the page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Month_ChangedInAShortWindow_LeavesTheWindowWhereItWas()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.SetViewportSizeAsync(1280, 400).ConfigureAwait(false);
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator month = page.Locator("#main a[href*='month=']").First;
            string address = await month.GetAttributeAsync("href").ConfigureAwait(false) ?? string.Empty;
            await month.ScrollIntoViewIfNeededAsync().ConfigureAwait(false);
            await month.FocusAsync().ConfigureAwait(false);
            double before = await page.EvaluateAsync<double>("() => window.scrollY").ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, address).ConfigureAwait(false);
            await page.EvaluateAsync("() => new Promise(done => requestAnimationFrame(() => requestAnimationFrame(done)))")
                .ConfigureAwait(false);
            double after = await page.EvaluateAsync<double>("() => window.scrollY").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                before,
                after,
                "The window should stay where it was.");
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
    /// Says whether a tab offers a new appointment, on the card and on each of its days.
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
