namespace HTMX.Test.Unit.Adapter.Customers.Services;

using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Data.Seed;
using HTMX.Adapter.Customers.Entities;
using HTMX.Adapter.Customers.Providers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="AppointmentReferenceProvider"/> class through the
/// services that delete the records appointments name: an appointment on the calendar keeps an organization, a contact or
/// a user, and one that was deleted does not.
/// </summary>
/// <remarks>
/// Draft Distribution, Darcy Dataset and Casey Mockup are archived and named by nothing, so each test restores the one
/// it needs, makes an appointment that names them, and archives them again.
/// </remarks>
[TestClass]
public sealed class AppointmentReferenceTests
{
    private static readonly OrganizationId TestCaseTools = new OrganizationId(10005);
    private static readonly UserId CaseyMockup = new UserId(10002);

    #region Public Methods

    /// <summary>
    /// Unit test to verify that an organization stays while an appointment with it is on the calendar, and goes once
    /// that has been deleted, with the row kept for its Undo.
    /// </summary>
    /// <param name="appointmentDeleted">Whether the appointment is deleted first.</param>
    /// <param name="expected">What should become of the organization's delete.</param>
    [TestMethod]
    [DataRow(false, DeleteOutcome.HasAppointments, DisplayName = "On the calendar")]
    [DataRow(true, DeleteOutcome.Deleted, DisplayName = "Deleted")]
    public async Task DeleteAsync_OrganizationWithAppointment_FollowsTheCalendar(
        bool appointmentDeleted,
        DeleteOutcome expected)
    {
        // Arrange (Given)
        OrganizationStatusRequest status = new OrganizationStatusRequest
        {
            Id = OrganizationSeed.DraftDistribution,
            ChangedBy = UserSeed.DemoUser,
        };
        OrganizationDeleteRequest request = new OrganizationDeleteRequest
        {
            Id = OrganizationSeed.DraftDistribution,
            Version = new VersionNumber(4),
        };
        AppointmentValues values = AppointmentServiceCalls.CreateValues(OrganizationSeed.DraftDistribution);
        DeleteOutcome outcome;
        Appointment? after;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            await AppointmentServiceCalls
                .CallAsync<IOrganizationService, UpdateOutcome>(services, service => service.RestoreAsync(status))
                .ConfigureAwait(false);
            AppointmentId id = await CreateAsync(services, values, appointmentDeleted).ConfigureAwait(false);
            await AppointmentServiceCalls
                .CallAsync<IOrganizationService, UpdateOutcome>(services, service => service.ArchiveAsync(status))
                .ConfigureAwait(false);
            outcome = await AppointmentServiceCalls
                .CallAsync<IOrganizationService, DeleteOutcome>(services, service => service.DeleteAsync(request))
                .ConfigureAwait(false);
            after = await AppointmentServiceCalls.ReadRowAsync(services, id).ConfigureAwait(false);
        }

        // Assert (Then)
        AssertFollows(expected, outcome, after);
    }

    /// <summary>
    /// Unit test to verify that a contact stays while an appointment with them is on the calendar, and goes once that
    /// has been deleted, with the row kept for its Undo.
    /// </summary>
    /// <param name="appointmentDeleted">Whether the appointment is deleted first.</param>
    /// <param name="expected">What should become of the contact's delete.</param>
    [TestMethod]
    [DataRow(false, DeleteOutcome.HasAppointments, DisplayName = "On the calendar")]
    [DataRow(true, DeleteOutcome.Deleted, DisplayName = "Deleted")]
    public async Task DeleteAsync_ContactWithAppointment_FollowsTheCalendar(
        bool appointmentDeleted,
        DeleteOutcome expected)
    {
        // Arrange (Given)
        ContactStatusRequest status = new ContactStatusRequest
        {
            Id = ContactSeed.DarcyDataset,
            ChangedBy = UserSeed.DemoUser,
        };
        ContactDeleteRequest request = new ContactDeleteRequest
        {
            Id = ContactSeed.DarcyDataset,
            Version = new VersionNumber(4),
        };
        AppointmentValues values = AppointmentServiceCalls.CreateValues(TestCaseTools, ContactSeed.DarcyDataset);
        DeleteOutcome outcome;
        Appointment? after;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            await AppointmentServiceCalls
                .CallAsync<IContactService, UpdateOutcome>(services, service => service.RestoreAsync(status))
                .ConfigureAwait(false);
            AppointmentId id = await CreateAsync(services, values, appointmentDeleted).ConfigureAwait(false);
            await AppointmentServiceCalls
                .CallAsync<IContactService, UpdateOutcome>(services, service => service.ArchiveAsync(status))
                .ConfigureAwait(false);
            outcome = await AppointmentServiceCalls
                .CallAsync<IContactService, DeleteOutcome>(services, service => service.DeleteAsync(request))
                .ConfigureAwait(false);
            after = await AppointmentServiceCalls.ReadRowAsync(services, id).ConfigureAwait(false);
        }

        // Assert (Then)
        AssertFollows(expected, outcome, after);
    }

    /// <summary>
    /// Unit test to verify that a user stays while an appointment on the calendar is theirs, and goes once that has been
    /// deleted, with the row kept for its Undo.
    /// </summary>
    /// <param name="appointmentDeleted">Whether the appointment is deleted first.</param>
    /// <param name="expected">What should become of the user's delete.</param>
    [TestMethod]
    [DataRow(false, DeleteOutcome.InUse, DisplayName = "On the calendar")]
    [DataRow(true, DeleteOutcome.Deleted, DisplayName = "Deleted")]
    public async Task DeleteAsync_UserWithAppointment_FollowsTheCalendar(
        bool appointmentDeleted,
        DeleteOutcome expected)
    {
        // Arrange (Given)
        UserStatusRequest status = new UserStatusRequest
        {
            Id = CaseyMockup,
            ChangedBy = UserSeed.DemoUser,
        };
        UserDeleteRequest request = new UserDeleteRequest
        {
            Id = CaseyMockup,
            Version = new VersionNumber(4),
        };
        AppointmentValues values = AppointmentServiceCalls.CreateValues(TestCaseTools, owner: CaseyMockup);
        bool inUse;
        DeleteOutcome outcome;
        Appointment? after;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            await AppointmentServiceCalls
                .CallAsync<IUserService, UpdateOutcome>(services, service => service.RestoreAsync(status))
                .ConfigureAwait(false);
            AppointmentId id = await CreateAsync(services, values, appointmentDeleted).ConfigureAwait(false);
            await AppointmentServiceCalls
                .CallAsync<IUserService, UpdateOutcome>(services, service => service.ArchiveAsync(status))
                .ConfigureAwait(false);
            inUse = await AppointmentServiceCalls
                .CallAsync<IUserService, bool>(services, service => service.IsInUseAsync(CaseyMockup))
                .ConfigureAwait(false);
            outcome = await AppointmentServiceCalls
                .CallAsync<IUserService, DeleteOutcome>(services, service => service.DeleteAsync(request))
                .ConfigureAwait(false);
            after = await AppointmentServiceCalls.ReadRowAsync(services, id).ConfigureAwait(false);
        }

        // Assert (Then)
        Assert.AreEqual(
            !appointmentDeleted,
            inUse,
            "The user should be in use exactly while the appointment is on the calendar.");
        AssertFollows(expected, outcome, after);
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates an appointment, and deletes it again if asked.
    /// </summary>
    /// <param name="services">The started services.</param>
    /// <param name="values">The appointment's values.</param>
    /// <param name="deleted">Whether to delete it.</param>
    /// <returns>The appointment's identifier.</returns>
    private static async Task<AppointmentId> CreateAsync(
        ServiceProvider services,
        AppointmentValues values,
        bool deleted)
    {
        AppointmentId id = await AppointmentServiceCalls.CreateAsync(services, values).ConfigureAwait(false);
        if (deleted)
        {
            await AppointmentServiceCalls.DeleteAsync(services, id).ConfigureAwait(false);
        }

        return id;
    }

    /// <summary>
    /// Checks what became of a delete, and that the appointment's row went only if the record it names did.
    /// </summary>
    /// <param name="expected">What should have become of it.</param>
    /// <param name="outcome">What did.</param>
    /// <param name="after">The appointment's row afterwards.</param>
    private static void AssertFollows(DeleteOutcome expected, DeleteOutcome outcome, Appointment? after)
    {
        Assert.AreEqual(
            expected,
            outcome,
            "Only an appointment on the calendar should keep the record.");
        Assert.AreEqual(
            expected == DeleteOutcome.Deleted,
            after is null,
            "A deleted appointment's row should go with the record it names, and any other should stay.");
    }

    #endregion Private Methods
}
