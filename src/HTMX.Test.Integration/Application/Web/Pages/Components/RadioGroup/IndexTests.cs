namespace HTMX.Test.Integration.Application.Web.Pages.Components.RadioGroup;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Radio group page, at /components/radio-group, run through the whole application:
/// each layout of the group, drawn by the radio group's tag helper, which sits in the page's own folder, and an order
/// whose total follows the answer; and, in Edge, chosen with the arrow keys.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/radio-group";

    // An element that still carries the radio-group attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+radio-group[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The first answer, drawn, chosen, and described by its hint.
    private static readonly Regex Standard = new Regex(
        "<div class=\"grid grid-cols-\\[auto_1fr\\][^\"]*\">\\s*<input type=\"radio\" name=\"delivery\" "
        + "id=\"delivery-standard\" value=\"standard\"\\s+checked=\"checked\" "
        + "aria-describedby=\"delivery-standard-hint\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The order's total.
    private static readonly Regex Total = new Regex(
        "<p id=\"order-total\">Total: <strong>(?<total>[^<]+)</strong></p>",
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
        bool standard = Standard.IsMatch(page.Body);
        string total = Total.Match(page.Body).Groups["total"].Value;

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0, true, "$46.00"),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn, standard, total),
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
    /// Browser test to verify, in Edge, that the arrow keys choose the next answer, and that the total and the address
    /// follow while the keyboard stays on the answer. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Choose_WithTheArrowKeys_ChangesTheTotal()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.FocusAsync("#delivery-standard").ConfigureAwait(false);
            await page.Keyboard.PressAsync("ArrowDown").ConfigureAwait(false);
            await page.Locator("#order-total").GetByText("$54.00").WaitForAsync().ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "delivery-express").ConfigureAwait(false);
            bool chosen = await page.IsCheckedAsync("#delivery-express").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("delivery-express", true),
                (focused, chosen),
                "The arrow key should choose Express and stay on it.");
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
