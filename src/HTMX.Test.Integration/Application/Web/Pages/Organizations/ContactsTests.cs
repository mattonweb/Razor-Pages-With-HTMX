namespace HTMX.Test.Integration.Application.Web.Pages.Organizations;

using System;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests and browser tests for the Contacts tab of an organization's page: that every column
/// sorts, that a sort keeps the keyboard and the window where they are, and where the keyboard goes when an action
/// takes its row to another page.
/// </summary>
/// <remarks>
/// The seed gives Placeholder Logistics (10003) 18 contacts, two pages of them. Mockup Media (10009) is archived.
/// </remarks>
[TestClass]
public sealed class ContactsTests : IDisposable
{
    #region Private Fields

    private const string Address = "/organizations/10003/contacts";

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that each column sorts the list and its header says so, that the other headers are
    /// links too, and that an archived organization's list sorts like any other.
    /// </summary>
    /// <param name="address">The tab's address.</param>
    /// <param name="column">The sorted column, as its header's id names it.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(Address, "name", DisplayName = "By name, the default")]
    [DataRow(Address + "?sort=email", "email", DisplayName = "By email")]
    [DataRow(Address + "?sort=phone", "phone", DisplayName = "By phone")]
    [DataRow(Address + "?sort=status", "status", DisplayName = "By status")]
    [DataRow("/organizations/10009/contacts?sort=email", "email", DisplayName = "An archived organization")]
    public async Task Get_EachSort_SaysSoAndLinksEveryHeader(string address, string column)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer part = await Requests.GetAsync(browser, address, HtmxRequest.Partial).ConfigureAwait(false);
        int sorted = part.Body.IndexOf("aria-sort=\"ascending\"", StringComparison.Ordinal);
        int link = part.Body.IndexOf("id=\"contact-sort-", sorted, StringComparison.Ordinal);
        string header = part.Body[link..part.Body.IndexOf(' ', link)];
        int links = part.Body.Split("id=\"contact-sort-").Length - 1;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, $"id=\"contact-sort-{column}\"", 4),
            (part.Status, header, links),
            "The sorted column's header should say so, and every column's header be a link.");
    }

    /// <summary>
    /// Browser test to verify that a header sorts the list and turns it round with the keyboard and the window staying
    /// where they are, that Next keeps the sort, and that the links work without script.
    /// </summary>
    /// <param name="scripting">Which scripts the browser runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "Without script")]
    public async Task Email_PressedTwiceThenNext_SortsAndKeepsTheSort(string scripting)
    {
        // Arrange (Given)
        const string Header = "contact-sort-email";
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.SetViewportSizeAsync(1280, 400).ConfigureAwait(false);
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator header = page.Locator($"#{Header}");
            await header.ScrollIntoViewIfNeededAsync().ConfigureAwait(false);
            await header.FocusAsync().ConfigureAwait(false);
            double before = await page.EvaluateAsync<double>("() => window.scrollY").ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, $"{Address}?sort=email&dir=ascending").ConfigureAwait(false);
            if (mode == Scripting.On)
            {
                string focused = await PageWaits.ForFocusAsync(page, Header).ConfigureAwait(false);
                double after = await page.EvaluateAsync<double>("() => window.scrollY").ConfigureAwait(false);
                Assert.AreEqual(
                    (Header, before),
                    (focused, after),
                    "The keyboard and the window should stay where they were.");
            }

            await header.PressAsync("Enter").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, $"{Address}?sort=email&dir=descending").ConfigureAwait(false);
            await page.ClickAsync("#contact-list a[rel=next]").ConfigureAwait(false);
            await page.Locator("#contact-list a[rel=prev]").WaitForAsync().ConfigureAwait(false);
            string? sorted = await page.Locator($"th:has(#{Header})").GetAttributeAsync("aria-sort")
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                "descending",
                sorted,
                "The next page should keep the sort.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify that archiving a contact on a list sorted by status, which takes the row to the next page,
    /// puts the keyboard on the row now in its place, and that the toast still names the contact.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Archive_SortedByStatus_FocusesTheRowInItsPlace()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync($"{Address}?sort=status").ConfigureAwait(false);
            ILocator rows = page.Locator("#contact-list tbody tr");
            ILocator name = rows.First.Locator("td a").First;
            string archived = await name.InnerTextAsync().ConfigureAwait(false);
            string next = await rows.Nth(1).Locator("td a").First.InnerTextAsync().ConfigureAwait(false);

            // Act (When)
            await rows.First.Locator("button[popovertarget]").ClickAsync().ConfigureAwait(false);
            await rows.First.Locator("button[type=submit]").ClickAsync().ConfigureAwait(false);
            await page.Locator("#toasts").GetByText($"{archived} archived.").WaitForAsync().ConfigureAwait(false);
            string first = await name.InnerTextAsync().ConfigureAwait(false);
            string? focused = await page
                .EvaluateAsync<string?>("() => document.activeElement.getAttribute('aria-label')")
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (next, $"Actions for {next}"),
                (first, focused),
                "The next contact should be first, with the keyboard on their menu button.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Stops the application.
    /// </summary>
    public void Dispose()
    {
        this._application.Dispose();
    }

    #endregion Public Methods
}
