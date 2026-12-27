namespace HTMX.Test.Integration.Application.Web.Pages.Components.Otp;

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the OTP page, at /components/otp, run through the whole application: a code typed
/// into a field drawn by the one-time code field's tag helper, which sits in the page's own folder, in a form whose
/// card is answered alone to HTMX, verified or refused.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/otp";

    // An element that still carries the otp attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+otp[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A box: an empty element hidden from assistive technology, two digits wide.
    private static readonly Regex Box = new Regex(
        "<span class=\"h-12[^\"]*\" aria-hidden=\"true\"></span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The code's input, with what lets a paste, the browser and the script use it.
    private static readonly Regex CodeInput = new Regex(
        "<input(?=[^>]*\\sid=\"Input_Code\")(?=[^>]*\\sautocomplete=\"one-time-code\")"
        + "(?=[^>]*\\sinputmode=\"numeric\")(?=[^>]*\\smaxlength=\"6\")(?=[^>]*\\sdata-otp-field)"
        + "(?=[^>]*\\svalue=\"(?<value>[^\"]*)\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with every part drawn,
    /// six boxes, and the code's input ready for a paste, the browser and the script.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsTheField()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        int boxes = Box.Count(Html.Card(page.Body, "otp-card"));
        bool input = CodeInput.IsMatch(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, 6, true),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, boxes, input),
            "The page should arrive whole, its heading unfocused, nothing undrawn, six boxes and the code's input.");
    }

    /// <summary>
    /// Integration test to verify that the right code posted by HTMX is answered with the card alone, verified, its
    /// heading focused.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_RightCodeByHtmx_AnswersTheCardVerified()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await CodeFormAsync(browser, "246810").ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        bool verified = answer.Body.Contains("Email address verified", StringComparison.Ordinal);
        bool field = CodeInput.IsMatch(answer.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, true, true, false),
            (answer.Status, Html.IsWholePage(answer.Body), verified, Html.Focused(answer.Body, "otp-heading"), field),
            "HTMX should get the card alone, verified, its heading focused and no field.");
    }

    /// <summary>
    /// Integration test to verify that a wrong code posted by HTMX answers 422 with the form alone, the field empty,
    /// focused and invalid.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_WrongCodeByHtmx_AnswersTheFormEmptied()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await CodeFormAsync(browser, "135790").ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.Partial, form).ConfigureAwait(false);
        string value = CodeInput.Match(answer.Body).Groups["value"].Value;
        bool refused = answer.Body.Contains("That code is not right.", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.UnprocessableEntity, false, string.Empty, true, true),
            (answer.Status, Html.IsWholePage(answer.Body), value, Html.Focused(answer.Body, "Input_Code"), refused),
            "HTMX should get 422 and the form alone, the field empty and focused, saying why.");
    }

    /// <summary>
    /// Integration test to verify that the right code posted without HTMX is answered with the whole page, verified.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Post_RightCodeWithoutHtmx_AnswersThePageVerified()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        IEnumerable<KeyValuePair<string, string>> form = await CodeFormAsync(browser, "246810").ConfigureAwait(false);

        // Act (When)
        Answer answer = await Requests.PostAsync(browser, Address, HtmxRequest.None, form).ConfigureAwait(false);
        bool verified = answer.Body.Contains("Email address verified", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, true),
            (answer.Status, Html.IsWholePage(answer.Body), verified),
            "The browser should get the whole page, verified.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a code pasted with a space between its halves fills the field without it
    /// and sends itself, and that a full field of another kind of character does not. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Paste_ACodeInTwoHalves_SendsItself()
    {
        // Arrange (Given)
        Scripting mode = Scripting.On;
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            ILocator field = page.Locator("#Input_Code");
            await page.GotoAsync(Address).ConfigureAwait(false);
            await field.PressSequentiallyAsync("24681x").ConfigureAwait(false);
            string kept = await field.InputValueAsync().ConfigureAwait(false);

            // Act (When)
            await field.SelectTextAsync().ConfigureAwait(false);
            await field.EvaluateAsync(
                "field => { const data = new DataTransfer(); data.setData('text', '246 810'); "
                + "field.dispatchEvent(new ClipboardEvent('paste', "
                + "{ clipboardData: data, bubbles: true, cancelable: true })); }").ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "otp-heading").ConfigureAwait(false);
            string heading = await page.InnerTextAsync("#otp-heading").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("24681x", "otp-heading", "Email address verified"),
                (kept, focused, heading),
                "The field with a letter should stay, and the code pasted with a space should be sent and be right.");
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
    /// Builds the form that sends a code, with the page's antiforgery token.
    /// </summary>
    /// <param name="browser">The browser, which keeps the antiforgery cookie.</param>
    /// <param name="code">The code.</param>
    /// <returns>The form's fields.</returns>
    private static async Task<IEnumerable<KeyValuePair<string, string>>> CodeFormAsync(
        HttpClient browser,
        string code)
    {
        string token = await Requests.ReadAntiforgeryTokenAsync(browser, Address).ConfigureAwait(false);
        return Html.Form(token, new Dictionary<string, string> { ["Input.Code"] = code });
    }

    #endregion Private Methods
}
