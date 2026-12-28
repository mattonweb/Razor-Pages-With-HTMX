namespace HTMX.Test.Unit.Application.Web.Pages.Organizations;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Calendar;
using HTMX.Application.Web.Pages.Organizations;
using HTMX.Test.Unit.Application.Web.Pages.Calendar;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="CalendarModel"/> class: whose appointments the tab
/// reads, where its links lead, and what an archived organization's offers.
/// </summary>
[TestClass]
public sealed class CalendarModelTests
{
    #region Private Fields

    // The partial that holds the tab's content.
    private const string Content = "_OrganizationCalendar";

    private static readonly DateOnly Day = new DateOnly(2026, 12, 16);

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the tab reads its own organization's appointments, whatever the address says, and that
    /// the organization is not a filter there is to clear.
    /// </summary>
    [TestMethod]
    public async Task OnGetAsync_AnotherOrganizationInTheAddress_ReadsItsOwn()
    {
        // Arrange (Given)
        StubAppointmentService service = new StubAppointmentService(choices: SampleAppointments.Choices);
        CalendarModel page = CreatePage(service);
        page.View = new CalendarInput { Month = "2027-02", Organization = "Placeholder Logistics" };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        AppointmentCollectionRequest? asked = service.LastRequest();

        // Assert (Then)
        Assert.AreEqual(
            (new OrganizationId(10001), new DateOnly(2027, 2, 1), false),
            (asked?.Organization, page.Card?.Shown.Month, page.Card?.IsFiltered),
            "The tab should show its own organization's month, unfiltered.");
    }

    /// <summary>
    /// Unit test to verify that the tab's links stay on the tab and keep its view, and that its forms are told which tab
    /// to come back to.
    /// </summary>
    [TestMethod]
    public async Task OnGetAsync_AFilteredMonth_LinksStayOnTheTab()
    {
        // Arrange (Given)
        CalendarModel page = CreatePage(new StubAppointmentService(choices: SampleAppointments.Choices));
        page.View = new CalendarInput { Month = "2027-02", Kind = "visit" };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        CalendarCard card = CardOf(page);
        AppointmentLine line = card.LineFor(SampleAppointments.Call(10002, Day, 9));
        string form = Written(card.NewRouteValues(Day));
        string action = Written(card.ActionRouteValues(SampleAppointments.FullCall(10002, Day, 9)));

        // Assert (Then)
        Assert.AreEqual(
            ("/Organizations/Calendar", "#organization", "id=10001&kind=visit&month=2027-02"),
            (card.PageName, card.Target, Written(page.TabValues())),
            "Another view should replace the tab's whole content, whose forms keep the view.");
        Assert.AreEqual(
            ("/Organizations/Calendar", "appointment=10002&id=10001&kind=visit&month=2027-02"),
            (line.Panel.Page, Written(line.Panel.Values)),
            "A line should open its appointment on the tab.");
        Assert.AreEqual(
            (
                "day=2026-12-16&kind=visit&month=2027-02&organizationTab=10001",
                "appointment=10002&id=10002&kind=visit&month=2027-02&organizationTab=10001"),
            (form, action),
            "A form and an action should name the tab, and the action its appointment.");
    }

    /// <summary>
    /// Unit test to verify that an archived organization's tab adds no appointments, since a new one cannot name it.
    /// </summary>
    /// <param name="archived">Whether the organization is archived.</param>
    /// <param name="adds">Whether an appointment can be added.</param>
    [TestMethod]
    [DataRow(false, true, DisplayName = "Active")]
    [DataRow(true, false, DisplayName = "Archived")]
    public async Task OnGetAsync_EachStatus_AddsOnlyToAnActiveOne(bool archived, bool adds)
    {
        // Arrange (Given)
        CalendarModel page = CreatePage(new StubAppointmentService(), archived: archived);

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            adds,
            page.Card?.CanAdd,
            "Only an active organization should take new appointments.");
    }

    /// <summary>
    /// Unit test to verify that the side panel opens the organization's own appointments and no other's, so that one an
    /// edit has given to another organization leaves the tab.
    /// </summary>
    /// <param name="tab">The organization whose tab it is.</param>
    /// <param name="opens">Whether Demo Dairy's appointment opens there.</param>
    [TestMethod]
    [DataRow(10001L, true, DisplayName = "Its own")]
    [DataRow(10003L, false, DisplayName = "Another's")]
    public async Task OnGetAsync_AnAppointment_OpensOnlyOnItsOwnTab(long tab, bool opens)
    {
        // Arrange (Given)
        StubAppointmentService service = new StubAppointmentService(found: SampleAppointments.FullCall(10002, Day, 9));
        CalendarModel page = CreatePage(service, organization: tab);
        page.View = new CalendarInput { Appointment = 10002 };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            opens,
            page.Card?.Opened is not null,
            "The panel should open an appointment only on its own organization's tab.");
    }

    /// <summary>
    /// Unit test to verify that HTMX asking for another view gets the tab's content, with the keyboard left where it is
    /// or, after Clear filters, on the first filter; and that a link to the tab puts it on the heading.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <param name="source">The HX-Source header.</param>
    /// <param name="partial">The partial answered, or <see langword="null"/> for the page.</param>
    /// <param name="filter">Whether the first filter takes the keyboard.</param>
    /// <param name="heading">Whether the heading takes it.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), "a#calendar-next", Content, false, false, DisplayName = "Next month")]
    [DataRow(nameof(HtmxRequest.Partial), "a#calendar-clear-filters", Content, true, false, DisplayName = "Clear filters")]
    [DataRow(nameof(HtmxRequest.Boosted), "", null, false, true, DisplayName = "The tab's link")]
    [DataRow(nameof(HtmxRequest.None), "", null, false, false, DisplayName = "The browser")]
    public async Task OnGetAsync_EachRequest_PutsTheKeyboardWhereItBelongs(
        string kind,
        string source,
        string? partial,
        bool filter,
        bool heading)
    {
        // Arrange (Given)
        CalendarModel page = CreatePage(new StubAppointmentService(), Enum.Parse<HtmxRequest>(kind));
        IHeaderDictionary headers = page.Request.Headers;
        headers["HX-Source"] = source;

        // Act (When)
        IActionResult result = await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            (partial, filter, heading),
            ((result as PartialViewResult)?.ViewName, page.Card?.FilterFocused, page.HeadingFocused),
            "The answer and where the keyboard goes should follow the request.");
    }

    /// <summary>
    /// Unit test to verify that archiving the organization from its Calendar tab keeps the month and the filters, in the
    /// address and in Undo's, and closes the side panel.
    /// </summary>
    [TestMethod]
    public async Task OnPostArchiveAsync_AFilteredMonth_KeepsTheView()
    {
        // Arrange (Given)
        StubAppointmentService service = new StubAppointmentService(found: SampleAppointments.FullCall(10002, Day, 9));
        CalendarModel page = CreatePage(service, HtmxRequest.Partial);
        page.View = new CalendarInput { Month = "2027-02", Kind = "visit", Appointment = 10002 };

        // Act (When)
        await page.OnPostArchiveAsync(CancellationToken.None).ConfigureAwait(false);
        string address = page.Response.Headers["HX-Replace-Url"].ToString();

        // Assert (Then)
        StringAssert.EndsWith(
            address,
            "/10001?kind=visit&month=2027-02",
            "The address should keep the view, without the panel.");
        StringAssert.EndsWith(
            page.Toast?.UndoAction ?? string.Empty,
            "/10001?handler=Restore&kind=visit&month=2027-02",
            "Undo should come back to the same view.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the tab as the framework would for one request.
    /// </summary>
    /// <param name="appointments">The appointment service the tab reads through.</param>
    /// <param name="kind">What sent the request.</param>
    /// <param name="organization">The organization whose tab it is.</param>
    /// <param name="archived">Whether the organization is archived.</param>
    /// <returns>The tab, ready for its handler to run.</returns>
    private static CalendarModel CreatePage(
        StubAppointmentService appointments,
        HtmxRequest kind = HtmxRequest.None,
        long organization = 10001,
        bool archived = false)
    {
        RecordChange change = new RecordChange
        {
            On = new DateTime(2026, 11, 8, 9, 30, 0, DateTimeKind.Utc),
            By = SampleAppointments.DemoUser,
        };
        OrganizationSingleResponse found = new OrganizationSingleResponse
        {
            Id = new OrganizationId(organization),
            Name = new OrganizationName("Demo Dairy"),
            Industry = Industry.Retail,
            Contacts = new RecordCount(0),
            Version = new VersionNumber(1),
            Created = change,
            LastModified = change,
            Archived = archived ? change : null,
        };
        CalendarModel page =
            new CalendarModel(new StubOrganizationService(found), appointments, FormPages.CreateClock())
            {
                Input = new OrganizationPageModel.InputModel { Id = organization },
            };
        FormPages.Prepare(page, kind, "/Organizations/Calendar");
        return page;
    }

    /// <summary>
    /// Gives the card the tab read.
    /// </summary>
    /// <param name="page">The tab, after its handler ran.</param>
    /// <returns>The card.</returns>
    private static CalendarCard CardOf(CalendarModel page)
    {
        return page.Card ?? throw new InvalidOperationException("The tab should have read its card.");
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
