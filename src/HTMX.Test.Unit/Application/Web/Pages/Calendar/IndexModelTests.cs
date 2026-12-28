namespace HTMX.Test.Unit.Application.Web.Pages.Calendar;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Calendar;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Time.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ComboSuggestions = HTMX.Application.Web.Pages.Components.ComboBox.ComboSuggestions;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the calendar, which reads the
/// month, the filters and the panel from its query string, and answers HTMX with the card alone.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Private Fields

    // The server's clock in every test: Saturday 12 December 2026, in universal time.
    private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 12, 10, 0, 0, TimeSpan.Zero);

    // The day in the month with appointments.
    private static readonly DateOnly Busy = new DateOnly(2026, 12, 16);

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the calendar shows the month its query string names, else the open day's, else
    /// this one.
    /// </summary>
    /// <param name="month">The query string's month, or <see langword="null"/>.</param>
    /// <param name="day">The query string's day, or <see langword="null"/>.</param>
    /// <param name="shown">The month shown.</param>
    [TestMethod]
    [DataRow(null, null, "2026-12", DisplayName = "None named, this month")]
    [DataRow("2025-02", null, "2025-02", DisplayName = "A month named")]
    [DataRow(null, "2027-03-04", "2027-03", DisplayName = "Only a day, its month")]
    [DataRow("2027-02", "2027-03-01", "2027-02", DisplayName = "Both, the month")]
    [DataRow("May", null, "2026-12", DisplayName = "Not a month, this one")]
    [DataRow("2150-01", null, "2026-12", DisplayName = "Past the last, this one")]
    public async Task OnGetAsync_AMonth_ShowsIt(string? month, string? day, string shown)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubAppointmentService());
        page.Input = new CalendarInput { Month = month, Day = day };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        CalendarCard card = CardOf(page);

        // Assert (Then)
        Assert.AreEqual(
            shown,
            card.Shown.Month.ToString("yyyy-MM", CultureInfo.InvariantCulture),
            "The calendar should show the month named, or the nearest thing to one.");
    }

    /// <summary>
    /// Unit test to verify that the calendar asks for every day it draws, the neighboring months' days included, and
    /// for the kind, owner and organization its query string names.
    /// </summary>
    [TestMethod]
    public async Task OnGetAsync_EveryFilter_AsksForTheWeeksItDraws()
    {
        // Arrange (Given)
        StubAppointmentService service = new StubAppointmentService(choices: SampleAppointments.Choices);
        IndexModel page = CreatePage(service);
        page.Input = new CalendarInput { Kind = "call", Owner = 10001, Organization = "demo dairy" };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        CalendarCard card = CardOf(page);
        AppointmentCollectionRequest? asked = service.LastRequest();
        OfficePeriod drawn = new OfficePeriod(
            new OfficeTime(card.Days[0].Date.ToDateTime(TimeOnly.MinValue)),
            new OfficeTime(card.Days[card.Days.Count - 1].Date.AddDays(1).ToDateTime(TimeOnly.MinValue)));

        // Assert (Then)
        Assert.AreEqual(
            (drawn, AppointmentKind.Call, new UserId(10001), new OrganizationId(10001)),
            (asked?.Period, asked?.Kind, asked?.Owner, asked?.Organization),
            "The calendar should ask for the days it draws, with every filter.");
        Assert.AreEqual(
            (35, true),
            (card.Days.Count, card.IsFiltered),
            "December 2026 takes five whole weeks, and a filtered calendar should say it is.");
    }

    /// <summary>
    /// Unit test to verify that a filter naming nothing there is leaves every appointment in, and that an organization
    /// nobody has says so.
    /// </summary>
    [TestMethod]
    public async Task OnGetAsync_FiltersThatNameNothing_ShowEverything()
    {
        // Arrange (Given)
        StubAppointmentService service = new StubAppointmentService(choices: SampleAppointments.Choices);
        IndexModel page = CreatePage(service);
        page.Input = new CalendarInput { Kind = "party", Owner = 99, Organization = "zzz" };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        CalendarCard card = CardOf(page);
        AppointmentCollectionRequest? asked = service.LastRequest();
        bool refused = card.OrganizationMatch.Refusal is not null;

        // Assert (Then)
        Assert.AreEqual(
            (null, null, null, true, true),
            (asked?.Kind, asked?.Owner, asked?.Organization, refused, card.IsFiltered),
            "Nothing should be left out, the text should be refused, and Clear filters should be offered.");
    }

    /// <summary>
    /// Unit test to verify that each appointment is on the day it starts, today is marked, and the count leaves out the
    /// neighboring months' days.
    /// </summary>
    [TestMethod]
    public async Task OnGetAsync_Appointments_AreOnTheirDays()
    {
        // Arrange (Given)
        AppointmentSummary[] appointments =
        [
            SampleAppointments.Call(10001, new DateOnly(2026, 12, 1).AddDays(-1), 9),
            SampleAppointments.Call(10002, Busy, 9),
            SampleAppointments.Call(10003, Busy, 11),
        ];
        IndexModel page = CreatePage(new StubAppointmentService(appointments));

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        CalendarCard card = CardOf(page);
        AppointmentDay busy = card.Days.Single(static day => day.Date == Busy);
        AppointmentDay today = card.Days.Single(static day => day.IsToday);

        // Assert (Then)
        Assert.AreEqual(
            (2, 2, new DateOnly(2026, 12, 12)),
            (card.Count, busy.Appointments.Count, today.Date),
            "Two appointments are in the month, both on their day, and today should be the clock's.");
    }

    /// <summary>
    /// Unit test to verify that an appointment or a day in the query string opens in the panel, the appointment first,
    /// and that one that is not there opens nothing.
    /// </summary>
    /// <param name="appointment">The appointment named, or zero for none.</param>
    /// <param name="day">The day named, or <see langword="null"/>.</param>
    /// <param name="opened">What should open: the appointment, the day or nothing.</param>
    [TestMethod]
    [DataRow(10002, null, "appointment", DisplayName = "An appointment")]
    [DataRow(0, "2026-12-16", "day", DisplayName = "A day")]
    [DataRow(10002, "2026-12-16", "appointment", DisplayName = "Both, the appointment")]
    [DataRow(99, null, "nothing", DisplayName = "An appointment that is not there")]
    [DataRow(0, "2026-02-01", "nothing", DisplayName = "A day the month does not draw")]
    public async Task OnGetAsync_APanel_OpensWhatIsNamed(long appointment, string? day, string opened)
    {
        // Arrange (Given)
        StubAppointmentService service =
            new StubAppointmentService(found: SampleAppointments.FullCall(10002, Busy, 9));
        IndexModel page = CreatePage(service);
        page.Input = new CalendarInput
        {
            Month = "2026-12",
            Appointment = appointment == 0 ? null : appointment,
            Day = day,
        };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        CalendarCard card = CardOf(page);

        // Assert (Then)
        Assert.AreEqual(
            (opened == "appointment", opened == "day"),
            (card.Opened is not null, card.OpenedDay is not null),
            "The panel should open what the address names, and only that.");
    }

    /// <summary>
    /// Unit test to verify that HTMX asking for the card gets it alone, with the first filter focused only after Clear
    /// filters, which has gone; and that any other request gets the whole page, its heading focused when HTMX sent it.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <param name="source">The HX-Source header.</param>
    /// <param name="partial">Whether the card should come alone.</param>
    /// <param name="filter">Whether the first filter should take the keyboard.</param>
    /// <param name="heading">Whether the heading should take it.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), "a#calendar-next", true, false, false, DisplayName = "Next month")]
    [DataRow(nameof(HtmxRequest.Partial), "a#calendar-clear-filters", true, true, false, DisplayName = "Clear filters")]
    [DataRow(nameof(HtmxRequest.Boosted), "", false, false, true, DisplayName = "A link elsewhere")]
    [DataRow(nameof(HtmxRequest.None), "", false, false, false, DisplayName = "The browser")]
    public async Task OnGetAsync_EachRequest_AnswersTheCardOrThePage(
        string kind,
        string source,
        bool partial,
        bool filter,
        bool heading)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubAppointmentService(), Enum.Parse<HtmxRequest>(kind));
        IHeaderDictionary headers = page.Request.Headers;
        headers["HX-Source"] = source;

        // Act (When)
        IActionResult result = await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        CalendarCard card = CardOf(page);
        string vary = page.Response.Headers.Vary.ToString();

        // Assert (Then)
        Assert.AreEqual(
            (partial ? IndexModel.ChangedPartial : null, "HX-Request-Type", filter, heading),
            ((result as PartialViewResult)?.ViewName, vary, card.FilterFocused, page.HeadingFocused),
            "The answer, what it varies by and where the keyboard goes should follow the request.");
    }

    /// <summary>
    /// Unit test to verify that the organization field's suggestions are the organizations with appointments.
    /// </summary>
    [TestMethod]
    public async Task OnGetSuggestAsync_SomeText_SuggestsTheOrganizationsWithAppointments()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubAppointmentService(choices: SampleAppointments.Choices));
        page.Input = new CalendarInput { Organization = "dai" };

        // Act (When)
        IActionResult result = await page.OnGetSuggestAsync(CancellationToken.None).ConfigureAwait(false);
        PartialViewResult? partial = result as PartialViewResult;
        ComboSuggestions? suggestions = partial?.Model as ComboSuggestions;
        string names = string.Join(", ", suggestions?.Options.Select(static option => option.Name) ?? []);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.SuggestionsPartial, "Demo Dairy"),
            (partial?.ViewName, names),
            "The combo box's own suggestions should come back, with the organization that matches.");
    }

    /// <summary>
    /// Unit test to verify that each link keeps the rest of the view: another month and another kind keep the filters,
    /// clearing them keeps the month, and a line's address adds its appointment.
    /// </summary>
    [TestMethod]
    public async Task RouteValues_AFilteredMonth_KeepTheRestOfTheView()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(new StubAppointmentService(choices: SampleAppointments.Choices));
        page.Input = new CalendarInput { Month = "2027-02", Kind = "visit", Owner = 10001 };
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        CalendarCard card = CardOf(page);

        // Act (When)
        string today = Written(card.MonthRouteValues(null));
        string anyKind = Written(card.KindRouteValues(null));
        string cleared = Written(card.UnfilteredRouteValues());
        string organization = Written(card.OrganizationRouteValues("Demo Dairy"));
        string day = Written(card.DayRouteValues(new DateOnly(2027, 2, 3)));
        AppointmentLine line = card.LineFor(SampleAppointments.Call(10002, Busy, 9), "day-");

        // Assert (Then)
        Assert.AreEqual(
            ("kind=visit&owner=10001", "month=2027-02&owner=10001", "month=2027-02"),
            (today, anyKind, cleared),
            "This month should be left out of the address, and each link should change only its own part.");
        Assert.AreEqual(
            (
                "kind=visit&month=2027-02&organization=Demo Dairy&owner=10001",
                "day=2027-02-03&kind=visit&month=2027-02&owner=10001"),
            (organization, day),
            "A name and a day should be added to the view.");
        Assert.AreEqual(
            ("day-appointment-10002", "/Calendar/Index?appointment=10002&kind=visit&month=2027-02&owner=10001", false),
            (line.Id, page.Url.Page(line.Panel.Page, line.Panel.Values), line.IsCurrent),
            "A line should open its appointment over the same view.");
    }

    /// <summary>
    /// Unit test to verify that a panel names what can take the keyboard back: the appointment's line, and its day's
    /// link to the rest, for when the month has no room for the line.
    /// </summary>
    [TestMethod]
    public void OpenersOf_AnAppointment_NamesItsLineThenItsDaysLink()
    {
        // Arrange (Given)
        AppointmentSingleResponse opened = SampleAppointments.FullCall(10002, Busy, 9);

        // Act (When)
        string openers = CalendarCard.OpenersOf(opened);

        // Assert (Then)
        Assert.AreEqual(
            "appointment-10002 more-2026-12-16",
            openers,
            "The line should come first, then the day's link.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the page as the framework would for one request.
    /// </summary>
    /// <param name="service">The appointment service the page reads through.</param>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(StubAppointmentService service, HtmxRequest kind = HtmxRequest.None)
    {
        FakeTimeProvider clock = new FakeTimeProvider(Now);
        clock.SetLocalTimeZone(TimeZoneInfo.Utc);
        PageContext context = PageRequests.Create(kind, "/Calendar/Index");
        return new IndexModel(service, clock)
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            Url = new StubUrlHelper(context),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    /// <summary>
    /// Gives the card the page read.
    /// </summary>
    /// <param name="page">The page, after its handler ran.</param>
    /// <returns>The card.</returns>
    private static CalendarCard CardOf(IndexModel page)
    {
        return page.Card ?? throw new InvalidOperationException("The page should have read its card.");
    }

    /// <summary>
    /// Writes a link's route values as a query string, in the order of their names.
    /// </summary>
    /// <param name="values">The route values.</param>
    /// <returns>The query string.</returns>
    private static string Written(Dictionary<string, string> values)
    {
        IEnumerable<string> pairs = values
            .OrderBy(static value => value.Key, StringComparer.Ordinal)
            .Select(static value => $"{value.Key}={value.Value}");
        return string.Join('&', pairs);
    }

    #endregion Private Methods
}
