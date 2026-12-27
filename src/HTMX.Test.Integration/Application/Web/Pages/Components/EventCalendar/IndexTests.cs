namespace HTMX.Test.Integration.Application.Web.Pages.Components.EventCalendar;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Event calendar page: its examples, what HTMX gets, and browser tests of the two
/// layouts, the month and the list by day, which the calendar's own width decides.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/event-calendar";

    // An element that still carries the event-calendar attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+event-calendar[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole with every part drawn, and that HTMX gets the sample's
    /// card alone, for the month and the day asked for.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_ByTheBrowserAndByHtmx_AnswersThePageOrTheCard()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        Answer card = await Requests
            .GetAsync(browser, $"{Address}?month=2026-12&day=2026-12-12", HtmxRequest.Partial)
            .ConfigureAwait(false);
        bool alone = card.Body.StartsWith("<section id=\"hall\"", StringComparison.Ordinal);
        bool opened = card.Body.Contains("data-opened-by=\"more-2026-12-12\"", StringComparison.Ordinal);
        bool counted = card.Body.Contains("+3 more", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, 0),
            (page.Status, Html.IsWholePage(page.Body), UndrawnPart.Count(page.Body)),
            "The page should arrive whole, with nothing left undrawn.");
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", true),
            (card.Status, card.Headers["Vary"], alone),
            "HTMX should get the sample's card alone.");
        Assert.AreEqual(
            (true, true),
            (opened, counted),
            "The open day should be in the panel, and its link should count the lines the month leaves out.");
    }

    /// <summary>
    /// Browser test to verify that a month on a wide card cuts its lines to one row each and hides those it has no room
    /// for, and that a narrow window lists every one, with no weekday names and no empty days.
    /// </summary>
    /// <param name="width">The window's width.</param>
    /// <param name="month">Whether the month should be drawn, rather than the list.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(1280, true, DisplayName = "A wide window, the month")]
    [DataRow(375, false, DisplayName = "A phone, the list by day")]
    public async Task Load_EachWidth_DrawsTheMonthOrTheList(int width, bool month)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.SetViewportSizeAsync(width, 900).ConfigureAwait(false);
            await page.GotoAsync($"{Address}?month=2026-12").ConfigureAwait(false);
            ILocator hall = page.Locator("#hall");

            // Act (When)
            bool weekdays = await hall.GetByText("Wed", new LocatorGetByTextOptions { Exact = true })
                .IsVisibleAsync().ConfigureAwait(false);
            bool puppets = await hall.GetByText("Puppets for under-fives").IsVisibleAsync().ConfigureAwait(false);
            bool more = await hall.Locator("#more-2026-12-12").IsVisibleAsync().ConfigureAwait(false);
            LocatorBoundingBoxResult? yoga = await hall.GetByText("Try-out yoga").BoundingBoxAsync()
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (month, !month, month, true),
                (weekdays, puppets, more, yoga?.Height <= 24),
                "The month should cut the day short with a link to the rest, and the list should show all of it.");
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
