namespace HTMX.Test.Integration.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests and browser tests for moving an appointment and for deleting one with Undo, from the
/// calendar's side panel and from its own page.
/// </summary>
[TestClass]
public sealed class MoveAndDeleteTests : IDisposable
{
    #region Private Fields

    private const string DetailsAddress = "/calendar/10003";
    private const string PanelAddress = "/calendar?appointment=10003";

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that a move changes the day an appointment is on, and that the same form sent again
    /// is refused with 409, since the appointment has changed since.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_AMoveTwice_MovesItOnce()
    {
        // Arrange (Given)
        const string move = DetailsAddress + "/move";
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, move).ConfigureAwait(false);
        Dictionary<string, string> fields = new Dictionary<string, string>
        {
            ["Input.Version"] = "1",
            ["Input.Day"] = "2027-03-08",
            ["Input.StartsAt"] = "09:00",
        };

        // Act (When)
        Answer moved = await Requests.PostAsync(browser, move, HtmxRequest.None, Html.Form(token, fields))
            .ConfigureAwait(false);
        Answer page = await Requests.GetAsync(browser, DetailsAddress, HtmxRequest.None).ConfigureAwait(false);
        Answer again = await Requests.PostAsync(browser, move, HtmxRequest.Partial, Html.Form(token, fields))
            .ConfigureAwait(false);
        bool there = page.Body.Contains("Monday 8 March 2027, 09:00 to 10:00", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, true, HttpStatusCode.Conflict, false),
            (moved.Status, there, again.Status, Html.IsWholePage(again.Body)),
            "The first should move it, still an hour long, and the second be refused with the fields alone.");
    }

    /// <summary>
    /// Integration test to verify that a delete without the antiforgery token, or from a page that shows an older
    /// version, leaves the appointment where it is, and that one from the current version takes its page away.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_ADelete_TakesTheCurrentVersionAlone()
    {
        // Arrange (Given)
        const string delete = DetailsAddress + "?handler=Delete";
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, DetailsAddress).ConfigureAwait(false);
        Dictionary<string, string> stale = new Dictionary<string, string> { ["version"] = "7" };
        Dictionary<string, string> current = new Dictionary<string, string> { ["version"] = "1" };

        // Act (When)
        Answer forged = await Requests.PostAsync(browser, delete, HtmxRequest.None, current).ConfigureAwait(false);
        Answer refused = await Requests.PostAsync(browser, delete, HtmxRequest.None, Html.Form(token, stale))
            .ConfigureAwait(false);
        Answer kept = await Requests.GetAsync(browser, DetailsAddress, HtmxRequest.None).ConfigureAwait(false);
        Answer deleted = await Requests.PostAsync(browser, delete, HtmxRequest.None, Html.Form(token, current))
            .ConfigureAwait(false);
        Answer gone = await Requests.GetAsync(browser, DetailsAddress, HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.BadRequest, DetailsAddress, HttpStatusCode.OK),
            (forged.Status, refused.Headers["Location"], kept.Status),
            "Neither should delete it, and the stale one should show it again.");
        Assert.AreEqual(
            (HttpStatusCode.Redirect, HttpStatusCode.NotFound),
            (deleted.Status, gone.Status),
            "The current version should be deleted.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that an appointment is moved from the side panel, deleted there, and brought
    /// back by Undo, with HTMX and with script off.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task MoveDeleteAndUndo_FromTheSidePanel_ChangeTheCalendar(string scripting)
    {
        // Arrange (Given)
        const string moved = "/calendar?month=2027-03&appointment=10003";
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(PanelAddress).ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#calendar-panel-move").ConfigureAwait(false);
            await page.FillAsync("#Input_Day", "2027-03-08").ConfigureAwait(false);
            await page.PressAsync("#Input_StartsAt", "Enter").ConfigureAwait(false);
            await page.ClickAsync("#toast-link").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, moved).ConfigureAwait(false);
            await page.ClickAsync("#calendar-panel-delete").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, "/calendar?month=2027-03").ConfigureAwait(false);
            await page.Locator("#toast-undo").WaitForAsync().ConfigureAwait(false);
            int deleted = await page.Locator("#appointment-10003").CountAsync().ConfigureAwait(false);
            await page.ClickAsync("#toast-undo").ConfigureAwait(false);
            await page.Locator("#appointment-10003").WaitForAsync().ConfigureAwait(false);
            string address = await page.GetAttributeAsync("#toast-link", "href").ConfigureAwait(false) ?? string.Empty;

            // Assert (Then)
            Assert.AreEqual(
                (0, moved),
                (deleted, address),
                "The appointment should go from its new month and come back there.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that the toast a move leaves sits above the side panel's actions once the panel
    /// has slid in, rather than over them.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Toast_WithTheSidePanelOpen_LeavesItsActionsClear()
    {
        // Arrange (Given)
        const string clear = "() => document.getElementById('toasts').getBoundingClientRect().bottom"
            + " <= document.querySelector('[data-side-panel] footer').getBoundingClientRect().top";
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.SetViewportSizeAsync(900, 800).ConfigureAwait(false);
            await page.GotoAsync(PanelAddress).ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#calendar-panel-move").ConfigureAwait(false);
            await page.FillAsync("#Input_Day", "2027-03-08").ConfigureAwait(false);
            await page.PressAsync("#Input_StartsAt", "Enter").ConfigureAwait(false);
            await page.Locator("#toast-link").WaitForAsync().ConfigureAwait(false);
            await page.WaitForFunctionAsync(clear).ConfigureAwait(false);
            bool isClear = await page.EvaluateAsync<bool>(clear).ConfigureAwait(false);

            // Assert (Then)
            Assert.IsTrue(
                isClear,
                "The toast should be above the panel's actions.");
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
}
