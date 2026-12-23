namespace HTMX.Test.Integration.Application.Web.Pages.Components.AppShell;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the visitor's clock, at /components/app-shell/clock, and the App shell page that asks
/// for it, run through the whole application: a request with no visitor's sign-in, as after the sign-in has expired,
/// goes to the sign-in page by a redirect or, for HTMX, by HX-Redirect, and comes back to the page the user was on.
/// </summary>
[TestClass]
public sealed class ClockTests : IDisposable
{
    #region Private Fields

    // The App shell page, the clock's own page, and the visitor's sign-in page.
    private const string ShellPage = "/components/app-shell";
    private const string Address = "/components/app-shell/clock";
    private const string SignInPage = "/components/visitor-sign-in";

    // The sign-in page as a redirect names it, coming back to the App shell page or to the clock's own.
    private const string SignInForShell = "/components/visitor-sign-in?ReturnUrl=%2Fcomponents%2Fapp-shell";
    private const string SignInForClock = "/components/visitor-sign-in?ReturnUrl=%2Fcomponents%2Fapp-shell%2Fclock";

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the browser on its own, with no visitor's sign-in, is redirected to the sign-in
    /// page, which will come back to the clock's own page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_NoSignInWithoutHtmx_RedirectsToSignIn()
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
            SignInForClock,
            answer.Headers["Location"],
            "The redirect should go to the sign-in page, which comes back to the clock.");
    }

    /// <summary>
    /// Integration test to verify that the App shell page asking for the clock with HTMX, with no visitor's sign-in,
    /// gets 204 and HX-Redirect naming the sign-in page, which comes back to the App shell page, the one HX-Current-URL
    /// names, rather than to the clock's address, and no redirect.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_NoSignInByHtmx_AsksForTheSignInPageAndBackToTheShell()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        Dictionary<string, string> current = new Dictionary<string, string>
        {
            ["HX-Current-URL"] = "http://localhost" + ShellPage,
        };

        // Act (When)
        Answer answer = await Requests.GetAsync(browser, Address, HtmxRequest.Partial, current).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.NoContent, SignInForShell, false),
            (answer.Status, answer.Headers["HX-Redirect"], answer.Headers.ContainsKey("Location")),
            "HTMX should be asked to load the sign-in page, not redirected.");
    }

    /// <summary>
    /// Integration test to verify that a signed-in visitor gets the clock alone with HTMX, and on its own page without
    /// it, saying when the sign-in ends.
    /// </summary>
    /// <param name="kind">What sends the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="wholePage">Whether the answer should be a whole page.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), false, DisplayName = "With HTMX")]
    [DataRow(nameof(HtmxRequest.None), true, DisplayName = "Without HTMX")]
    public async Task Get_SignedIn_ShowsTheClock(string kind, bool wholePage)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, SignInForClock).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(
            token,
            [new KeyValuePair<string, string>("ReturnUrl", Address)]);
        Answer signedIn = await Requests.PostAsync(browser, SignInPage, HtmxRequest.None, form).ConfigureAwait(false);

        // Act (When)
        Answer clock = await Requests.GetAsync(browser, Address, Enum.Parse<HtmxRequest>(kind)).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (Address, HttpStatusCode.OK, wholePage, "HX-Request-Type"),
            (signedIn.Headers["Location"], clock.Status, Html.IsWholePage(clock.Body), clock.Headers["Vary"]),
            "The sign-in should go back to the clock, which should then show, varying by HX-Request-Type.");
        Assert.Contains(
            "The sign-in ends at",
            clock.Body,
            "The clock should say when the sign-in ends.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Check the time on the App shell page, with no visitor's sign-in, loads the
    /// sign-in page in the window rather than inside the clock, so that there is one shell; that the sign-in comes back
    /// to the App shell page; and that the link then draws the time there and keeps the keyboard. The console reports no
    /// error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Press_CheckTheTimeWithNoSignIn_SignsInAndComesBack()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            PageGetByRoleOptions signIn = new PageGetByRoleOptions { Name = "Sign in", Exact = true };
            await page.GotoAsync(ShellPage).ConfigureAwait(false);

            // Act (When)
            await page.Locator("#visitor-clock-check").ClickAsync().ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, SignInForShell).ConfigureAwait(false);
            int shells = await page.Locator("main").CountAsync().ConfigureAwait(false);
            await page.GetByRole(AriaRole.Button, signIn).ClickAsync().ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, ShellPage).ConfigureAwait(false);
            await page.Locator("#visitor-clock-check").ClickAsync().ConfigureAwait(false);
            await page.GetByText("The sign-in ends at").WaitForAsync().ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "visitor-clock-check").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (1, "visitor-clock-check", ShellPage),
                (shells, focused, new Uri(page.Url).PathAndQuery),
                "The sign-in page should fill the window, and the time be drawn in the App shell page.");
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
