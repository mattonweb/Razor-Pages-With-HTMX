namespace HTMX.Test.Integration.Application.Web.Pages.Components.Fields;

using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Fields page, at /components/fields, run through the whole application: an
/// invented person's details, drawn by the fields' tag helper, which sits in the page's own folder, and, in Edge, the
/// columns the details fall into, wide and narrow.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/fields";

    // How many columns the sample's details fall into, how many the notes span, and how much wider than the window the
    // page is: more than nothing, and the window scrolls sideways.
    private const string Columns =
        "() => { const list = document.querySelector('section[aria-labelledby=sample-heading] dl');"
        + " const columns = getComputedStyle(list).gridTemplateColumns.split(' ').length;"
        + " const notes = list.lastElementChild.getBoundingClientRect().width;"
        + " const spanned = Math.round(notes) === Math.round(list.getBoundingClientRect().width);"
        + " return [columns, spanned ? 1 : 0,"
        + " document.documentElement.scrollWidth - document.documentElement.clientWidth]; }";

    // An element that still carries the fields attribute, which the tag helper takes away when it draws the list. Each
    // attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnFields = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+fields[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A description list the tag helper drew, by the utilities it starts with. Razor encodes the & in the utilities
    // that reach the labels and values.
    private static readonly Regex DrawnFields = new Regex(
        "<dl class=\"m-0 grid grid-cols-\\[repeat\\(auto-fill,minmax\\(min\\(260px,100%\\),1fr\\)\\)\\] "
        + "gap-x-6 gap-y-4 \\[&amp;_dd\\]:mt-0\\.5 ",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A pair in the sample's details: its label.
    private static readonly Regex Label = new Regex(
        "<dt>(?<label>[^<]+)</dt>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own is the whole page, with its heading
    /// left unfocused, and that the fields' tag helper, found by the application in its new folder, draws the sample's
    /// one description list, leaving no element with the attribute, with a pair for each kind of value.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheFieldsWithTheTagHelper()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        string expected = "Email|Phone numbers|Manager|Job title|Web page|Identifier|Joined|Notes";

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string labels = string.Join("|", Label.Matches(page.Body).Select(static match => match.Groups["label"].Value));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), UndrawnFields.Count(page.Body)),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (1, expected),
            (DrawnFields.Count(page.Body), labels),
            "The sample's description list should be drawn once, with a pair for each kind of value.");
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
    /// Browser test to verify, in Edge, that the sample's details fill as many columns as fit, three in a window 1280px
    /// wide and one in a window 320px wide, with the notes spanning the row, and that neither window scrolls sideways.
    /// The console reports no error.
    /// </summary>
    /// <param name="width">The window's width, in pixels.</param>
    /// <param name="columns">How many columns the details should fall into.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(1280, 3, DisplayName = "A window 1280px wide")]
    [DataRow(320, 1, DisplayName = "A window 320px wide")]
    public async Task Load_InAWindow_FillsAsManyColumnsAsFit(int width, int columns)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.SetViewportSizeAsync(width, 800).ConfigureAwait(false);

            // Act (When)
            await page.GotoAsync(Address).ConfigureAwait(false);
            int[] measured = await page.EvaluateAsync<int[]>(Columns).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (columns, 1, 0),
                (measured[0], measured[1], measured[2]),
                "The details should fill as many columns as fit, the notes spanning the row, with no sideways scroll.");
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
