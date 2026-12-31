namespace HTMX.Test.Unit.Application.Web.Pages.Contacts;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Calendar;
using HTMX.Application.Web.Pages.Contacts;
using HTMX.Test.Unit.Application.Web.Pages.Calendar;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="CalendarModel"/> class: whose appointments the tab
/// reads, where its links lead, and when it takes new ones.
/// </summary>
[TestClass]
public sealed class CalendarModelTests
{
    #region Private Fields

    private static readonly DateOnly Day = new DateOnly(2026, 12, 16);

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the tab reads the contact's appointments with every organization, whatever the address
    /// says, since they keep those with one they have left, and that neither is a filter there is to clear.
    /// </summary>
    [TestMethod]
    public async Task OnGetAsync_AnOrganizationInTheAddress_ReadsAllOfTheContacts()
    {
        // Arrange (Given)
        StubAppointmentService service = new StubAppointmentService(choices: SampleAppointments.Choices);
        CalendarModel page = CreatePage(service);
        page.View = new CalendarInput { Month = "2027-02", Organization = "Demo Dairy" };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        AppointmentCollectionRequest? asked = service.LastRequest();

        // Assert (Then)
        Assert.AreEqual(
            (FormPages.Fern.Id, null, new DateOnly(2027, 2, 1), false),
            (asked?.Contact, asked?.Organization, page.Card?.Shown.Month, page.Card?.IsFiltered),
            "The tab should show its own contact's month, unfiltered.");
    }

    /// <summary>
    /// Unit test to verify that the tab's links stay on the tab and keep its view, that its forms are told which tab to
    /// come back to, and that a new appointment's names the contact's organization too.
    /// </summary>
    [TestMethod]
    public async Task OnGetAsync_AFilteredMonth_LinksStayOnTheTab()
    {
        // Arrange (Given)
        CalendarModel page = CreatePage(new StubAppointmentService(choices: SampleAppointments.Choices));
        page.View = new CalendarInput { Month = "2027-02", Kind = "visit" };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);
        CalendarCard card = page.Card ?? throw new InvalidOperationException("The tab should have read its card.");
        AppointmentLine line = card.LineFor(SampleAppointments.Call(10002, Day, 9));
        string form = Written(card.NewRouteValues(Day));
        string action = Written(card.ActionRouteValues(SampleAppointments.FullCall(10002, Day, 9)));

        // Assert (Then)
        Assert.AreEqual(
            ("/Contacts/Calendar", "#contact", "id=10006&kind=visit&month=2027-02"),
            (card.PageName, card.Target, Written(page.TabValues())),
            "Another view should replace the tab's whole content, whose forms keep the view.");
        Assert.AreEqual(
            ("/Contacts/Calendar", "appointment=10002&id=10006&kind=visit&month=2027-02"),
            (line.Panel.Page, Written(line.Panel.Values)),
            "A line should open its appointment on the tab.");
        Assert.AreEqual(
            (
                "contactTab=10006&day=2026-12-16&kind=visit&month=2027-02&organization=Demo Dairy",
                "appointment=10002&contactTab=10006&id=10002&kind=visit&month=2027-02"),
            (form, action),
            "A form and an action should name the tab, and the form the organization it starts with.");
    }

    /// <summary>
    /// Unit test to verify that the tab adds appointments only while a new one can name both the contact and their
    /// organization.
    /// </summary>
    /// <param name="contact">Whether the contact is archived.</param>
    /// <param name="organization">Whether their organization is.</param>
    /// <param name="adds">Whether an appointment can be added.</param>
    [TestMethod]
    [DataRow(false, false, true, DisplayName = "Both active")]
    [DataRow(true, false, false, DisplayName = "The contact archived")]
    [DataRow(false, true, false, DisplayName = "Their organization archived")]
    public async Task OnGetAsync_EachStatus_AddsOnlyWhileBothAreActive(bool contact, bool organization, bool adds)
    {
        // Arrange (Given)
        CalendarModel page = CreatePage(
            new StubAppointmentService(), archived: contact, organizationArchived: organization);

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            adds,
            page.Card?.CanAdd,
            "Only an active contact of an active organization should take new appointments.");
    }

    /// <summary>
    /// Unit test to verify that the side panel opens the contact's own appointments and no other's, not even one with
    /// their organization that names no one, so that one an edit has given to someone else leaves the tab.
    /// </summary>
    /// <param name="isTheirs">Whether the appointment is with the contact.</param>
    [TestMethod]
    [DataRow(true, DisplayName = "Their own")]
    [DataRow(false, DisplayName = "No one's in particular")]
    public async Task OnGetAsync_AnAppointment_OpensOnlyOnItsOwnTab(bool isTheirs)
    {
        // Arrange (Given)
        AppointmentSingleResponse found =
            SampleAppointments.FullCall(10002, Day, 9, isTheirs ? FormPages.Fern : null);
        CalendarModel page = CreatePage(new StubAppointmentService(found: found));
        page.View = new CalendarInput { Appointment = 10002 };

        // Act (When)
        await page.OnGetAsync(CancellationToken.None).ConfigureAwait(false);

        // Assert (Then)
        Assert.AreEqual(
            isTheirs,
            page.Card?.Opened is not null,
            "The panel should open an appointment only on its own contact's tab.");
    }

    /// <summary>
    /// Unit test to verify that archiving the contact from their Calendar tab keeps the month and the filters, in the
    /// address and in Undo's, and closes the side panel.
    /// </summary>
    [TestMethod]
    public async Task OnPostArchiveAsync_AFilteredMonth_KeepsTheView()
    {
        // Arrange (Given)
        AppointmentSingleResponse found = SampleAppointments.FullCall(10002, Day, 9, FormPages.Fern);
        CalendarModel page = CreatePage(new StubAppointmentService(found: found), HtmxRequest.Partial);
        page.View = new CalendarInput { Month = "2027-02", Kind = "visit", Appointment = 10002 };

        // Act (When)
        await page.OnPostArchiveAsync(CancellationToken.None).ConfigureAwait(false);
        string address = page.Response.Headers["HX-Replace-Url"].ToString();

        // Assert (Then)
        StringAssert.EndsWith(
            address,
            "/10006?kind=visit&month=2027-02",
            "The address should keep the view, without the panel.");
        StringAssert.EndsWith(
            page.Toast?.UndoAction ?? string.Empty,
            "/10006?handler=Restore&kind=visit&month=2027-02",
            "Undo should come back to the same view.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the tab of Fern O'Footnote, of Demo Dairy, as the framework would for one request.
    /// </summary>
    /// <param name="appointments">The appointment service the tab reads through.</param>
    /// <param name="kind">What sent the request.</param>
    /// <param name="archived">Whether the contact is archived.</param>
    /// <param name="organizationArchived">Whether their organization is.</param>
    /// <returns>The tab, ready for its handler to run.</returns>
    private static CalendarModel CreatePage(
        StubAppointmentService appointments,
        HtmxRequest kind = HtmxRequest.None,
        bool archived = false,
        bool organizationArchived = false)
    {
        RecordChange change = new RecordChange
        {
            On = new DateTime(2026, 11, 8, 9, 30, 0, DateTimeKind.Utc),
            By = SampleAppointments.DemoUser,
        };
        ContactSingleResponse found = new ContactSingleResponse
        {
            Id = FormPages.Fern.Id,
            Name = FormPages.Fern.Name,
            Organization = new OrganizationReference
            {
                Id = SampleAppointments.DemoDairy.Id,
                Name = SampleAppointments.DemoDairy.Name,
                ArchivedOn = organizationArchived ? change.On : null,
            },
            Version = new VersionNumber(1),
            Created = change,
            LastModified = change,
            Archived = archived ? change : null,
        };
        CalendarModel page =
            new CalendarModel(new StubContactService(found: found), appointments, FormPages.CreateClock())
            {
                Input = new ContactPageModel.InputModel { Id = found.Id.Value },
            };
        FormPages.Prepare(page, kind, "/Contacts/Calendar");
        return page;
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
