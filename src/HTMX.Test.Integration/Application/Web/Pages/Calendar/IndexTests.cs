namespace HTMX.Test.Integration.Application.Web.Pages.Calendar;

using System;
using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains integration tests for the calendar and an appointment's own page: what the browser and HTMX each get, and
/// browser tests that move between months, filter, and open appointments in the side panel by keyboard, with HTMX and
/// without script.
/// </summary>
/// <remarks>
/// The seed puts appointments 10001 to 10004 on the day the application starts, so this month always has them, and its
/// today always has more than its lines: 10001 and 10002 are shown and the other two stand behind the link to the rest.
/// </remarks>
[TestClass]
public sealed class IndexTests : IDisposable
{
    #region Private Fields

    // The calendar's address: this month, with no filter.
    private const string Address = "/calendar";

    // An element that still carries the event-calendar attribute, which the tag helper takes away when it draws a part.
    // Each attribute before it is read whole, its value too, so that no value that names it counts.
    private static readonly Regex UndrawnPart = new Regex(
        "<[a-z]+(?:\\s+[^\\s=>\"]+(?:=\"[^\"]*\")?)*\\s+event-calendar[=\\s/>]",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // An appointment's line: the page it leads to without script, and what HTMX asks for instead.
    private static readonly Regex Line = new Regex(
        "<a id=\"appointment-10001\"(?=[^>]*\\shref=\"(?<href>[^\"]+)\")(?=[^>]*\\shx-get=\"(?<get>[^\"]+)\")"
        + "(?=[^>]*\\shx-push-url=\"true\")[^>]*>",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // Any appointment's line in the month, by the start of its id.
    private static readonly Regex AnyLine = new Regex(
        "<a id=\"appointment-[0-9]+\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The panel: an open dialog, named by its heading, which names what can take the keyboard back.
    private static readonly Regex Panel = new Regex(
        "<dialog open aria-labelledby=\"calendar-panel-heading\" data-side-panel data-opened-by=\"(?<by>[^\"]+)\"",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1));

    // The application, started on the first request with a database of its own and stopped when the test ends.
    private readonly ApplicationFactory _application = new ApplicationFactory();

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Integration test to verify that the calendar arrives whole with nothing left undrawn and no panel, and that an
    /// appointment's line leads to its page, or to its panel with HTMX.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_LoadedByTheBrowser_DrawsTheMonthWithNoPanel()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, Address, HtmxRequest.None).ConfigureAwait(false);
        Match line = Line.Match(page.Body);
        (int Undrawn, bool Panel) drawn = (UndrawnPart.Count(page.Body), Panel.IsMatch(page.Body));

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, false, (0, false)),
            (page.Status, Html.IsWholePage(page.Body), Html.HeadingFocused(page.Body), drawn),
            "The page should arrive whole, with nothing left undrawn and no panel.");
        Assert.AreEqual(
            ("/calendar/10001", "/calendar?appointment=10001"),
            (line.Groups["href"].Value, line.Groups["get"].Value),
            "A line should lead to the appointment's page, or its panel with HTMX.");
    }

    /// <summary>
    /// Integration test to verify that HTMX gets the card alone, with the panel open on the appointment its address
    /// names and the close link taking the keyboard.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_AppointmentSentByHtmx_AnswersTheCardWithItsPanel()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer card = await Requests.GetAsync(browser, $"{Address}?appointment=10004", HtmxRequest.Partial)
            .ConfigureAwait(false);
        string openers = Panel.Match(card.Body).Groups["by"].Value;
        bool closeFocused = Html.Focused(card.Body, "calendar-panel-close");

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, "HX-Request-Type", false),
            (card.Status, card.Headers["Vary"], Html.IsWholePage(card.Body)),
            "HTMX should get the card alone, varying by HX-Request-Type.");
        Assert.AreEqual(
            (true, true),
            (openers.StartsWith("appointment-10004 more-", StringComparison.Ordinal), closeFocused),
            "The panel should name the line and its day's link, and its close link should take the keyboard.");
    }

    /// <summary>
    /// Integration test to verify that a filter leaves out what it does not match, and that a name nobody has leaves
    /// everything in and says so.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_AnOrganization_KeepsOnlyItsAppointments()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer all = await Requests.GetAsync(browser, Address, HtmxRequest.Partial).ConfigureAwait(false);
        Answer dairy = await Requests
            .GetAsync(browser, $"{Address}?organization=demo%20dairy&kind=meeting", HtmxRequest.Partial)
            .ConfigureAwait(false);
        Answer nobody = await Requests.GetAsync(browser, $"{Address}?organization=zzz", HtmxRequest.Partial)
            .ConfigureAwait(false);
        int every = AnyLine.Count(all.Body);
        int kept = AnyLine.Count(dairy.Body);
        bool theirs = dairy.Body.Contains("id=\"appointment-10002\"", StringComparison.Ordinal);
        bool refused = nobody.Body.Contains("The calendar shows every organization.", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (true, false, true),
            (theirs, Line.IsMatch(dairy.Body), kept < every),
            "Only Demo Dairy's meetings should be left.");
        Assert.AreEqual(
            (every, true),
            (AnyLine.Count(nobody.Body), refused),
            "A name nobody has should leave every appointment in, and say so.");
    }

    /// <summary>
    /// Integration test to verify that an appointment's own page shows it, with its title encoded, and that an
    /// identifier no appointment has answers 404.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    public async Task Get_AnAppointmentsPage_ShowsItOrAnswersNotFound()
    {
        // Arrange (Given)
        HttpClient browser = this._application.CreateBrowser();

        // Act (When)
        Answer page = await Requests.GetAsync(browser, $"{Address}/10004", HtmxRequest.None).ConfigureAwait(false);
        Answer missing = await Requests.GetAsync(browser, $"{Address}/99", HtmxRequest.None).ConfigureAwait(false);
        bool named = page.Body.Contains(
            "<h1 tabindex=\"-1\">Proofs &amp; Fern O&#x27;Footnote&#x27;s corrections</h1>",
            StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (HttpStatusCode.OK, true, HttpStatusCode.NotFound, true),
            (page.Status, named, missing.Status, Html.IsWholePage(missing.Body)),
            "The page should show the appointment, and an identifier none has should answer 404 with a page.");
    }

    /// <summary>
    /// Browser test to verify that Next month and Today move the calendar and the address, the keyboard staying on the
    /// link pressed when HTMX swaps the card.
    /// </summary>
    /// <param name="scripting">Which scripts the browser runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task NextAndToday_ByKeyboard_MoveTheCalendar(string scripting)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            DateOnly today = DateOnly.FromDateTime(TimeProvider.System.GetLocalNow().DateTime);
            string next = today.AddMonths(1).ToString("yyyy-MM", CultureInfo.InvariantCulture);
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.FocusAsync("#calendar-next").ConfigureAwait(false);

            // Act (When)
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, $"{Address}?month={next}").ConfigureAwait(false);
            string focused = mode == Scripting.On
                ? await PageWaits.ForFocusAsync(page, "calendar-next").ConfigureAwait(false)
                : "a new page";
            await page.ClickAsync("#calendar-today").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, Address).ConfigureAwait(false);
            await page.Locator("#appointment-10001").WaitForAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                mode == Scripting.On ? "calendar-next" : "a new page",
                focused,
                "The keyboard should stay on Next month, so that it can be pressed again.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify that Enter on a line opens the appointment, in the panel with HTMX and on its own page
    /// without script, and that Escape closes the panel and gives the keyboard back to the line.
    /// </summary>
    /// <param name="scripting">Which scripts the browser runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task Enter_OnALine_OpensTheAppointment(string scripting)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            await page.FocusAsync("#appointment-10001").ConfigureAwait(false);
            string address = mode == Scripting.On ? $"{Address}?appointment=10001" : $"{Address}/10001";
            string heading = mode == Scripting.On ? "#calendar-panel-heading" : "h1";

            // Act (When)
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, address).ConfigureAwait(false);
            string title = await page.TextContentAsync(heading).ConfigureAwait(false) ?? string.Empty;
            string back = "a new page";
            if (mode == Scripting.On)
            {
                await PageWaits.ForFocusAsync(page, "calendar-panel-close").ConfigureAwait(false);
                await page.Keyboard.PressAsync("Escape").ConfigureAwait(false);
                await PageWaits.ForAddressAsync(page, Address).ConfigureAwait(false);
                back = await PageWaits.ForFocusAsync(page, "appointment-10001").ConfigureAwait(false);
            }

            // Assert (Then)
            Assert.AreEqual(
                ("Follow up on the placeholder order", mode == Scripting.On ? "appointment-10001" : "a new page"),
                (title, back),
                "The appointment should open, and closing its panel should put the keyboard back on its line.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify that the link to the rest of a day opens all of it, and that closing an appointment the
    /// month has no room for puts the keyboard on that link, the nearest there is to its line.
    /// </summary>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    public async Task Close_AnAppointmentPastTheLastLine_FocusesItsDaysLink()
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);
            PageLocatorOptions withTheLine = new PageLocatorOptions { Has = page.Locator("#appointment-10001") };
            ILocator today = page.Locator("li", withTheLine).First;
            ILocator more = today.Locator("a[id^=more-]");
            string link = await more.GetAttributeAsync("id").ConfigureAwait(false) ?? string.Empty;

            // Act (When)
            await more.ClickAsync().ConfigureAwait(false);
            await page.ClickAsync("#day-appointment-10004").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, $"{Address}?appointment=10004").ConfigureAwait(false);
            await PageWaits.ForFocusAsync(page, "calendar-panel-close").ConfigureAwait(false);
            await page.Keyboard.PressAsync("Enter").ConfigureAwait(false);
            await PageWaits.ForAddressAsync(page, Address).ConfigureAwait(false);
            string focused = await PageWaits.ForFocusAsync(page, link).ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                link,
                focused,
                "The appointment's line is hidden in the month, so its day's link should take the keyboard.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify that the window stays where it is as the link to the rest of a day opens the panel, and
    /// as the panel closes, on the calendar and on an organization's Calendar tab.
    /// </summary>
    /// <param name="address">The page that holds the calendar.</param>
    /// <param name="opener">The link that opens the panel.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow("/calendar", "a[id^=more-]", DisplayName = "A day, on the calendar")]
    [DataRow("/calendar", "a[id^=appointment-]:visible", DisplayName = "An appointment, on the calendar")]
    [DataRow("/organizations/10003/calendar", "a[id^=appointment-]:visible", DisplayName = "An appointment, on the tab")]
    public async Task Panel_OpenedAndClosedFarDownTheMonth_KeepsTheWindowWhereItIs(string address, string opener)
    {
        // Arrange (Given)
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, Scripting.On).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.SetViewportSizeAsync(1280, 400).ConfigureAwait(false);
            await page.GotoAsync(address).ConfigureAwait(false);
            ILocator link = page.Locator(opener).Last;
            await link.ScrollIntoViewIfNeededAsync().ConfigureAwait(false);
            string id = await link.GetAttributeAsync("id").ConfigureAwait(false) ?? string.Empty;
            double before = await page.EvaluateAsync<double>("() => window.scrollY").ConfigureAwait(false);

            // Act (When)
            await link.ClickAsync().ConfigureAwait(false);
            await PageWaits.ForFocusAsync(page, "calendar-panel-close").ConfigureAwait(false);
            double opened = await page.EvaluateAsync<double>("() => window.scrollY").ConfigureAwait(false);
            await page.ClickAsync("#calendar-panel-close").ConfigureAwait(false);
            await PageWaits.ForFocusAsync(page, id).ConfigureAwait(false);
            double closed = await page.EvaluateAsync<double>("() => window.scrollY").ConfigureAwait(false);

            // Assert (Then)
            Assert.IsGreaterThan(0, before, "The link should be far enough down that the window has scrolled to it.");
            Assert.AreEqual(
                (before, before),
                (opened, closed),
                "The window should stay where it was as the panel opens and as it closes.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
        }
    }

    /// <summary>
    /// Browser test to verify that choosing a person narrows the calendar at once with HTMX, and with Apply when
    /// script is off.
    /// </summary>
    /// <param name="scripting">Which scripts the browser runs, by its name in <see cref="Scripting"/>.</param>
    /// <returns>A task that completes when the test has run.</returns>
    [TestMethod]
    [TestCategory("Browser")]
    [DoNotParallelize]
    [DataRow(nameof(Scripting.On), DisplayName = "With HTMX")]
    [DataRow(nameof(Scripting.Off), DisplayName = "With script off")]
    public async Task ChooseAPerson_InTheFilter_LeavesOnlyTheirs(string scripting)
    {
        // Arrange (Given)
        Scripting mode = Enum.Parse<Scripting>(scripting);
        Uri application = this._application.StartServerForBrowser();
        BrowserSession edge = await BrowserSession.OpenAsync(application, mode).ConfigureAwait(false);
        await using (edge.ConfigureAwait(false))
        {
            IPage page = edge.Page;
            await page.GotoAsync(Address).ConfigureAwait(false);

            // Act (When)
            await page.SelectOptionAsync("#calendar-owner", new SelectOptionValue { Label = "Taylor Dummy" })
                .ConfigureAwait(false);
            if (mode == Scripting.Off)
            {
                await page.ClickAsync("button[type=submit]:has-text('Apply')").ConfigureAwait(false);
            }

            await page.Locator("#calendar-clear-filters").WaitForAsync().ConfigureAwait(false);
            int theirs = await page.Locator("#appointment-10004").CountAsync().ConfigureAwait(false);
            int others = await page.Locator("#appointment-10001").CountAsync().ConfigureAwait(false);

            // Assert (Then)
            Assert.AreEqual(
                (1, 0),
                (theirs, others),
                "Taylor Dummy's appointment should be left, and Demo User's gone.");
            Assert.IsEmpty(
                edge.ConsoleErrors,
                "The console should report no error: " + string.Join(" | ", edge.ConsoleErrors));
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
