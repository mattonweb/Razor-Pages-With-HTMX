namespace HTMX.Test.Integration.Application.Web.Pages.Components.InputGroup;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Input group page, at /components/input-group, run through the whole application:
/// each kind of group, drawn by the input group's tag helper, which sits in the page's own folder, and a site's address
/// checked; and, in Edge, checked by HTMX with the keyboard left where it is.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/input-group";

    // An element that still carries the input-group attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+input-group[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The words before the website, drawn, and the input that names them in its description.
    private static readonly Regex Website = new Regex(
        "<span id=\"website-before\" class=\"[^\"]*\\bbg-neutral-subtle\\b[^\"]*\">https://</span>\\s*"
        + "<input id=\"website\"[^>]*aria-describedby=\"website-before\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused and every part drawn.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsEveryPart()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);
        bool website = Website.IsMatch(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, true),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, website),
            "The page should arrive whole, its heading unfocused, with every part drawn.");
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
    /// Integration test to verify that a name checked without HTMX comes back on the whole page with its answer.
    /// </summary>
    /// <param name="site">The name.</param>
    /// <param name="answer">What the page says of it.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow("orchard", "orchard is free.", DisplayName = "Free")]
    [DataRow("atlas", "Another site already has this address.", DisplayName = "Taken")]
    public async Task Get_ASite_SaysWhetherItIsFree(string site, string answer)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, $"{Address}?site={site}", HtmxRequest.None)
            .ConfigureAwait(false);
        bool said = page.Body.Contains(answer, StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, true),
            (page.Status, Html.IsWholePage(page.Body), said),
            "The whole page should come back, saying whether the name is free.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that Enter in the site's input checks it, marks it invalid with the answer under
    /// it, and leaves the keyboard in it. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Check_FromTheKeyboard_AnswersUnderTheInput()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.FillAsync("#site", "atlas").ConfigureAwait(false);
            await page.PressAsync("#site", "Enter").ConfigureAwait(false);
            await page.Locator("#site[aria-invalid=true]").WaitForAsync().ConfigureAwait(false);
            string answer = await page.InnerTextAsync("#site-answer").ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "site").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("Another site already has this address.", "site"),
                (answer.Trim(), focused),
                "The answer should be under the input, which keeps the keyboard.");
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
