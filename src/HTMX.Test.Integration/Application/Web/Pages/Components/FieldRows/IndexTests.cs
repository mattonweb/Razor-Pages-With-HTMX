namespace HTMX.Test.Integration.Application.Web.Pages.Components.FieldRows;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Rows page, at /components/field-rows, run through the whole application: an
/// invented person's telephone numbers, a row for each, drawn by the rows' tag helper in the page's own folder, which
/// Add and Remove draw again and Save checks, keeping nothing, with HTMX and without it, and, in Edge, where the
/// keyboard goes after each and what Enter in a row presses. The same goes for the lines of its order, whose fields
/// post with their positions in their names, which model binding reads in order and Remove numbers afresh.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address, which Save posts to, and the handlers of Add and Remove.
    private const string Address = "/components/field-rows";
    private const string AddAddress = "/components/field-rows?handler=AddPhoneNumber";
    private const string RemoveAddress = "/components/field-rows?handler=RemovePhoneNumber";

    // The address the order is sent to, and its lines' Remove.
    private const string OrderAddress = "/components/field-rows?handler=Order";
    private const string RemoveLineAddress = "/components/field-rows?handler=RemoveLine";

    // The order's first submit button, which Enter in a field presses: hidden, and doing what Send the order does.
    private const string HiddenDefaultButton = "<button type=\"submit\" hidden>";

    // What the toast says once an order of two lines, of two items and three, is received.
    private const string ReceivedTwo = "Received an order of 2 lines and 5 items.";

    // What the toast says after a Save of the two numbers the form starts with.
    private const string SavedTwo = "Save would keep 2 phone numbers for Pat Example. Nothing was saved.";

    // The rows' values, a bar between each, and the aria-label of the element that has the keyboard.
    private const string RowsAndFocus =
        "() => [[...document.querySelectorAll('#sample-rows input')].map(row => row.value).join('|'),"
        + " document.activeElement.getAttribute('aria-label') ?? document.activeElement.id]";

    // Whether the keyboard is in the third row, and whether the rows are down to two with the keyboard in the first.
    // Each waits for the keyboard too, since a page loaded without HTMX can hold its rows before the browser has acted
    // on autofocus.
    private const string InTheThirdRow = "() => document.activeElement.getAttribute('aria-label') === 'Phone number 3'";
    private const string TwoRowsLeft = "() => document.querySelectorAll('#sample-rows input').length === 2"
        + " && document.activeElement.getAttribute('aria-label') === 'Phone number 1'";

    // An element that still carries the field-rows attribute, which the tag helper takes away when it draws the list.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnRows = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+field-rows[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A list the tag helper drew, by the utilities it starts with. Razor encodes the & and the > in the utilities that
    // reach the rows.
    private static readonly Regex DrawnRows = new Regex(
        "<ul class=\"m-0 grid list-none gap-2 p-0 \\[&amp;&gt;li\\]:flex ",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A row's control, with its value, which Razor leaves out for an empty row.
    private static readonly Regex Row = new Regex(
        "<input type=\"tel\" name=\"Input\\.PhoneNumbers\"(?: value=\"(?<value>[^\"]*)\")?(?<rest>[^>]*)>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The form's first submit button, which Enter in a field presses: its attributes.
    private static readonly Regex DefaultButton = new Regex(
        "<form[^>]*>\\s*<button(?<attributes>[^>]*)>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A row's Remove button, which names the row it removes.
    private static readonly Regex RemoveButton = new Regex(
        "<button[^>]*\\saria-label=\"Remove phone number \\d\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The field's fieldset, naming the field's message in its description.
    private static readonly Regex NamedByTheField = new Regex(
        "<fieldset[^>]*\\saria-describedby=\"Input_PhoneNumbers-error\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The field's message, after a number that is not a telephone number, by its id.
    private static readonly Regex FieldMessage = new Regex(
        "<span[^>]*\\sid=\"Input_PhoneNumbers-error\"[^>]*>Enter each telephone number as a number",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the rows' tag helper, found by the application in its new folder, draws both lists,
    /// the numbers' and the order's, leaving no element with the attribute, with a row for each number as kept, a
    /// Remove for each and Add; and that the form's first submit button is the hidden one that does what Save does.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheRowsWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int removes = RemoveButton.Count(page.Body);
        bool add = page.Body.Contains("Add a phone number</button>", StringComparison.Ordinal);
        string defaultButton = DefaultButton.Match(page.Body).Groups["attributes"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnRows.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (2, "555-0142|555-0143", 2, true, " type=\"submit\" hidden"),
            (DrawnRows.Count(page.Body), Rows(page.Body), removes, add, defaultButton),
            "Both lists should be drawn, one with two numbers, a Remove each, Add, and the hidden button first.");
    }

    /// <summary>
    /// Integration test to verify that the page loaded by a boosted link arrives whole, with its heading focused, so
    /// that the keyboard starts at the top of the page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByABoostedLink_AnswersTheWholePageWithItsHeadingFocused()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.Boosted).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, true),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body)),
            "A boosted link should get the whole page, its heading focused.");
    }

    /// <summary>
    /// Integration test to verify that Add answers with the rows as posted and an empty row after them, which says
    /// autofocus: HTMX gets the field alone, the browser on its own the page.
    /// </summary>
    /// <param name="kind">What sends the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="wholePage">Whether the answer should be the whole page.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), false, DisplayName = "With HTMX")]
    [DataRow(nameof(HtmxRequest.None), true, DisplayName = "Without HTMX")]
    public async Task PostAddPhoneNumber_TwoRows_AnswersAThirdRowThatTakesTheKeyboard(string kind, bool wholePage)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(token, Numbers("555-0101", "call me"));

        // Act (When)
        HtmxRequest sender = Enum.Parse<HtmxRequest>(kind);
        Answer answer = await Requests.PostAsync(browser, AddAddress, sender, form).ConfigureAwait(false);
        bool field = answer.Body.Contains("<fieldset", StringComparison.Ordinal)
            && answer.Body.Contains("id=\"sample-rows\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, wholePage, true, "555-0101|call me|*"),
            (answer.Status, Html.IsWholePage(answer.Body), field, Rows(answer.Body)),
            "Add should answer with the rows as posted and an empty third row, which takes the keyboard.");
    }

    /// <summary>
    /// Integration test to verify that Remove, posted for the first of three rows, answers with the other two in their
    /// order, the keyboard in the row now in the removed one's place: HTMX gets the field alone, the browser on its own
    /// the page.
    /// </summary>
    /// <param name="kind">What sends the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="wholePage">Whether the answer should be the whole page.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), false, DisplayName = "With HTMX")]
    [DataRow(nameof(HtmxRequest.None), true, DisplayName = "Without HTMX")]
    public async Task PostRemovePhoneNumber_FirstOfThree_AnswersTheOtherTwo(string kind, bool wholePage)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        List<KeyValuePair<string, string>> fields =
        [
            .. Numbers("555-0101", "555-0102", "555-0103"),
            new KeyValuePair<string, string>("removePhoneNumber", "0"),
        ];

        // Act (When)
        HtmxRequest sender = Enum.Parse<HtmxRequest>(kind);
        Answer answer = await Requests.PostAsync(browser, RemoveAddress, sender, Html.Form(token, fields))
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, wholePage, "555-0102*|555-0103"),
            (answer.Status, Html.IsWholePage(answer.Body), Rows(answer.Body)),
            "Remove should answer with the other two rows, the first taking the keyboard.");
    }

    /// <summary>
    /// Integration test to verify that a Save HTMX sends that passes is answered with the form alone as kept, Save
    /// saying autofocus, and, for the toast region, the toast that counts the numbers, leaving out an empty row.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_NumbersPassByHtmx_AnswersTheFormAsKeptAndItsToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> numbers = Numbers("555-0101", string.Empty, "555-0103");
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(token, numbers);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        bool toast = answer.Body.Contains("<hx-partial hx-target=\"#toasts\"", StringComparison.Ordinal)
            && answer.Body.Contains(SavedTwo, StringComparison.Ordinal);
        bool saveFocused = Html.Focused(answer.Body, "sample-save");

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, "555-0142|555-0143", true, true),
            (answer.Status, Html.IsWholePage(answer.Body), Rows(answer.Body), saveFocused, toast),
            "HTMX should get the form alone as kept, Save focused, and the toast.");
    }

    /// <summary>
    /// Integration test to verify that a Save sent without HTMX that passes is redirected back to the page, which then
    /// shows the toast it left, so that refreshing the page does not post again.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_NumbersPassWithoutHtmx_RedirectsToThePageWithItsToast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(token, Numbers("555-0101", "555-0102"));

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.None, form).ConfigureAwait(false);
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.Redirect, Address, true),
            (answer.Status, answer.Headers["Location"], page.Body.Contains(SavedTwo, StringComparison.Ordinal)),
            "Save should redirect back to the page, which shows its toast.");
    }

    /// <summary>
    /// Integration test to verify that a Save with a row that holds no telephone number is refused with 422 and the
    /// rows as posted, the field's message drawn and named by the field, and only the wrong row marked, naming it and
    /// taking the keyboard: HTMX gets the form alone, the browser on its own the page.
    /// </summary>
    /// <param name="kind">What sends the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="wholePage">Whether the answer should be the whole page.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), false, DisplayName = "With HTMX")]
    [DataRow(nameof(HtmxRequest.None), true, DisplayName = "Without HTMX")]
    public async Task Post_ANumberRefused_Answers422WithTheWrongRowMarked(string kind, bool wholePage)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        IEnumerable<KeyValuePair<string, string>> form = Html.Form(token, Numbers("555-0101", "call me"));

        // Act (When)
        HtmxRequest sender = Enum.Parse<HtmxRequest>(kind);
        Answer answer = await Requests.PostAsync(browser, Address, sender, form).ConfigureAwait(false);
        bool named = NamedByTheField.IsMatch(answer.Body);
        bool message = FieldMessage.IsMatch(answer.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.UnprocessableEntity, wholePage, "555-0101|call me!*", true, true),
            (answer.Status, Html.IsWholePage(answer.Body), Rows(answer.Body), named, message),
            "A refused Save should answer 422 with the rows as posted, the message drawn, and the wrong row marked.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Enter in a row presses Save rather than the first Remove: the toast says
    /// what Save would keep, and the rows are as kept. With HTMX the keyboard is on Save; without HTMX the browser
    /// loads the page the redirect leads to, with the keyboard at its start. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <param name="focused">The id of the element the keyboard should be on, or empty for the page itself.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), "sample-save", DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.WithoutHtmx), "", DisplayName = "Without HTMX")]
    [DataRow(nameof(Scripting.Off), "", DisplayName = "With script off")]
    public async Task Press_EnterInARow_PressesSave(string scripting, string focused)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator row = page.GetByRole(AriaRole.Textbox, new PageGetByRoleOptions { Name = "Phone number 2" });

            // Act (When)
            await row.PressAsync("Enter").ConfigureAwait(false);
            await edge.Toast.WaitForAsync().ConfigureAwait(false);
            string said = await edge.Toast.InnerTextAsync().ConfigureAwait(false);
            string[] left = await page.EvaluateAsync<string[]>(RowsAndFocus).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (true, "555-0142|555-0143", focused),
                (said.Contains(SavedTwo, StringComparison.Ordinal), left[0], left[1]),
                "Enter should press Save, which leaves the rows as kept and the keyboard where expected.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Add puts the keyboard in the new row, and that Remove then puts it in the
    /// row now in the removed one's place, keeping what the other rows hold, with HTMX, without it, and with script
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
    public async Task AddThenRemove_EachLeavesTheKeyboardInARow(string scripting)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator add = page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Add a phone number" });
            ILocator removeFirst = page.GetByRole(
                AriaRole.Button,
                new PageGetByRoleOptions { Name = "Remove phone number 1" });

            // Act (When)
            await add.ClickAsync().ConfigureAwait(false);
            await page.WaitForFunctionAsync(InTheThirdRow).ConfigureAwait(false);
            await page.Keyboard.TypeAsync("555-0144").ConfigureAwait(false);
            string[] added = await page.EvaluateAsync<string[]>(RowsAndFocus).ConfigureAwait(false);
            await removeFirst.ClickAsync().ConfigureAwait(false);
            await page.WaitForFunctionAsync(TwoRowsLeft).ConfigureAwait(false);
            string[] removed = await page.EvaluateAsync<string[]>(RowsAndFocus).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("555-0142|555-0143|555-0144", "Phone number 3", "555-0143|555-0144", "Phone number 1"),
                (added[0], added[1], removed[0], removed[1]),
                "Add should put the keyboard in the new row, and Remove in the row now in the removed one's place.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Integration test to verify that Remove, posted for the middle of three lines, answers with two lines numbered 0
    /// and 1, the second drawn with the third line's quantity rather than the one the removed line posted at its
    /// position: HTMX gets the lines alone, the browser on its own the page.
    /// </summary>
    /// <param name="kind">What sends the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="wholePage">Whether the answer should be the whole page.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), false, DisplayName = "With HTMX")]
    [DataRow(nameof(HtmxRequest.None), true, DisplayName = "Without HTMX")]
    public async Task PostRemoveLine_MiddleOfThree_AnswersTheLinesNumberedAfresh(string kind, bool wholePage)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        List<KeyValuePair<string, string>> fields =
        [
            .. Line(0, "Sample paper", "2"),
            .. Line(1, "Mock mugs", "3"),
            .. Line(2, "Placeholder pens", "5"),
            Field("removeLine", "1"),
        ];

        // Act (When)
        HtmxRequest sender = Enum.Parse<HtmxRequest>(kind);
        Answer answer = await Requests.PostAsync(browser, RemoveLineAddress, sender, Html.Form(token, fields))
            .ConfigureAwait(false);
        bool thirdLine = answer.Body.Contains("Order.Lines[2]", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, wholePage, false),
            (answer.Status, Html.IsWholePage(answer.Body), thirdLine),
            "The answer should be the lines or the page, with no third line.");
        Assert.Contains(
            "name=\"Order.Lines[1].Quantity\" value=\"5\"",
            answer.Body,
            "The second line should be drawn with the third line's quantity.");
    }

    /// <summary>
    /// Integration test to verify that model binding reads lines in order from position 0 and stops at the first
    /// position missing, so that a line after a gap is lost: the reason Add and Remove number the lines afresh.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task PostOrder_GapInThePositions_ReceivesOnlyTheLinesBeforeIt()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        List<KeyValuePair<string, string>> fields = [.. Line(0, "Sample paper", "2"), .. Line(2, "Mock mugs", "3")];

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, OrderAddress, HtmxRequest.Partial, Html.Form(token, fields))
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            HttpStatusCode.OK,
            answer.Status,
            "The order should be received.");
        Assert.Contains(
            "Received an order of 1 line and 2 items.",
            answer.Body,
            "The line after the gap should be lost.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that removing the middle of three lines leaves two, the second holding the
    /// third's values and the keyboard, with HTMX, without HTMX's script, and with script off, when the browser posts
    /// the form to Remove's handler itself. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.WithoutHtmx), DisplayName = "Without HTMX's script")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task RemoveLine_InTheMiddle_LeavesTheKeyboardOnTheLineInItsPlace(string scripting)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await FillLineAsync(page, 0, "Sample paper", "2").ConfigureAwait(false);
            await AddLineAsync(page, 1).ConfigureAwait(false);
            await FillLineAsync(page, 1, "Mock mugs", "3").ConfigureAwait(false);
            await AddLineAsync(page, 2).ConfigureAwait(false);
            await FillLineAsync(page, 2, "Placeholder pens", "5").ConfigureAwait(false);

            // Act (When)
            await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Remove line 2" })
                .ClickAsync()
                .ConfigureAwait(false);
            await page.Locator("#Order_Lines_2__Product").WaitForAsync(Gone()).ConfigureAwait(false);
            await page.WaitForLoadStateAsync().ConfigureAwait(false);
            string product = await page.Locator("#Order_Lines_1__Product").InputValueAsync().ConfigureAwait(false);
            string quantity = await page.Locator("#Order_Lines_1__Quantity").InputValueAsync().ConfigureAwait(false);
            string? focused = await page.Locator(":focus").GetAttributeAsync("aria-label").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Placeholder pens", "5", "Product, line 2"),
                (product, quantity, focused),
                "The second line should hold the third's values, and the keyboard.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Integration test to verify that the order form's first submit button, the one Enter in a field presses, is the
    /// hidden button that sends the order, ahead of the lines' Remove and Add.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_TheOrderForm_StartsWithAHiddenButtonThatSends()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, HiddenDefaultButton),
            (page.Status, Html.DefaultButton(page.Body, OrderAddress)),
            "The form's first submit button should be the hidden one.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Enter in the second line's quantity sends the order rather than pressing
    /// the first line's Remove: the toast says the order of two lines came, and a new form of one line follows, with
    /// HTMX, without HTMX's script, and with script off. The console reports no error.
    /// </summary>
    /// <param name="scripting">How much script the page runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.WithoutHtmx), DisplayName = "Without HTMX's script")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Press_EnterInAQuantity_SendsTheOrder(string scripting)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Enum.Parse<Scripting>(scripting))
            .ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await FillLineAsync(page, 0, "Sample paper", "2").ConfigureAwait(false);
            await AddLineAsync(page, 1).ConfigureAwait(false);
            await FillLineAsync(page, 1, "Mock mugs", "3").ConfigureAwait(false);

            // Act (When)
            await page.Locator("#Order_Lines_1__Quantity").PressAsync("Enter").ConfigureAwait(false);
            await edge.Toast.WaitForAsync().ConfigureAwait(false);
            string said = await edge.Toast.InnerTextAsync().ConfigureAwait(false);
            int secondLines = await page.Locator("#Order_Lines_1__Product").CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (true, 0),
                (said.Contains(ReceivedTwo, StringComparison.Ordinal), secondLines),
                "Enter should send the order of two lines, and a new form of one line follow.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that while the order Enter sent is held back, every submit button in the form
    /// is disabled, the hidden one included, and Send the order alone says it is busy, so that Enter pressed again
    /// sends nothing: the browser posts the form once.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Press_EnterAgainWhileTheOrderIsHeld_SendsOneOrder()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await FillLineAsync(page, 0, "Sample paper", "2").ConfigureAwait(false);
            HeldForm expected = new HeldForm { Posts = 1, SubmitButtons = 3, Disabled = 3, Busy = "order-send" };

            // Act (When)
            HeldForm held = await HeldPosts
                .PressEnterTwiceAsync(page, Address, "#order form", page.Locator("#Order_Lines_0__Quantity"))
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                expected,
                held,
                "Every submit button should be disabled and Send the order busy while it goes, and one order sent.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Integration test to verify that a line sent with no product and a quantity past the most is refused with 422,
    /// both messages drawn and its product taking the keyboard: HTMX gets the order alone, the browser on its own the
    /// page, with the telephone numbers as kept.
    /// </summary>
    /// <param name="kind">What sends the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="wholePage">Whether the answer should be the whole page.</param>
    /// <param name="numbers">The telephone numbers the answer should draw.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), false, "", DisplayName = "With HTMX")]
    [DataRow(nameof(HtmxRequest.None), true, "555-0142|555-0143", DisplayName = "Without HTMX")]
    public async Task PostOrder_ALineRefused_Answers422WithItsMessages(string kind, bool wholePage, string numbers)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        List<KeyValuePair<string, string>> fields = [.. Line(0, "Sample paper", "2"), .. Line(1, string.Empty, "100")];

        // Act (When)
        HtmxRequest sender = Enum.Parse<HtmxRequest>(kind);
        Answer answer = await Requests.PostAsync(browser, OrderAddress, sender, Html.Form(token, fields))
            .ConfigureAwait(false);
        bool messages = answer.Body.Contains(">Choose a product.</span>", StringComparison.Ordinal)
            && answer.Body.Contains(">Enter a quantity from 1 to 99.</span>", StringComparison.Ordinal);
        bool focused = Html.Focused(answer.Body, "Order_Lines_1__Product");

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.UnprocessableEntity, wholePage, true, true, numbers),
            (answer.Status, Html.IsWholePage(answer.Body), messages, focused, Rows(answer.Body)),
            "The order should be refused, the second line's messages drawn and its product taking the keyboard.");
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
    /// Says to wait until an element has left the page.
    /// </summary>
    /// <returns>The wait's options.</returns>
    private static LocatorWaitForOptions Gone()
    {
        return new LocatorWaitForOptions { State = WaitForSelectorState.Detached };
    }

    /// <summary>
    /// Chooses a line's product and writes its quantity, in the browser.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="position">The line's position, from 0.</param>
    /// <param name="product">The product to choose.</param>
    /// <param name="quantity">The quantity to write.</param>
    /// <returns>A task that completes when both are set.</returns>
    private static async Task FillLineAsync(IPage page, int position, string product, string quantity)
    {
        await page.Locator($"#Order_Lines_{position}__Product").SelectOptionAsync(product).ConfigureAwait(false);
        await page.Locator($"#Order_Lines_{position}__Quantity").FillAsync(quantity).ConfigureAwait(false);
    }

    /// <summary>
    /// Presses Add a line, in the browser, and waits for the new line.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <param name="position">The new line's position, from 0.</param>
    /// <returns>A task that completes when the new line is on the page.</returns>
    private static async Task AddLineAsync(IPage page, int position)
    {
        await page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Add a line" })
            .ClickAsync()
            .ConfigureAwait(false);
        await page.Locator($"#Order_Lines_{position}__Product").WaitForAsync().ConfigureAwait(false);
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
    /// Makes one line's fields, named with its position as the form names them.
    /// </summary>
    /// <param name="position">The line's position, from 0.</param>
    /// <param name="product">The line's product.</param>
    /// <param name="quantity">The line's quantity.</param>
    /// <returns>The fields.</returns>
    private static KeyValuePair<string, string>[] Line(int position, string product, string quantity)
    {
        return
        [
            Field($"Order.Lines[{position}].Product", product),
            Field($"Order.Lines[{position}].Quantity", quantity),
        ];
    }

    /// <summary>
    /// Writes the rows' fields as the browser posts them: each with the same name, in order.
    /// </summary>
    /// <param name="numbers">The rows' values.</param>
    /// <returns>The fields, by name.</returns>
    private static IEnumerable<KeyValuePair<string, string>> Numbers(params string[] numbers)
    {
        return numbers.Select(static number => new KeyValuePair<string, string>("Input.PhoneNumbers", number));
    }

    /// <summary>
    /// Reads the rows an answer draws: each row's value, followed by <c>!</c> when it is marked invalid and by
    /// <c>*</c> when it says autofocus, a bar between each.
    /// </summary>
    /// <param name="html">The answer's HTML.</param>
    /// <returns>The rows, as described.</returns>
    private static string Rows(string html)
    {
        return string.Join("|", Row.Matches(html).Select(static match => Described(match)));
    }

    /// <summary>
    /// Says what one row is: its value, then whether it is marked invalid and whether it takes the keyboard.
    /// </summary>
    /// <param name="row">The row's control, as the pattern found it.</param>
    /// <returns>Its value, followed by <c>!</c> when invalid and by <c>*</c> when it says autofocus.</returns>
    private static string Described(Match row)
    {
        string rest = row.Groups["rest"].Value;
        string invalid = rest.Contains("aria-invalid=\"true\"", StringComparison.Ordinal) ? "!" : string.Empty;
        string focused = rest.Contains(" autofocus", StringComparison.Ordinal) ? "*" : string.Empty;
        return row.Groups["value"].Value + invalid + focused;
    }

    #endregion Private Methods
}
