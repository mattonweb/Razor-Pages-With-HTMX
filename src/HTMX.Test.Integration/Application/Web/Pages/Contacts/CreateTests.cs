namespace HTMX.Test.Integration.Application.Web.Pages.Contacts;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the form that creates a contact, at /contacts/create, run through the whole
/// application: Enter in a field, which creates the contact rather than pressing the telephone numbers' Add, and the
/// organization picker, which sorts and filters without losing the organization chosen. The form
/// is opened from Demo Dairy Co., organization 10001, which it keeps in its address.
/// </summary>
[TestClass]
public sealed class CreateTests : IDisposable
{
    #region Private Fields

    // The form's address, which it also posts to, and its path, without the organization it was opened from.
    private const string CreateAddress = "/contacts/create?organization=10001";
    private const string CreatePath = "/contacts/create";

    // The form's first submit button, which Enter in a field presses: hidden, and doing what Create contact does.
    private const string HiddenDefaultButton = "<button type=\"submit\" hidden>";

    // A name the seed gives no one, for the contact the form creates.
    private const string Name = "Kit Keystroke";

    // A contact's page, the page a save that creates one leads to.
    private static readonly Regex ContactPage = new Regex(
        "/contacts/\\d+$",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the create form's first submit button, the one Enter in a field presses, is the
    /// hidden button that creates the contact, ahead of the telephone numbers' Add.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_TheCreateForm_StartsWithAHiddenButtonThatCreates()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, CreateAddress, HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, HiddenDefaultButton),
            (page.Status, Html.DefaultButton(page.Body, CreateAddress)),
            "The form's first submit button should be the hidden one.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Enter in the name creates the contact rather than pressing the telephone
    /// numbers' Add: the new contact's page follows, headed with their name, with HTMX, without it, and with script
    /// off. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.WithoutHtmx), DisplayName = "Without HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Press_EnterInTheName_CreatesTheContact(string scripting)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(CreateAddress).ConfigureAwait(false);
            ILocator name = page.Locator("#Input_Name");
            await name.FillAsync(Name).ConfigureAwait(false);

            // Act (When)
            await name.PressAsync("Enter").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, ContactPage).ConfigureAwait(false);
            int headings = await page
                .GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = Name, Exact = true, Level = 1 })
                .CountAsync()
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                1,
                headings,
                "Enter should create the contact, whose page is headed with their name.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that while the save Enter sent is held back, every submit button in the form
    /// is disabled, the hidden one included, and Create contact alone says it is busy, so that Enter pressed again
    /// sends nothing: the browser posts the form once.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Press_EnterAgainWhileTheSaveIsHeld_SendsOneSave()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(CreateAddress).ConfigureAwait(false);
            ILocator name = page.Locator("#Input_Name");
            await name.FillAsync(Name).ConfigureAwait(false);

            // The organization field HTMX loads as the page opens has come, so that its request is not running too.
            await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Change organization" })
                .WaitForAsync()
                .ConfigureAwait(false);
            HeldForm expected = new HeldForm { Posts = 1, SubmitButtons = 3, Disabled = 3, Busy = "contact-save" };

            // Act (When)
            HeldForm held = await HeldPosts
                .PressEnterTwiceAsync(page, CreatePath, "#contact-create form", name)
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                expected,
                held,
                "Every submit button should be disabled and Create contact busy while the save runs, and one sent.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that the organization picker sorts by each of its columns with the keyboard
    /// staying on the header pressed, that a filter keeps the sort, and that the organization chosen is still chosen
    /// after a sort and a filter that leave it out of the list.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Picker_SortedThenFiltered_KeepsTheSortAndTheChoice()
    {
        // Arrange (Given)
        const string Header = "organization-choices-sort-contacts";
        const string OneMatch = "#organization-choices tbody:not(:has(tr:nth-child(2)))";
        const string Chosen = "#organization-choices input[name=organization][type=radio]:checked";
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(CreateAddress).ConfigureAwait(false);
            await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Change organization" })
                .ClickAsync()
                .ConfigureAwait(false);
            ILocator filter = page.Locator("#organization-filter");
            ILocator header = page.Locator($"#{Header}");
            ILocator sorted = page.Locator($"th[aria-sort=descending]:has(#{Header})");

            // Act (When)
            // Demo Dairy, which the form's address names, is not among the first ten, so no radio is checked yet.
            await header.FocusAsync().ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await sorted.WaitForAsync().ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, Header).ConfigureAwait(false);
            await filter.FillAsync("fict").ConfigureAwait(false);
            await page.Locator(OneMatch).WaitForAsync().ConfigureAwait(false);
            int stillSorted = await sorted.CountAsync().ConfigureAwait(false);
            await page.ClickAsync("#organization-choices-sort-industry").ConfigureAwait(false);
            await page.Locator("th[aria-sort=ascending]:has(#organization-choices-sort-industry)").WaitForAsync()
                .ConfigureAwait(false);
            await filter.FillAsync("demo dairy").ConfigureAwait(false);
            await page.Locator(Chosen).WaitForAsync().ConfigureAwait(false);
            string chosen = await page.Locator(Chosen).InputValueAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (Header, 1, "10001"),
                (focused, stillSorted, chosen),
                "The keyboard should stay on the header, the filter keep the sort, and the choice be kept throughout.");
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
