namespace HTMX.Test.Integration.Application.Web.Pages.Components.Spinner;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Spinner page, at /components/spinner, run through the whole application: each
/// size of the spinner, drawn by the spinner's tag helper, which sits in the page's own folder, and a check the server
/// answers late; and, in Edge, the spinner showing while HTMX waits for that answer.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/spinner";

    // The address of Check the server's answer.
    private const string CheckAddress = "/components/spinner?handler=Check";

    // An element that still carries the spinner attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+spinner[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The large spinner, drawn alone and named.
    private static readonly Regex Named = new Regex(
        "<span aria-label=\"Loading\" class=\"[^\"]*\\bsize-8\\b[^\"]*\" role=\"img\"></span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The line a check is answered in, once it has been.
    private static readonly Regex Answered = new Regex(
        "The server answered at [0-9:]{8} UTC\\.",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, every spinner drawn, the one alone named, and nothing checked yet.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheSpinners()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        bool alone = Named.IsMatch(page.Body);
        bool answered = Answered.IsMatch(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, true, false),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, alone, answered),
            "The page should arrive whole, its heading unfocused, every spinner drawn, nothing checked.");
    }

    /// <summary>
    /// Integration test to verify that the page loaded by a boosted link arrives whole with its heading focused.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByABoostedLink_FocusesTheHeading()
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
    /// Integration test to verify that the check loaded without HTMX is the whole page with its answer in place.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task GetCheck_WithoutHtmx_AnswersTheWholePage()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, CheckAddress, HtmxRequest.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, true),
            (page.Status, Html.IsWholePage(page.Body), Answered.IsMatch(page.Body)),
            "The check should be the whole page, saying when the server answered.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that a check shows the spinner while its answer is on its way, in a line that
    /// says it is busy, then the answer in its place, with the keyboard and the address left where they were. The
    /// console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Check_FromTheKeyboard_ShowsTheSpinnerThenTheAnswer()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            ILocator check = page.GetByText("Check the server", new PageGetByTextOptions { Exact = true });
            await check.FocusAsync().ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await page.Locator("#connection[aria-busy=true]").GetByText("Checking…").WaitForAsync()
                .ConfigureAwait(false);
            bool hidden = await page.Locator("#connection-answer").IsHiddenAsync().ConfigureAwait(false);
            await page.Locator("#connection-answer").GetByText("The server answered at").WaitForAsync()
                .ConfigureAwait(false);
            bool focused = await check.EvaluateAsync<bool>("link => link === document.activeElement")
                .ConfigureAwait(false);
            int busy = await page.Locator("#connection[aria-busy]").CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (true, true, 0, Address),
                (hidden, focused, busy, new Uri(page.Url).PathAndQuery),
                "The spinner should take the answer's place, then give it back, the keyboard and address unmoved.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error.");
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
