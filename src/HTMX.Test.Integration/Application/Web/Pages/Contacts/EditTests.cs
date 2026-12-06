namespace HTMX.Test.Integration.Application.Web.Pages.Contacts;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the form that edits a contact, at /contacts/{id}/edit, run through the whole
/// application: its telephone number rows, which Add posts the form to draw again, and which a save keeps in order,
/// its organization field, which HTMX asks for, and Enter in a field, which saves rather than pressing a row's Remove.
/// Hadley Handout, contact 10007, has two numbers in the seed.
/// </summary>
[TestClass]
public sealed class EditTests : IDisposable
{
    #region Private Fields

    // Hadley Handout's edit page, which the form also posts to, its Add, and the page a save leads to.
    private const string EditAddress = "/contacts/10007/edit";
    private const string AddAddress = "/contacts/10007/edit?handler=AddPhoneNumber";
    private const string DetailsAddress = "/contacts/10007";

    // The form's first submit button, which Enter in a field presses: hidden, and doing what Save changes does.
    private const string HiddenDefaultButton = "<button type=\"submit\" hidden>";

    // A job title the seed gives no one, which a save writes.
    private const string JobTitle = "Placeholder Planner";

    // The organization field, as HTMX asks for it with Mockup Media, organization 10009, which the seed archived.
    private const string ArchivedFieldAddress = "/contacts/10007/edit?handler=OrganizationField&organization=10009";

    // The name every row's field has.
    private const string RowName = "name=\"Input.PhoneNumbers\"";

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that Add, posted with the form's two rows, answers HTMX with the telephone number
    /// field alone, holding three rows, the new one taking the keyboard; and the browser on its own with the page.
    /// </summary>
    /// <param name="kind">What sends the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="wholePage">Whether the answer should be the whole page.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), false, DisplayName = "With HTMX")]
    [DataRow(nameof(HtmxRequest.None), true, DisplayName = "Without HTMX")]
    public async Task PostAddPhoneNumber_TwoRows_AnswersThreeRows(string kind, bool wholePage)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, EditAddress).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(token, Rows("+1 555-0188", "+1 555-0189"));

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, AddAddress, Enum.Parse<HtmxRequest>(kind), form)
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, wholePage, 3),
            (answer.Status, Html.IsWholePage(answer.Body), answer.Body.Split(RowName).Length - 1),
            "The answer should be the field or the page, with a third row.");
        Assert.Contains(
            "autofocus",
            answer.Body,
            "The new row should take the keyboard.");
    }

    /// <summary>
    /// Integration test to verify that a save HTMX sends with the numbers in a new order answers 204 and the contact's
    /// page, and that the page then lists them in that order, read back from the database.
    /// </summary>
    [TestMethod]
    public async Task Post_NumbersReorderedByHtmx_SavesThemInOrder()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, EditAddress).ConfigureAwait(false);
        List<KeyValuePair<string, string>> fields =
        [
            Field("Input.Version", "1"),
            Field("Input.Name", "Hadley Handout"),
            Field("Input.OrganizationId", "10001"),
            .. Rows("+1 555-0189", "+1 555-0188"),
        ];

        // Act (When)
        Answer saved = await Requests.PostAsync(browser, EditAddress, HtmxRequest.Partial, Html.Form(token, fields))
            .ConfigureAwait(false);
        Answer page = await Requests.GetAsync(browser, "/contacts/10007", HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.NoContent, "/contacts/10007"),
            (saved.Status, saved.Headers["HX-Location"]),
            "The save should go to the contact's page.");

        // Razor writes + as &#x2B;, so the page is searched for the numbers' digits.
        int first = page.Body.IndexOf("555-0189", StringComparison.Ordinal);
        int second = page.Body.IndexOf("555-0188", StringComparison.Ordinal);
        Assert.IsTrue(
            first >= 0 && first < second,
            "The contact's page should list the numbers in their new order.");
    }

    /// <summary>
    /// Integration test to verify that the organization field HTMX asks for, with an organization archived since it
    /// was chosen, is the field alone, the organization's muted link in its box and the Archived chip 8px after it,
    /// by the box's own gap.
    /// </summary>
    [TestMethod]
    public async Task GetOrganizationField_ArchivedOrganization_SpacesTheChipByTheBoxsGap()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer field = await Requests.GetAsync(browser, ArchivedFieldAddress, HtmxRequest.Partial)
            .ConfigureAwait(false);
        string chipped = string.Join("|", Html.ArchivedLinksWithTheirChip(field.Body));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, "/organizations/10009"),
            (field.Status, Html.IsWholePage(field.Body), chipped),
            "HTMX should get the field alone, Mockup Media's link followed 8px later by the Archived chip.");
    }

    /// <summary>
    /// Integration test to verify that the edit form's first submit button, the one Enter in a field presses, is the
    /// hidden button that saves, ahead of the telephone numbers' Remove and Add.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_TheEditForm_StartsWithAHiddenButtonThatSaves()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, EditAddress, HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, HiddenDefaultButton),
            (page.Status, Html.DefaultButton(page.Body, EditAddress)),
            "The form's first submit button should be the hidden one.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Enter in a field saves the contact rather than pressing the first of the
    /// two telephone numbers' Remove buttons: the contact's page follows, with the job title just written and both
    /// numbers, with HTMX, without it, and with script off. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.WithoutHtmx), DisplayName = "Without HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Press_EnterInAField_SavesTheContact(string scripting)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(EditAddress).ConfigureAwait(false);
            ILocator jobTitle = page.Locator("#Input_JobTitle");
            await jobTitle.FillAsync(JobTitle).ConfigureAwait(false);

            // Act (When)
            await jobTitle.PressAsync("Enter").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, DetailsAddress).ConfigureAwait(false);
            await page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = "Hadley Handout", Exact = true })
                .WaitForAsync()
                .ConfigureAwait(false);
            string details = await page.Locator("main").InnerTextAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (true, true, true),
                (Shows(details, JobTitle), Shows(details, "555-0188"), Shows(details, "555-0189")),
                "Enter should save the contact, whose page shows the new job title and both numbers.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that while the save Enter sent is held back, every submit button in the form
    /// is disabled, the hidden one included, and Save changes alone says it is busy, so that Enter pressed again sends
    /// nothing: the browser posts the form once.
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
            await page.GotoAsync(EditAddress).ConfigureAwait(false);

            // The organization field HTMX loads as the page opens has come, so that its request is not running too.
            await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Change organization" })
                .WaitForAsync()
                .ConfigureAwait(false);
            HeldForm expected = new HeldForm { Posts = 1, SubmitButtons = 5, Disabled = 5, Busy = "contact-save" };

            // Act (When)
            HeldForm held = await HeldPosts
                .PressEnterTwiceAsync(page, EditAddress, "#contact-edit form", page.Locator("#Input_Name"))
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                expected,
                held,
                "Every submit button should be disabled and Save changes busy while the save runs, and one save sent.");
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
    /// Says whether a page's text holds some words.
    /// </summary>
    /// <param name="text">The page's text.</param>
    /// <param name="words">The words.</param>
    /// <returns><see langword="true"/> when the text holds them.</returns>
    private static bool Shows(string text, string words)
    {
        return text.Contains(words, StringComparison.Ordinal);
    }

    /// <summary>
    /// Makes one of a form's fields.
    /// </summary>
    /// <param name="name">The field's name.</param>
    /// <param name="value">Its value.</param>
    /// <returns>The field.</returns>
    private static KeyValuePair<string, string> Field(string name, string value)
    {
        return new KeyValuePair<string, string>(name, value);
    }

    /// <summary>
    /// Makes the telephone number rows' fields, which share a name, in order.
    /// </summary>
    /// <param name="numbers">The rows' numbers.</param>
    /// <returns>The fields.</returns>
    private static KeyValuePair<string, string>[] Rows(params string[] numbers)
    {
        return Array.ConvertAll(numbers, static number => Field("Input.PhoneNumbers", number));
    }

    #endregion Private Methods
}
