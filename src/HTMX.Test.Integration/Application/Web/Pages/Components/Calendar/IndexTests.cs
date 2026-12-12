namespace HTMX.Test.Integration.Application.Web.Pages.Components.Calendar;

using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the Calendar page, at /components/calendar, run through the whole application: the
/// day of a call back chosen from a calendar drawn by the calendar's tag helper, which sits in the page's own folder,
/// the month and the day in the query string, and the card answered alone to HTMX.
/// </summary>
/// <remarks>
/// The application runs on the server's own clock, so each test reads today as the server does, in local time.
/// </remarks>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The page's address.
    private const string Address = "/components/calendar";

    // An element that still carries the calendar attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+calendar[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The month's heading.
    private static readonly Regex MonthHeading = new Regex(
        "id=\"calendar-month\"[^>]*>(?<month>[^<]+)<",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // A month link by its id, and where it goes.
    private static readonly Regex MonthLink = new Regex(
        "<a(?=[^>]*\\sid=\"calendar-(?<name>previous|next)\")[^>]*\\shref=\"(?<href>[^\"]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The day chosen, which says aria-current="date".
    private static readonly Regex ChosenDay = new Regex(
        "<a(?=[^>]*\\saria-current=\"date\")[^>]*\\sid=\"day-(?<date>[0-9-]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // Today's link, which carries data-today.
    private static readonly Regex TodayLink = new Regex(
        "<a(?=[^>]*\\sdata-today)[^>]*\\sid=\"day-(?<date>[0-9-]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The day chosen in words, under the calendar.
    private static readonly Regex ChosenWords = new Regex(
        "id=\"call-back-day\"[^>]*>(?<words>[^<]+)<",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the page loaded by the browser on its own arrives whole, with every part drawn,
    /// this month shown with today marked, no Previous month, Next month going to the next, and no day chosen.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_ShowsThisMonth()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        DateOnly today = Today();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        int undrawn = UndrawnPart.Count(page.Body);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, 0),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), undrawn),
            "The page should arrive whole, its heading unfocused, with nothing left undrawn.");
        Assert.AreEqual(
            (MonthName(today), DayValue(today), "next=/components/calendar?month=" + MonthValue(today.AddMonths(1))),
            (Read(MonthHeading, page.Body, "month"), Read(TodayLink, page.Body, "date"), MonthLinks(page.Body)),
            "This month should be shown with today marked and Next month alone.");
        Assert.AreEqual(
            (string.Empty, "Not set"),
            (Read(ChosenDay, page.Body, "date"), Read(ChosenWords, page.Body, "words")),
            "No day should be chosen.");
    }

    /// <summary>
    /// Integration test to verify that HTMX asking for a day next month gets the card alone, that day chosen and said
    /// in words, and Previous month keeping the day as it goes to this month.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_DayAskedForByHtmx_AnswersTheCardWithItChosen()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        DateOnly today = Today();
        DateOnly day = new DateOnly(today.Year, today.Month, 1).AddMonths(1);

        // Act (When)
        Answer card = await Requests.GetAsync(browser, $"{Address}?day={DayValue(day)}", HtmxRequest.Partial)
            .ConfigureAwait(false);
        string month = Read(MonthHeading, card.Body, "month");
        string chosen = Read(ChosenDay, card.Body, "date");
        string links = $"previous=/components/calendar?day={DayValue(day)}&amp;month={MonthValue(today)},"
            + $"next=/components/calendar?day={DayValue(day)}&amp;month={MonthValue(day.AddMonths(1))}";

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, false, MonthName(day), DayValue(day)),
            (card.Status, Html.IsWholePage(card.Body), month, chosen),
            "HTMX should get the card alone, at the day's month, with the day chosen.");
        Assert.AreEqual(
            (DayName(day), links),
            (Read(ChosenWords, card.Body, "words"), MonthLinks(card.Body)),
            "The day should be said in words, and both month links keep it.");
    }

    /// <summary>
    /// Integration test to verify that a month past the last that can be shown shows the last, with no Next month.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_MonthPastTheLast_ShowsTheLast()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();
        DateOnly last = Today().AddMonths(11);

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address + "?month=2999-01", HtmxRequest.None)
            .ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (
                HttpStatusCode.OK,
                MonthName(last),
                "previous=/components/calendar?month=" + MonthValue(last.AddMonths(-1))),
            (page.Status, Read(MonthHeading, page.Body, "month"), MonthLinks(page.Body)),
            "The last month should be shown, with Previous month alone.");
    }

    /// <summary>
    /// Browser test to verify that the days of next month, where none is today or chosen, are one stop for Tab, on the
    /// first, that the arrow keys move a week and a day, and that Enter on the day reached swaps the card in with that
    /// day chosen and the keyboard kept on it.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Day_ChosenFromTheKeyboard_KeepsTheKeyboardOnIt()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        DateOnly today = Today();
        DateOnly first = new DateOnly(today.Year, today.Month, 1).AddMonths(1);
        DateOnly target = first.AddDays(8);
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync($"{Address}?month={MonthValue(first)}").ConfigureAwait(false);
            string[] stops = await page.EvaluateAsync<string[]>(
                    "() => [...document.querySelectorAll('[data-calendar-days] a')]"
                    + ".filter((day) => day.tabIndex === 0).map((day) => day.id)")
                .ConfigureAwait(false);
            string tabStops = string.Join(",", stops);

            // Act (When)
            await page.Locator("#day-" + DayValue(first)).FocusAsync().ConfigureAwait(false);
            await page.Keyboard.PressAsync("ArrowDown").ConfigureAwait(false);
            await page.Keyboard.PressAsync("ArrowRight").ConfigureAwait(false);
            string moved = await page.EvaluateAsync<string>("() => document.activeElement?.id ?? ''")
                .ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            try
            {
                PageWaitForFunctionOptions fiveSeconds = new PageWaitForFunctionOptions { Timeout = 5000 };
                await page.WaitForFunctionAsync(
                        $"() => document.getElementById('day-{DayValue(target)}')"
                        + "?.getAttribute('aria-current') === 'date'",
                        null,
                        fiveSeconds)
                    .ConfigureAwait(false);
            }
            catch (TimeoutException)
            {
                // The day was not chosen, which the test reads below and reports.
            }

            string[] left = await page.EvaluateAsync<string[]>(
                    "() => [document.activeElement?.id ?? '', location.search, "
                    + "document.getElementById('call-back-day').textContent]")
                .ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                ("day-" + DayValue(first), "day-" + DayValue(target)),
                (tabStops, moved),
                "The first day alone should be a stop for Tab, and the arrow keys move a week and a day.");
            Assert.AreEqual(
                ("day-" + DayValue(target), $"?day={DayValue(target)}", DayName(target)),
                (left[0], left[1], left[2]),
                "The day should be chosen, in the address and in words, with the keyboard kept on it.");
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
    /// Reads today as the server does, by its clock in local time.
    /// </summary>
    /// <returns>Today.</returns>
    private static DateOnly Today()
    {
        return DateOnly.FromDateTime(DateTime.Now);
    }

    /// <summary>
    /// Writes a month as the page's heading does.
    /// </summary>
    /// <param name="day">A day of the month.</param>
    /// <returns>The month in words, such as "December 2026".</returns>
    private static string MonthName(DateOnly day)
    {
        return day.ToString("MMMM yyyy", CultureInfo.CurrentCulture);
    }

    /// <summary>
    /// Writes a day as the page says it in words.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The day in words, such as "Tuesday 15 December 2026".</returns>
    private static string DayName(DateOnly day)
    {
        return day.ToString("dddd d MMMM yyyy", CultureInfo.CurrentCulture);
    }

    /// <summary>
    /// Writes a month as the query string has it.
    /// </summary>
    /// <param name="day">A day of the month.</param>
    /// <returns>The month, such as <c>2026-12</c>.</returns>
    private static string MonthValue(DateOnly day)
    {
        return day.ToString("yyyy-MM", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Writes a day as the query string and the ids have it.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The day, such as <c>2026-12-15</c>.</returns>
    private static string DayValue(DateOnly day)
    {
        return day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Reads one group of the first match of a pattern.
    /// </summary>
    /// <param name="pattern">The pattern.</param>
    /// <param name="html">The page or the answer.</param>
    /// <param name="group">The group's name.</param>
    /// <returns>The group's value, or an empty string when nothing matches.</returns>
    private static string Read(Regex pattern, string html, string group)
    {
        return pattern.Match(html).Groups[group].Value;
    }

    /// <summary>
    /// Reads the month links: each one's name and where it goes.
    /// </summary>
    /// <param name="html">The page or the answer.</param>
    /// <returns>The links, such as <c>next=/components/calendar?month=2027-01</c>, separated by commas.</returns>
    private static string MonthLinks(string html)
    {
        return string.Join(
            ",",
            MonthLink.Matches(html).Select(static link => $"{link.Groups["name"].Value}={link.Groups["href"].Value}"));
    }

    #endregion Private Methods
}
