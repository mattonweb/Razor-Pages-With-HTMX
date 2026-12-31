namespace HTMX.Test.Integration.Application.Web.Pages.Users;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the form that creates a user, at /users/create, run through the whole application: a
/// dialog over the list with HTMX, and a page of its own without it.
/// </summary>
[TestClass]
public sealed class CreateTests : IDisposable
{
    #region Private Fields

    private const string CreateAddress = "/users/create?sort=email";
    private const string Sorted = "/users?sort=updated&dir=descending";

    // The second page of the sorted list, whichever record it starts after.
    private static readonly Regex SecondPage = new Regex(
        "after=\\d+$",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the form's address answers the browser with a page and HTMX with a dialog, both
    /// posting to an address that keeps the list's view.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_TheForm_IsAPageOrADialog()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, CreateAddress, HtmxRequest.None).ConfigureAwait(false);
        Answer dialog = await Requests.GetAsync(browser, CreateAddress, HtmxRequest.Partial).ConfigureAwait(false);
        const string Action = $"action=\"{CreateAddress}\"";

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false),
            (page.Status, Html.IsWholePage(page.Body), page.Body.Contains("data-show-modal", StringComparison.Ordinal)),
            "The browser should get a page.");
        Assert.AreEqual(
            (HttpStatusCode.OK, false, true),
            (dialog.Status, Html.IsWholePage(dialog.Body), dialog.Body.Contains("data-show-modal", StringComparison.Ordinal)),
            "HTMX should get the dialog alone.");
        Assert.IsTrue(
            page.Body.Contains(Action, StringComparison.Ordinal) && dialog.Body.Contains(Action, StringComparison.Ordinal),
            "Both forms should keep the list's view in their address.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that New user opens a dialog over the list sorted and paged since the page
    /// loaded, that Escape gives the keyboard back to the button, that a refused save leaves the dialog open, and that a
    /// save comes back to the same view with a toast that links to the new user.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Add_WithHtmx_StaysOnTheListAsItWas()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            ILocator modal = page.Locator("dialog:modal");
            ILocator save = modal.Locator("button[type=submit]");
            await page.GotoAsync("/users").ConfigureAwait(false);
            await page.ClickAsync("#user-sort-updated").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, Sorted).ConfigureAwait(false);
            await page.ClickAsync("#user-list a[rel=next]").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, SecondPage).ConfigureAwait(false);
            string view = new Uri(page.Url).PathAndQuery;

            // Act (When)
            await page.ClickAsync("#user-new").ConfigureAwait(false);
            string first = await PageWaits.ForFocusAsync(page, "Input_Name").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Escape").ConfigureAwait(false);
            string back = await PageWaits.ForFocusAsync(page, "user-new").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await PageWaits.ForFocusAsync(page, "Input_Name").ConfigureAwait(false);
            await page.FillAsync("#Input_Name", "Zebra Sample").ConfigureAwait(false);
            await save.ClickAsync().ConfigureAwait(false);
            await modal.Locator("[aria-invalid=true]").First.WaitForAsync().ConfigureAwait(false);
            await page.FillAsync("#Input_Username", "zebra.sample").ConfigureAwait(false);
            await page.FillAsync("#Input_Email", "zebra@example.com").ConfigureAwait(false);
            await save.ClickAsync().ConfigureAwait(false);
            await page.Locator("#toast-link").WaitForAsync().ConfigureAwait(false);
            string returned = new Uri(page.Url).PathAndQuery;
            int open = await modal.CountAsync().ConfigureAwait(false);
            await page.ClickAsync("#toast-link").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, "/users/10050").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Input_Name", "user-new", view, 0),
                (first, back, returned, open),
                "The list should come back as it was, with the dialog gone.");
            string[] errors = [.. edge.ConsoleErrors.Where(static error => !error.Contains("422", StringComparison.Ordinal))];
            Assert.IsEmpty(
                errors,
                "The console should report nothing but the refused save: " + string.Join(" | ", errors));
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
