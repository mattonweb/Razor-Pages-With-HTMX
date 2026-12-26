namespace HTMX.Test.Integration.Application.Web.Pages.Components.NumberField;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Number field page, at /components/number-field, run through the whole
/// application: every part drawn by its tag helper, which sits in the page's own folder; and, in Edge, a number stepped
/// by its buttons and priced by the server.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/number-field";

    // An element that still carries the number-field attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+number-field[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole with every part drawn, its heading focused only when a
    /// boosted link loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public async Task Get_ThePage_DrawsEveryPart(string kind, bool focused)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, Enum.Parse<HtmxRequest>(kind)).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, focused, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, with every part drawn.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that the minus button takes a step, that the server prices the seats, and that
    /// at the least the button says it is disabled and keeps the keyboard. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Press_DownToTheLeast_PricesTheSeatsAndKeepsTheFocus()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            ILocator less = page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "One seat fewer" });
            await less.ClickAsync().ConfigureAwait(false);
            await page.Locator("#seats-answer", new PageLocatorOptions { HasText = "$45" }).WaitForAsync()
                .ConfigureAwait(false);
            string? disabled = await less.GetAttributeAsync("aria-disabled").ConfigureAwait(false);
            string seats = await page.InputValueAsync("#seats").ConfigureAwait(false);
            bool focused = await less.EvaluateAsync<bool>("button => button === document.activeElement")
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("1", "true", true),
                (seats, disabled, focused),
                "One press from two should reach the least, its button disabled in place with the keyboard on it.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that with no script the buttons, which could do nothing, are not shown.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Get_WithScriptOff_ShowsNoButtons()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.Off).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            int shown = await page.Locator("#seats-field button:visible").CountAsync().ConfigureAwait(false);
            bool apply = await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Apply" })
                .IsVisibleAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (0, true),
                (shown, apply),
                "Without script the step buttons should be gone, and Apply be there.");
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
