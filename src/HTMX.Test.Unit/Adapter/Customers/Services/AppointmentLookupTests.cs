namespace HTMX.Test.Unit.Adapter.Customers.Services;

using System;
using System.Linq;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Data.Seed;
using HTMX.Adapter.Customers.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying what the services say of appointments besides the appointments themselves: whom a
/// calendar can be filtered by, and the latest appointment that keeps an organization or a contact from being deleted.
/// </summary>
[TestClass]
public sealed class AppointmentLookupTests
{
    private static readonly OrganizationId TestCaseTools = new OrganizationId(10005);

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the filters offer the organizations and owners with appointments on the calendar, by
    /// name, archived ones included, and leave out one with none.
    /// </summary>
    [TestMethod]
    public async Task ListChoicesAsync_SeededCalendar_OffersOnlyThoseWithAppointments()
    {
        // Arrange (Given)
        AppointmentChoicesResponse choices;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            choices = await AppointmentServiceCalls
                .CallAsync<IAppointmentService, AppointmentChoicesResponse>(
                    services,
                    static appointments => appointments.ListChoicesAsync())
                .ConfigureAwait(false);
        }

        string[] names = [.. choices.Organizations.Select(static choice => choice.Organization.Name.Value)];
        string[] owners = [.. choices.Owners.Select(static owner => owner.Name.Value)];

        // Assert (Then)
        CollectionAssert.AreEqual(
            names.Distinct().Order().ToArray(),
            names,
            "Each organization should come once, by name.");
        CollectionAssert.AreEqual(
            owners.Distinct().Order().ToArray(),
            owners,
            "Each owner should come once, by name.");
        Assert.AreEqual(
            (true, false, true),
            (names.Contains("Mockup Media"), names.Contains("Draft Distribution"), owners.Contains("Sam Sample")),
            "An archived record with appointments should be offered, and one with none left out.");
    }

    /// <summary>
    /// Unit test to verify that an appointment's form offers active organizations and users alone, by name, and an
    /// organization's own active contacts.
    /// </summary>
    [TestMethod]
    public async Task ListPartyChoicesAsync_SeededRecords_OffersTheActiveOnes()
    {
        // Arrange (Given)
        AppointmentPartyChoicesResponse choices;
        ContactReference[] contacts;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            choices = await AppointmentServiceCalls
                .CallAsync<IAppointmentService, AppointmentPartyChoicesResponse>(
                    services,
                    static appointments => appointments.ListPartyChoicesAsync())
                .ConfigureAwait(false);
            contacts = await AppointmentServiceCalls
                .CallAsync<IAppointmentService, ContactReference[]>(
                    services,
                    static appointments => appointments.ListContactChoicesAsync(new OrganizationId(10003)))
                .ConfigureAwait(false);
        }

        string[] names = [.. choices.Organizations.Select(static choice => choice.Organization.Name.Value)];
        string[] owners = [.. choices.Owners.Select(static owner => owner.Name.Value)];
        (bool, bool, bool, bool) offered = (
            names.Contains("Mockup Media"),
            names.Contains("Demo Dairy Co."),
            owners.Contains("Casey Mockup"),
            owners.Contains("Demo User"));
        string[] people = [.. contacts.Select(static contact => contact.Name.Value)];

        // Assert (Then)
        Assert.AreEqual(
            (false, true, false, true),
            offered,
            "Only active records should be offered.");
        CollectionAssert.AreEqual(
            names.Order().ToArray(),
            names,
            "The organizations should come by name.");
        Assert.IsTrue(
            people.Contains("Imogen Instance") && Array.TrueForAll(contacts, static one => one.ArchivedOn is null),
            "The organization's active contacts should be offered.");
    }

    /// <summary>
    /// Unit test to verify that an organization and its contact name the latest appointment with them, wherever they
    /// are read, and none once it has been deleted.
    /// </summary>
    /// <param name="deleted">Whether the appointment is deleted first.</param>
    [TestMethod]
    [DataRow(false, DisplayName = "On the calendar")]
    [DataRow(true, DisplayName = "Deleted")]
    public async Task FindAsync_ContactWithAppointment_NamesTheLatest(bool deleted)
    {
        // Arrange (Given)
        ContactStatusRequest status = new ContactStatusRequest
        {
            Id = ContactSeed.DarcyDataset,
            ChangedBy = UserSeed.DemoUser,
        };
        AppointmentValues values = AppointmentServiceCalls.CreateValues(TestCaseTools, ContactSeed.DarcyDataset);
        ContactCollectionRequest contacts = new ContactCollectionRequest
        {
            Organization = TestCaseTools,
            Sort = ContactSortColumn.Name,
            Direction = SortDirection.Ascending,
            PageSize = new PageSize(100),
        };
        AppointmentId id;
        OrganizationSingleResponse? organization;
        ContactSingleResponse? contact;
        ContactCollectionResponse list;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            await AppointmentServiceCalls
                .CallAsync<IContactService, UpdateOutcome>(services, service => service.RestoreAsync(status))
                .ConfigureAwait(false);
            id = await AppointmentServiceCalls.CreateAsync(services, values).ConfigureAwait(false);
            if (deleted)
            {
                await AppointmentServiceCalls.DeleteAsync(services, id).ConfigureAwait(false);
            }

            organization = await AppointmentServiceCalls
                .CallAsync<IOrganizationService, OrganizationSingleResponse?>(
                    services,
                    static service => service.FindAsync(TestCaseTools))
                .ConfigureAwait(false);
            contact = await AppointmentServiceCalls
                .CallAsync<IContactService, ContactSingleResponse?>(
                    services,
                    static service => service.FindAsync(ContactSeed.DarcyDataset))
                .ConfigureAwait(false);
            list = await AppointmentServiceCalls
                .CallAsync<IContactService, ContactCollectionResponse>(
                    services,
                    service => service.ListAsync(contacts))
                .ConfigureAwait(false);
        }

        AppointmentReference? latest = contact?.LatestAppointment;
        AppointmentReference? listed = list.Items
            .Single(static summary => summary.Id == ContactSeed.DarcyDataset)
            .LatestAppointment;

        // Assert (Then)
        Assert.AreEqual(
            deleted ? (null, null, null) : (id, AppointmentServiceCalls.At(1, 9, 0), "Testcase Tools"),
            (latest?.Id, latest?.StartsAt, latest?.Organization.Value),
            "The contact should name the appointment, its time and its organization, while it is on the calendar.");
        Assert.AreEqual(
            latest,
            listed,
            "The organization's list of contacts should name the same one.");
        Assert.AreEqual(
            !deleted,
            organization?.LatestAppointment?.Id == id,
            "The organization should name the latest appointment with it, which is this one until it is deleted.");
    }

    #endregion Public Methods
}
