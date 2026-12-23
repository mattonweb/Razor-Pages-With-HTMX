namespace HTMX.Test.Integration.Application.Web.Pages.Components.AppShell;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Visitors' room, at /components/app-shell/room, and the App shell page that asks
/// for it, run through the whole application: a visitor with a pass gets the room, and a visitor without one goes to
/// the access-denied page by a redirect or, for HTMX, by HX-Redirect, and comes back to the page the visitor was on.
/// </summary>
[TestClass]
public sealed class RoomTests : IDisposable
{
    #region Private Fields

    // The App shell page, the room's own page, and the visitor's sign-in page.
    private const string ShellPage = "/components/app-shell";
    private const string Address = "/components/app-shell/room";
    private const string SignInPage = "/components/visitor-sign-in";

    // The sign-in page coming back to the App shell page, and to the room's own.
    private const string SignInForShell = "/components/visitor-sign-in?ReturnUrl=%2Fcomponents%2Fapp-shell";
    private const string SignInForRoom = "/components/visitor-sign-in?ReturnUrl=%2Fcomponents%2Fapp-shell%2Froom";

    // The access-denied page coming back to the App shell page, and to the room's own.
    private const string DeniedForShell = "/components/visitor-access-denied?ReturnUrl=%2Fcomponents%2Fapp-shell";
    private const string DeniedForRoom = "/components/visitor-access-denied?ReturnUrl=%2Fcomponents%2Fapp-shell%2Froom";

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the browser on its own, with no visitor's sign-in, is redirected to the sign-in
    /// page, which will come back to the room: the policy names the visitor's sign-in, whose challenge it is.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_NoVisitor_RedirectsToSignIn()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer answer = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            HttpStatusCode.Redirect,
            answer.Status,
            "The browser should be redirected.");
        Assert.EndsWith(
            SignInForRoom,
            answer.Headers["Location"],
            "The redirect should go to the sign-in page, which comes back to the room.");
    }

    /// <summary>
    /// Integration test to verify that a visitor signed in with a pass, by the button that posts it, gets the room
    /// alone with HTMX, and on its own page without it.
    /// </summary>
    /// <param name="kind">What sends the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="wholePage">Whether the answer should be a whole page.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), false, DisplayName = "With HTMX")]
    [DataRow(nameof(HtmxRequest.None), true, DisplayName = "Without HTMX")]
    public async Task Get_VisitorWithAPass_ShowsTheRoom(string kind, bool wholePage)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        await SignInAsync(browser, pass: true).ConfigureAwait(false);

        // Act (When)
        Answer room = await Requests.GetAsync(browser, Address, Enum.Parse<HtmxRequest>(kind)).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, wholePage, "HX-Request-Type"),
            (room.Status, Html.IsWholePage(room.Body), room.Headers["Vary"]),
            "A visitor with a pass should get the room, varying by HX-Request-Type.");
        Assert.Contains(
            "In the room with a pass",
            room.Body,
            "The answer should draw the room.");
    }

    /// <summary>
    /// Integration test to verify that the App shell page, open to anyone, draws the room before it has been entered:
    /// its link asks the room's own address, and no time is shown.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_ShellPageWithNoVisitor_DrawsTheRoomNotEntered()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, ShellPage, HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            HttpStatusCode.OK,
            page.Status,
            "Anyone should see the App shell page.");
        Assert.Contains(
            "hx-get=\"/components/app-shell/room\" hx-target=\"#visitors-room\" "
            + "hx-swap=\"outerHTML\">Enter the room</a>",
            page.Body,
            "The page should draw the link into the room.");
        Assert.DoesNotContain(
            "In the room with a pass",
            page.Body,
            "The page should not draw the room as entered.");
    }

    /// <summary>
    /// Integration test to verify that the browser on its own, whose visitor has no pass, is redirected to the
    /// access-denied page, which comes back to the room.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_VisitorWithoutAPassWithoutHtmx_RedirectsToAccessDenied()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        await SignInAsync(browser, pass: false).ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            HttpStatusCode.Redirect,
            answer.Status,
            "The browser should be redirected.");
        Assert.EndsWith(
            DeniedForRoom,
            answer.Headers["Location"],
            "The redirect should go to the access-denied page, which comes back to the room.");
    }

    /// <summary>
    /// Integration test to verify that the App shell page asking for the room with HTMX, whose visitor has no pass,
    /// gets 204 and HX-Redirect naming the access-denied page, which comes back to the App shell page, the one
    /// HX-Current-URL names, and no redirect, which <c>fetch</c> would follow and HTMX draw inside the room.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_VisitorWithoutAPassByHtmx_AsksForTheAccessDeniedPage()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        await SignInAsync(browser, pass: false).ConfigureAwait(false);
        Dictionary<string, string> current = new Dictionary<string, string>
        {
            ["HX-Current-URL"] = "http://localhost" + ShellPage,
        };

        // Act (When)
        Answer answer = await Requests.GetAsync(browser, Address, HtmxRequest.Partial, current).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.NoContent, DeniedForShell, false),
            (answer.Status, answer.Headers["HX-Redirect"], answer.Headers.ContainsKey("Location")),
            "HTMX should be asked to load the access-denied page, not redirected.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Enter the room on the App shell page, pressed by a visitor with no pass,
    /// loads the access-denied page in the window rather than inside the room, so that there is one shell: with HTMX,
    /// by HX-Redirect and coming back to the App shell page, and with script off, by the redirect and coming back to
    /// the room's own page. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <param name="denied">The address the access-denied page should have.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DeniedForShell, DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DeniedForRoom, DisplayName = "With script off")]
    public async Task Press_EnterWithoutAPass_LoadsTheAccessDeniedPage(string scripting, string denied)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(SignInForShell).ConfigureAwait(false);
            await PressAsync(page, "Sign in").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, ShellPage).ConfigureAwait(false);

            // Act (When)
            await page.Locator("#visitors-room-enter").ClickAsync().ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, denied).ConfigureAwait(false);
            string? heading = await page.Locator("h1").TextContentAsync().ConfigureAwait(false);
            int shells = await page.Locator("main").CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Access denied", 1),
                (heading?.Trim(), shells),
                "The access-denied page should be the whole page, not drawn inside the room.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a visitor refused the room can sign in again with a pass from the
    /// access-denied page and come back to the App shell page, where the link then draws the room and keeps the
    /// keyboard. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Press_SignInAgainWithAPass_ComesBackAndEntersTheRoom()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            PageGetByRoleOptions signInAgain = new PageGetByRoleOptions { Name = "Sign in again", Exact = true };
            await page.GotoAsync(DeniedForShell).ConfigureAwait(false);

            // Act (When)
            await page.GetByRole(AriaRole.Link, signInAgain).ClickAsync().ConfigureAwait(false);
            await PressAsync(page, "Sign in with a pass").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, ShellPage).ConfigureAwait(false);
            await page.Locator("#visitors-room-enter").ClickAsync().ConfigureAwait(false);
            await page.GetByText("The server's time in the room is").WaitForAsync().ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "visitors-room-enter").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("visitors-room-enter", ShellPage),
                (focused, new Uri(page.Url).PathAndQuery),
                "The room should be drawn in the App shell page, its link keeping the keyboard.");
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
    /// Signs a visitor in through the sign-in page's form, with a pass by the button that posts one, or without.
    /// </summary>
    /// <param name="browser">The client, which keeps the sign-in's cookie as a browser does.</param>
    /// <param name="pass">Whether the visitor signs in with a pass.</param>
    /// <returns>A task that completes when the visitor is signed in.</returns>
    private static async Task SignInAsync(HttpClient browser, bool pass)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, SignInPage).ConfigureAwait(false);
        KeyValuePair<string, string>[] button = pass ? [new KeyValuePair<string, string>("Pass", "true")] : [];
        await Requests.PostAsync(browser, SignInPage, HtmxRequest.None, Html.Form(token, button)).ConfigureAwait(false);
    }

    /// <summary>
    /// Presses a page's button by its exact name.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="name">The button's name.</param>
    /// <returns>A task that completes when the button has been pressed.</returns>
    private static Task PressAsync(IPage page, string name)
    {
        PageGetByRoleOptions exactly = new PageGetByRoleOptions { Name = name, Exact = true };
        return page.GetByRole(AriaRole.Button, exactly).ClickAsync();
    }

    #endregion Private Methods
}
