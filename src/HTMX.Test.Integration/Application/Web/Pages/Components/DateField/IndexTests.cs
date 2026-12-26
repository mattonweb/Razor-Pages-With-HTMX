namespace HTMX.Test.Integration.Application.Web.Pages.Components.DateField;

using System;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Date field page, at /components/date-field, run through the whole application:
/// every part drawn by its tag helper, which sits in the page's own folder; and, in Edge, a range chosen in the
/// calendar with HTMX, and a day without script.
/// </summary>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/date-field";

    // Scripts that wait for the calendar's month to change and for an input to be filled, and that read whether the
    // range's calendar is open.
    private const string MonthChanged = "month => document.getElementById('leave-month').innerText !== month";
    private const string Filled = "id => document.getElementById(id).value !== ''";
    private const string IsOpen = "() => document.getElementById('leave-calendar').matches(':popover-open')";

    // An element that still carries the date-field attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+date-field[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page arrives whole with every part drawn, its heading focused only when a
    /// boosted link loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public async Task Get_ThePage_DrawsEveryPart(string kind, bool focused)
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, Enum.Parse<HtmxRequest>(kind)).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, focused, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, with every part drawn.");
    }

    /// <summary>
    /// Browser test to verify, in Edge, that the calendar stays open while its month changes and the first day is
    /// chosen, closes at the last, and gives the keyboard back to its button. The console reports no error.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Choose_ARangeFromTheKeyboard_KeepsTheCalendarOpenUntilItsEnd()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#leave-open").ConfigureAwait(false);
            string month = await page.InnerTextAsync("#leave-month").ConfigureAwait(false);
            await page.ClickAsync("#leave-next").ConfigureAwait(false);
            await page.WaitForFunctionAsync(MonthChanged, month).ConfigureAwait(false);
            string onNext = await PageWaits.ForFocusAsync(page, "leave-next").ConfigureAwait(false);
            await page.Locator("#leave-calendar [data-date]").First.ClickAsync().ConfigureAwait(false);
            await page.WaitForFunctionAsync(Filled, "leave-from").ConfigureAwait(false);
            bool open = await page.EvaluateAsync<bool>(IsOpen).ConfigureAwait(false);
            await page.Keyboard.PressAsync("ArrowDown").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await page.WaitForFunctionAsync(Filled, "leave-to").ConfigureAwait(false);
            string onOpen = await PageWaits.ForFocusAsync(page, "leave-open").ConfigureAwait(false);
            bool closed = !await page.EvaluateAsync<bool>(IsOpen).ConfigureAwait(false);
            string answer = await page.InnerTextAsync("#leave-answer").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("leave-next", true, true, "leave-open"),
                (onNext, open, closed, onOpen),
                "The calendar should stay open until the last day is chosen, then give the keyboard back.");
            Assert.StartsWith(
                "8 days off",
                answer,
                "A week on from the first day should be eight days.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify, in Edge, that with no script a day pressed loads the page with the input filled and the
    /// keyboard on the calendar's button.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Choose_ADayWithScriptOff_FillsTheInput()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.Off).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.ClickAsync("#visit-open").ConfigureAwait(false);
            ILocator day = page.Locator("#visit-calendar [data-date]").First;
            string? date = await day.GetAttributeAsync("data-date").ConfigureAwait(false);
            await day.ClickAsync().ConfigureAwait(false);
            await page.Locator($"#visit-from[value='{date}']").WaitForAsync().ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, "visit-open").ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                "visit-open",
                focused,
                "The page should come back with the day filled in and the keyboard on the button.");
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
