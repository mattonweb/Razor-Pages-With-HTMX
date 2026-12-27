namespace HTMX.Test.Integration.Application.Web.Pages.Components.Skeleton;

using System;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Components.Skeleton;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Skeleton page, at /components/skeleton, run through the whole application: a
/// skeleton in place of this month's figures, drawn by the skeleton's tag helper, which sits in the page's own folder,
/// until HTMX asks the Figures handler for them, and a link to the same handler without HTMX.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address, and the Figures handler's.
    private const string Address = "/components/skeleton";
    private const string FiguresAddress = "/components/skeleton?handler=Figures";

    // The figures' titles, in order.
    private const string Figures = "12 new organizations|47 contacts added|9 notes written";

    // An element that still carries the skeleton attribute, which the tag helper takes away when it draws a shape.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnShape = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+skeleton[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A shape the tag helper drew, after any class of the view's own, hidden from assistive technology.
    private static readonly Regex DrawnShape = new Regex(
        "<span(?=[^>]*\\sclass=\"[^\"]*\\banimate-pulse\\b)(?=[^>]*\\saria-hidden=\"true\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An element that says it is busy.
    private static readonly Regex Busy = new Regex(
        "<div[^>]*\\saria-busy=\"true\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The skeleton's element: what it asks for, when, how the answer takes its place, and that it says it is busy.
    private static readonly Regex Waiting = new Regex(
        "<div id=\"figures\" hx-get=\"(?<get>[^\"]+)\" hx-trigger=\"load\" hx-swap=\"outerHTML\" aria-busy=\"true\">",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The link that loads the figures without HTMX, shown only then.
    private static readonly Regex ShowLink = new Regex(
        "<p class=\"[^\"]*\\bhtmx:hidden\\b[^\"]*\"><a href=\"(?<href>[^\"]+)\">Show this month's figures</a></p>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A figure's title, in the list that replaces the skeleton.
    private static readonly Regex Figure = new Regex(
        "<strong>(?<title>[^<]+)</strong>\\s*<span>[^<]+last month</span>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with its heading left
    /// unfocused, the skeleton's shapes drawn and hidden in place of the figures, in an element that asks the Figures
    /// handler for them as HTMX loads and says it is busy, and a link to the same handler for when HTMX is not there.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheSkeletonInPlaceOfTheFigures()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnShape.Count(page.Body);
        int shapes = DrawnShape.Count(Html.Card(page.Body, "figures"));
        string asks = Waiting.Match(page.Body).Groups["get"].Value;
        string shows = ShowLink.Match(page.Body).Groups["href"].Value;
        int figures = Figure.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (9, FiguresAddress, FiguresAddress, 0),
            (shapes, asks, shows, figures),
            "Nine shapes should be drawn, and the element and its link should both ask the Figures handler.");
    }

    /// <summary>
    /// Integration test to verify that the figures asked for by HTMX come back alone, only once the server has held
    /// them back, in the list that keeps the skeleton's id, saying nothing of being busy, with a cache told to keep
    /// them apart from the page.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_FiguresAskedForByHtmx_AnswersTheFiguresAloneAfterTheDelay()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        Stopwatch watch = Stopwatch.StartNew();

        // Act (When)
        Answer answer = await Requests.GetAsync(browser, FiguresAddress, HtmxRequest.Partial).ConfigureAwait(false);
        watch.Stop();
        bool held = watch.Elapsed > IndexModel.FiguresDelay / 2;
        string titles = TitlesIn(answer.Body);
        bool keepsTheId = answer.Body.Contains("id=\"figures\"", StringComparison.Ordinal);
        bool busy = answer.Body.Contains("aria-busy", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", false, Figures, true, false, true),
            (answer.Status, answer.Headers["Vary"], Html.IsWholePage(answer.Body), titles, keepsTheId, busy, held),
            "HTMX should get the figures alone, in place of the skeleton, once the server has held them back.");
    }

    /// <summary>
    /// Integration test to verify that the skeleton's link, followed without HTMX, loads the whole page with the figures
    /// drawn and no skeleton left.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_FiguresLoadedByTheBrowser_DrawsTheFiguresInThePage()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, FiguresAddress, HtmxRequest.None).ConfigureAwait(false);
        string titles = TitlesIn(page.Body);
        bool waiting = Waiting.IsMatch(page.Body);
        bool linked = ShowLink.IsMatch(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, Figures, false, false),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), titles, waiting, linked),
            "The browser should get the whole page with the figures drawn, and no skeleton or link left.");
    }

    /// <summary>
    /// Integration test to verify that the page loaded by a boosted link arrives whole, with its heading focused, so
    /// that the keyboard starts at the top of the page, and the skeleton still in place of the figures.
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
            (HttpStatusCode.OK, true, true, true),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), Waiting.IsMatch(page.Body)),
            "A boosted link should get the whole page, its heading focused and the skeleton waiting.");
    }

    /// <summary>
    /// Integration test to verify that each ready-made layout draws the rows, columns and lines its example asks for,
    /// hidden from a screen reader, in an element that says it is busy.
    /// </summary>
    /// <param name="example">The example's id.</param>
    /// <param name="busy">How many elements in it say they are busy.</param>
    /// <param name="shapes">How many shapes it draws.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow("list", 1, 6, DisplayName = "A list: two rows of a circle and two lines")]
    [DataRow("card", 2, 8, DisplayName = "Two cards: four lines, and a picture and three lines")]
    [DataRow("grid", 1, 20, DisplayName = "A grid: a header and four rows of four")]
    public async Task Get_LoadedByTheBrowser_DrawsTheLayout(string example, int busy, int shapes)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        string examples = Html.Card(page.Body, "examples-heading");
        int start = examples.IndexOf($"aria-labelledby=\"{example}-heading\"", StringComparison.Ordinal);
        int end = examples.IndexOf("<pre", start, StringComparison.Ordinal);
        string preview = examples[start..end];

        // Assert (Then)
        Assert.AreEqual(
            (busy, shapes),
            (Busy.Count(preview), DrawnShape.Count(preview)),
            "The layout should draw the shapes its example asks for, in an element that says it is busy.");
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
    /// Reads the title of each figure, in order.
    /// </summary>
    /// <param name="html">The page or the answer.</param>
    /// <returns>The titles, joined by bars.</returns>
    private static string TitlesIn(string html)
    {
        return string.Join("|", Figure.Matches(html).Select(static figure => figure.Groups["title"].Value));
    }

    #endregion Private Methods
}
