namespace HTMX.Test.Integration.Application.Web.Pages.Components.PasswordField;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Password field page, at /components/password-field, run through the whole
/// application: every part drawn by its tag helper, which sits in the page's own folder; and, in Edge, a password
/// shown, its strength said as it is typed, and one refused kept in its input.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/password-field";

    // An element that still carries the password-field attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+password-field[=\\s/>]",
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
    /// Browser test to verify, in Edge, that the strength follows what is typed, that Show shows the password and keeps
    /// the keyboard, and that one that passes is hidden and gone from the form, and never in the address. The console
    /// reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Type_ANewPassword_SaysItsStrengthAndHidesItAsItIsSent()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.FillAsync("#Input_Password", "tall blue hats sing").ConfigureAwait(false);
            await page.Locator("#password-level", new PageLocatorOptions { HasText = "Strong" }).WaitForAsync()
                .ConfigureAwait(false);
            ILocator show = page.Locator("#password-form [data-action='show-password']");
            await show.ClickAsync().ConfigureAwait(false);
            string? shown = await page.GetAttributeAsync("#Input_Password", "type").ConfigureAwait(false);
            string? pressed = await show.GetAttributeAsync("aria-pressed").ConfigureAwait(false);
            await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Set password" }).ClickAsync()
                .ConfigureAwait(false);
            await edge.Toast.WaitForAsync().ConfigureAwait(false);
            string? hidden = await page.GetAttributeAsync("#Input_Password", "type").ConfigureAwait(false);
            string left = await page.InputValueAsync("#Input_Password").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("text", "true", "password", string.Empty),
                (shown, pressed, hidden, left),
                "The password should show on demand, and be hidden and gone once it was sent.");
            Assert.EndsWith(
                Address,
                page.Url,
                "The password should never be in the address.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a weak password is refused with its message, and stays in its input with
    /// the keyboard on it.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Send_AWeakPassword_KeepsItToBeMended()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.FillAsync("#Input_Password", "abc").ConfigureAwait(false);
            await page.PressAsync("#Input_Password", "Enter").ConfigureAwait(false);
            await page.Locator("#Input_Password[aria-invalid=true]").WaitForAsync().ConfigureAwait(false);
            string kept = await page.InputValueAsync("#Input_Password").ConfigureAwait(false);
            string message = await page.InnerTextAsync("#Input_Password-error").ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "Input_Password").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("abc", "Choose a password that meets the first three rules.", "Input_Password"),
                (kept, message, focused),
                "The password refused should stay, with its message and the keyboard.");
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
