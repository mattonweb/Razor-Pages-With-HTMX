namespace HTMX.Test.Unit.Adapter.Customers.Services;

using System;
using System.Linq;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Data.Seed;
using HTMX.Adapter.Customers.Entities;
using HTMX.Test.Unit.Adapter.Customers.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the appointment service behind <see cref="IAppointmentService"/>,
/// over a seeded in-memory database: the appointments in a period, one appointment, and creating, changing, deleting and
/// restoring one.
/// </summary>
[TestClass]
public sealed class AppointmentServiceTests
{
    private static readonly OrganizationId DemoDairy = new OrganizationId(10001);
    private static readonly ContactId HadleyHandout = new ContactId(10007);

    #region Public Methods

    /// <summary>
    /// Unit test to verify that a period holds what overlaps it, not only what starts in it, and that times that only
    /// touch do not overlap, since an end is exclusive. The appointment is from 9:00 to 10:00.
    /// </summary>
    /// <param name="fromHour">The hour the period starts.</param>
    /// <param name="fromMinute">The minute it starts.</param>
    /// <param name="untilHour">The hour the period ends.</param>
    /// <param name="untilMinute">The minute it ends.</param>
    /// <param name="expected">How many appointments the period should hold.</param>
    [TestMethod]
    [DataRow(0, 0, 23, 0, 1, DisplayName = "Around it")]
    [DataRow(9, 15, 9, 30, 1, DisplayName = "Inside it")]
    [DataRow(9, 30, 11, 0, 1, DisplayName = "From the middle of it")]
    [DataRow(8, 0, 9, 1, 1, DisplayName = "Into its first minute")]
    [DataRow(8, 0, 9, 0, 0, DisplayName = "Until it starts")]
    [DataRow(10, 0, 11, 0, 0, DisplayName = "From when it ends")]
    public async Task ListAsync_EachPeriod_ReturnsWhatOverlapsIt(
        int fromHour,
        int fromMinute,
        int untilHour,
        int untilMinute,
        int expected)
    {
        // Arrange (Given)
        AppointmentCollectionRequest request = new AppointmentCollectionRequest
        {
            Period = new OfficePeriod(
                AppointmentServiceCalls.At(1, fromHour, fromMinute),
                AppointmentServiceCalls.At(1, untilHour, untilMinute)),
        };
        AppointmentSummary[] found;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            await AppointmentServiceCalls
                .CreateAsync(services, AppointmentServiceCalls.CreateValues(DemoDairy))
                .ConfigureAwait(false);
            found = await ListAsync(services, request).ConfigureAwait(false);
        }

        // Assert (Then)
        Assert.HasCount(
            expected,
            found,
            "The period should hold exactly the appointments that overlap it.");
    }

    /// <summary>
    /// Unit test to verify that a month comes earliest first, whatever order its appointments were made in.
    /// </summary>
    [TestMethod]
    public async Task ListAsync_SeededMonth_ReturnsTheEarliestFirst()
    {
        // Arrange (Given)
        AppointmentCollectionRequest request = CreateNovember();
        AppointmentSummary[] found;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            found = await ListAsync(services, request).ConfigureAwait(false);
        }

        DateTime[] starts = [.. found.Select(static appointment => appointment.Period.Start.Value)];

        // Assert (Then)
        Assert.IsNotEmpty(
            found,
            "November should have appointments.");
        CollectionAssert.AreEqual(
            starts.Order().ToArray(),
            starts,
            "The appointments should be in the order they start.");
    }

    /// <summary>
    /// Unit test to verify that the filters keep one kind, one organization and one owner's appointments, together as
    /// well as alone.
    /// </summary>
    [TestMethod]
    public async Task ListAsync_KindOrganizationAndOwner_KeepsOnlyTheirs()
    {
        // Arrange (Given)
        AppointmentCollectionRequest request = CreateNovember(
            AppointmentKind.Call,
            OrganizationSeed.PlaceholderLogistics,
            UserSeed.DemoUser);
        AppointmentSummary[] all;
        AppointmentSummary[] found;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            all = await ListAsync(services, CreateNovember()).ConfigureAwait(false);
            found = await ListAsync(services, request).ConfigureAwait(false);
        }

        AppointmentId[] expected =
        [
            .. all
                .Where(static appointment => appointment.Kind == AppointmentKind.Call)
                .Where(static appointment => appointment.Organization.Id == OrganizationSeed.PlaceholderLogistics)
                .Where(static appointment => appointment.Owner.Id == UserSeed.DemoUser)
                .Select(static appointment => appointment.Id),
        ];

        // Assert (Then)
        CollectionAssert.Contains(
            expected,
            AppointmentSeed.PlaceholderOrder,
            "Demo User's call to Placeholder Logistics should be one of them.");
        CollectionAssert.AreEqual(
            expected,
            found.Select(static appointment => appointment.Id).ToArray(),
            "The filters should keep what all three match.");
    }

    /// <summary>
    /// Unit test to verify that naming a contact keeps their appointments alone, leaving out those with others of their
    /// organization and those with no one in particular.
    /// </summary>
    [TestMethod]
    public async Task ListAsync_AContact_KeepsOnlyTheirs()
    {
        // Arrange (Given)
        AppointmentCollectionRequest request = CreateNovember(contact: ContactSeed.AinsleyArchetype);
        AppointmentSummary[] all;
        AppointmentSummary[] found;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            all = await ListAsync(services, CreateNovember()).ConfigureAwait(false);
            found = await ListAsync(services, request).ConfigureAwait(false);
        }

        AppointmentId[] expected =
        [
            .. all
                .Where(static appointment => appointment.Contact?.Id == ContactSeed.AinsleyArchetype)
                .Select(static appointment => appointment.Id),
        ];

        // Assert (Then)
        CollectionAssert.Contains(
            expected,
            AppointmentSeed.PlaceholderOrder,
            "The call to Ainsley Archetype should be one of theirs.");
        CollectionAssert.AreEqual(
            expected,
            found.Select(static appointment => appointment.Id).ToArray(),
            "Only the contact's own appointments should be kept.");
    }

    /// <summary>
    /// Unit test to verify that one appointment comes with its values, the records it names, and who created and last
    /// changed it.
    /// </summary>
    [TestMethod]
    public async Task FindAsync_PlaceholderOrder_ReturnsEveryValue()
    {
        // Arrange (Given)
        AppointmentSingleResponse? found;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            found = await FindAsync(services, AppointmentSeed.PlaceholderOrder).ConfigureAwait(false);
        }

        // Assert (Then)
        Assert.IsNotNull(
            found,
            "The first appointment should be found.");
        Assert.AreEqual(
            ("Follow up on the placeholder order", AppointmentKind.Call, 1),
            (found.Title.Value, found.Kind, found.Version.Value),
            "The appointment should have its title, its kind and its version.");
        Assert.AreEqual(
            ("Placeholder Logistics", "Ainsley Archetype", "Demo User"),
            (found.Organization.Name.Value, found.Contact?.Name.Value, found.Owner.Name.Value),
            "The appointment should name its organization, its contact and its owner.");
        Assert.AreEqual(
            (TestDatabase.StartedOn.AddDays(-2), UserSeed.DemoUser),
            (found.Created.On, found.LastModified.By.Id),
            "The appointment should say when it was created and who changed it last.");
    }

    /// <summary>
    /// Unit test to verify that an appointment whose organization or owner was archived after it was made says so, for
    /// the calendar to mark it, and that one with no contact is still found.
    /// </summary>
    [TestMethod]
    public async Task FindAsync_PartiesArchivedSince_SaysWhenTheyWere()
    {
        // Arrange (Given)
        AppointmentSingleResponse? mockupMedia;
        AppointmentSingleResponse? samSample;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            mockupMedia = await FindAsync(services, AppointmentSeed.MockupMediaMeeting).ConfigureAwait(false);
            samSample = await FindAsync(services, AppointmentSeed.SamSampleVisit).ConfigureAwait(false);
        }

        // Assert (Then)
        Assert.IsNotNull(
            mockupMedia?.Organization.ArchivedOn,
            "Mockup Media should be marked as archived.");
        Assert.IsNotNull(
            samSample?.Owner.ArchivedOn,
            "Sam Sample should be marked as archived.");
        Assert.IsNull(
            samSample.Contact,
            "Sam Sample's visit should be with no one in particular.");
    }

    /// <summary>
    /// Unit test to verify that a new appointment is saved at version 1, created and last changed now by whoever sent
    /// it, with an identifier after the seed's.
    /// </summary>
    [TestMethod]
    public async Task CreateAsync_EveryRuleKept_SavesTheFirstVersion()
    {
        // Arrange (Given)
        AppointmentValues values = AppointmentServiceCalls.CreateValues(DemoDairy, HadleyHandout, UserSeed.TaylorDummy);
        Appointment? after;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            AppointmentId id = await AppointmentServiceCalls.CreateAsync(services, values).ConfigureAwait(false);
            after = await AppointmentServiceCalls.ReadRowAsync(services, id).ConfigureAwait(false);
        }

        // Assert (Then)
        Assert.IsNotNull(
            after,
            "The appointment should be in the database.");
        Assert.AreEqual(
            (values.Title, values.Kind, values.Period.Start, values.Period.End),
            (after.Title, after.Kind, after.StartsAt, after.EndsAt),
            "The row should hold the title, the kind and the times sent.");
        Assert.AreEqual(
            (values.Organization, values.Contact, values.Owner),
            (after.OrganizationId, after.ContactId, after.OwnerId),
            "The row should name the records sent.");
        Assert.AreEqual(
            (1, TestDatabase.StartedOn, UserSeed.DemoUser, TestDatabase.StartedOn, UserSeed.DemoUser),
            (after.Version.Value, after.CreatedOn, after.CreatedBy, after.LastModifiedOn, after.LastModifiedBy),
            "Demo User should have created version 1 now.");
    }

    /// <summary>
    /// Unit test to verify that a new appointment the rules refuse is answered with the first rule it breaks. An end at
    /// midnight is already the next day.
    /// </summary>
    /// <param name="organization">The organization's identifier.</param>
    /// <param name="contact">The contact's identifier, if any.</param>
    /// <param name="owner">The owner's identifier.</param>
    /// <param name="endDay">The day in March it ends.</param>
    /// <param name="expected">What should become of the request.</param>
    [TestMethod]
    [DataRow(10001L, null, 10001L, 2, AppointmentOutcome.SpansDays, DisplayName = "Ends at midnight")]
    [DataRow(10009L, null, 10001L, 1, AppointmentOutcome.OrganizationUnavailable, DisplayName = "Archived organization")]
    [DataRow(99999L, null, 10001L, 1, AppointmentOutcome.OrganizationUnavailable, DisplayName = "No such organization")]
    [DataRow(10005L, 10004L, 10001L, 1, AppointmentOutcome.ContactUnavailable, DisplayName = "Archived contact")]
    [DataRow(10001L, 10001L, 10001L, 1, AppointmentOutcome.ContactUnavailable, DisplayName = "Another organization's contact")]
    [DataRow(10001L, null, 10009L, 1, AppointmentOutcome.OwnerUnavailable, DisplayName = "Archived owner")]
    public async Task CreateAsync_RuleBroken_SavesNothing(
        long organization,
        long? contact,
        long owner,
        int endDay,
        AppointmentOutcome expected)
    {
        // Arrange (Given)
        AppointmentCreateRequest request = new AppointmentCreateRequest
        {
            Values = AppointmentServiceCalls.CreateValues(
                new OrganizationId(organization),
                contact is long named ? new ContactId(named) : null,
                new UserId(owner),
                endDay == 1 ? null : AppointmentServiceCalls.At(endDay, 0, 0)),
            CreatedBy = UserSeed.DemoUser,
        };
        AppointmentCreateResponse response;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            response = await AppointmentServiceCalls.CallAsync<IAppointmentService, AppointmentCreateResponse>(
                services,
                appointments => appointments.CreateAsync(request)).ConfigureAwait(false);
        }

        // Assert (Then)
        Assert.AreEqual(
            (expected, (AppointmentId?)null),
            (response.Outcome, response.Id),
            "The request should be answered with the rule it breaks, and no identifier.");
    }

    /// <summary>
    /// Unit test to verify that a change is saved as the next version, keeping who created the appointment and when.
    /// </summary>
    [TestMethod]
    public async Task UpdateAsync_NewValues_SavesTheNextVersion()
    {
        // Arrange (Given)
        AppointmentValues values = AppointmentServiceCalls.CreateValues(DemoDairy, HadleyHandout);
        AppointmentUpdateRequest request = CreateUpdate(AppointmentSeed.PlaceholderOrder, 1, values);
        AppointmentOutcome outcome;
        Appointment? after;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            outcome = await UpdateAsync(services, request).ConfigureAwait(false);
            after = await AppointmentServiceCalls.ReadRowAsync(services, request.Id).ConfigureAwait(false);
        }

        // Assert (Then)
        Assert.AreEqual(
            AppointmentOutcome.Saved,
            outcome,
            "The change should be saved.");
        Assert.AreEqual(
            (values.Title, values.Period.Start, values.Organization, values.Contact, 2),
            (after?.Title, after?.StartsAt, after?.OrganizationId, after?.ContactId, after?.Version.Value),
            "The row should hold the values sent, at version 2.");
        Assert.AreEqual(
            (TestDatabase.StartedOn.AddDays(-2), UserSeed.DemoUser, TestDatabase.StartedOn, UserSeed.TaylorDummy),
            (after?.CreatedOn, after?.CreatedBy, after?.LastModifiedOn, after?.LastModifiedBy),
            "Demo User should still have created it, and Taylor Dummy changed it now.");
    }

    /// <summary>
    /// Unit test to verify that the same values change nothing, and that a form filled from a version the appointment
    /// has moved on from is refused, as is one for an appointment that does not exist.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="version">The version the form was filled from.</param>
    /// <param name="expected">What should become of the request.</param>
    [TestMethod]
    [DataRow(10008L, 2, AppointmentOutcome.Unchanged, DisplayName = "The values it holds")]
    [DataRow(10008L, 1, AppointmentOutcome.Overtaken, DisplayName = "From an older version")]
    [DataRow(99999L, 1, AppointmentOutcome.NotFound, DisplayName = "An unknown identifier")]
    public async Task UpdateAsync_NothingToSave_SaysWhy(long id, int version, AppointmentOutcome expected)
    {
        // Arrange (Given)
        AppointmentOutcome outcome;
        Appointment? after;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            AppointmentValues held = await ReadValuesAsync(services, new AppointmentId(10008)).ConfigureAwait(false);
            AppointmentUpdateRequest request = CreateUpdate(new AppointmentId(id), version, held);
            outcome = await UpdateAsync(services, request).ConfigureAwait(false);
            after = await AppointmentServiceCalls
                .ReadRowAsync(services, new AppointmentId(10008))
                .ConfigureAwait(false);
        }

        // Assert (Then)
        Assert.AreEqual(
            expected,
            outcome,
            "The request should be answered with why nothing was saved.");
        Assert.AreEqual(
            2,
            after?.Version.Value,
            "The appointment should still be at version 2.");
    }

    /// <summary>
    /// Unit test to verify that an appointment can be moved while its organization or its owner is archived, as long as
    /// it keeps them.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    [TestMethod]
    [DataRow(10006L, DisplayName = "Mockup Media's, whose organization is archived")]
    [DataRow(10007L, DisplayName = "Sam Sample's, whose owner is archived")]
    public async Task UpdateAsync_KeepsAnArchivedParty_SavesTheChange(long id)
    {
        // Arrange (Given)
        AppointmentId appointment = new AppointmentId(id);
        AppointmentOutcome outcome;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            AppointmentValues held = await ReadValuesAsync(services, appointment).ConfigureAwait(false);
            AppointmentValues moved = new AppointmentValues
            {
                Title = held.Title,
                Kind = held.Kind,
                Period = new OfficePeriod(AppointmentServiceCalls.At(1, 9, 0), AppointmentServiceCalls.At(1, 10, 0)),
                Organization = held.Organization,
                Contact = held.Contact,
                Owner = held.Owner,
            };
            outcome = await UpdateAsync(services, CreateUpdate(appointment, 1, moved)).ConfigureAwait(false);
        }

        // Assert (Then)
        Assert.AreEqual(
            AppointmentOutcome.Saved,
            outcome,
            "An appointment should keep a record that was archived after it was made.");
    }

    /// <summary>
    /// Unit test to verify that a change that chooses an archived record, or keeps a contact while leaving their
    /// organization, is refused as a new appointment's would be.
    /// </summary>
    /// <param name="organization">The organization's identifier.</param>
    /// <param name="contact">The contact's identifier, if any.</param>
    /// <param name="owner">The owner's identifier.</param>
    /// <param name="expected">What should become of the request.</param>
    [TestMethod]
    [DataRow(10009L, null, 10001L, AppointmentOutcome.OrganizationUnavailable, DisplayName = "An archived organization")]
    [DataRow(10001L, 10001L, 10001L, AppointmentOutcome.ContactUnavailable, DisplayName = "The contact left behind")]
    [DataRow(10003L, 10001L, 10009L, AppointmentOutcome.OwnerUnavailable, DisplayName = "An archived owner")]
    public async Task UpdateAsync_ChoosesAnUnavailableParty_SavesNothing(
        long organization,
        long? contact,
        long owner,
        AppointmentOutcome expected)
    {
        // Arrange (Given)
        AppointmentValues values = AppointmentServiceCalls.CreateValues(
            new OrganizationId(organization),
            contact is long named ? new ContactId(named) : null,
            new UserId(owner));
        AppointmentUpdateRequest request = CreateUpdate(AppointmentSeed.PlaceholderOrder, 1, values);
        AppointmentOutcome outcome;
        Appointment? after;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            outcome = await UpdateAsync(services, request).ConfigureAwait(false);
            after = await AppointmentServiceCalls.ReadRowAsync(services, request.Id).ConfigureAwait(false);
        }

        // Assert (Then)
        Assert.AreEqual(
            (expected, 1),
            (outcome, after?.Version.Value),
            "The change should be refused, and the appointment left at version 1.");
    }

    /// <summary>
    /// Unit test to verify that a deleted appointment leaves the calendar and can no longer be read or changed.
    /// </summary>
    [TestMethod]
    public async Task DeleteAsync_VersionShown_TakesItOffTheCalendar()
    {
        // Arrange (Given)
        AppointmentId id = AppointmentSeed.PlaceholderOrder;
        AppointmentUpdateRequest request = CreateUpdate(id, 2, AppointmentServiceCalls.CreateValues(DemoDairy));
        AppointmentOutcome deleted;
        AppointmentOutcome changed;
        AppointmentOutcome deletedAgain;
        AppointmentSingleResponse? after;
        AppointmentSummary[] month;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            deleted = await AppointmentServiceCalls.DeleteAsync(services, id).ConfigureAwait(false);
            changed = await UpdateAsync(services, request).ConfigureAwait(false);
            deletedAgain = await AppointmentServiceCalls.DeleteAsync(services, id, 2).ConfigureAwait(false);
            after = await FindAsync(services, id).ConfigureAwait(false);
            month = await ListAsync(services, CreateNovember()).ConfigureAwait(false);
        }

        // Assert (Then)
        Assert.AreEqual(
            (AppointmentOutcome.Saved, AppointmentOutcome.NotFound, AppointmentOutcome.NotFound),
            (deleted, changed, deletedAgain),
            "The appointment should be deleted once, and then not be found to change or delete.");
        Assert.IsNull(
            after,
            "A deleted appointment should not be found.");
        Assert.IsFalse(
            month.Any(appointment => appointment.Id == id),
            "A deleted appointment should not be in its month.");
    }

    /// <summary>
    /// Unit test to verify that an appointment that has changed since the page was shown is not deleted.
    /// </summary>
    [TestMethod]
    public async Task DeleteAsync_OlderVersion_LeavesItOnTheCalendar()
    {
        // Arrange (Given)
        AppointmentId id = new AppointmentId(10008);
        AppointmentOutcome outcome;
        Appointment? after;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            outcome = await AppointmentServiceCalls.DeleteAsync(services, id).ConfigureAwait(false);
            after = await AppointmentServiceCalls.ReadRowAsync(services, id).ConfigureAwait(false);
        }

        // Assert (Then)
        Assert.AreEqual(
            (AppointmentOutcome.Overtaken, (DateTime?)null),
            (outcome, after?.DeletedOn),
            "The appointment should not be deleted from version 1 when it is at version 2.");
    }

    /// <summary>
    /// Unit test to verify that Undo brings back the same appointment, with every value it held, even though its
    /// organization is archived.
    /// </summary>
    [TestMethod]
    public async Task RestoreAsync_DeletedAppointment_BringsTheSameOneBack()
    {
        // Arrange (Given)
        AppointmentId id = AppointmentSeed.MockupMediaMeeting;
        AppointmentValues before;
        AppointmentValues after;
        AppointmentOutcome outcome;
        Appointment? row;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            before = await ReadValuesAsync(services, id).ConfigureAwait(false);
            await AppointmentServiceCalls.DeleteAsync(services, id).ConfigureAwait(false);
            outcome = await AppointmentServiceCalls.RestoreAsync(services, id).ConfigureAwait(false);
            after = await ReadValuesAsync(services, id).ConfigureAwait(false);
            row = await AppointmentServiceCalls.ReadRowAsync(services, id).ConfigureAwait(false);
        }

        // Assert (Then)
        Assert.AreEqual(
            (AppointmentOutcome.Saved, before),
            (outcome, after),
            "The appointment should come back with the values it held.");
        Assert.AreEqual(
            ((DateTime?)null, (UserId?)null, 3, UserSeed.TaylorDummy),
            (row?.DeletedOn, row?.DeletedBy, row?.Version.Value, row?.LastModifiedBy),
            "The delete and the restore should each have made a version, the last by Taylor Dummy.");
    }

    /// <summary>
    /// Unit test to verify that Undo pressed twice, or for an appointment that does not exist, changes nothing.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="expected">What should become of the request.</param>
    [TestMethod]
    [DataRow(10001L, AppointmentOutcome.Unchanged, DisplayName = "On the calendar already")]
    [DataRow(99999L, AppointmentOutcome.NotFound, DisplayName = "An unknown identifier")]
    public async Task RestoreAsync_NothingDeleted_SaysWhy(long id, AppointmentOutcome expected)
    {
        // Arrange (Given)
        AppointmentOutcome outcome;

        // Act (When)
        using (ServiceProvider services = await TestServices.CreateStartedAsync().ConfigureAwait(false))
        {
            outcome = await AppointmentServiceCalls
                .RestoreAsync(services, new AppointmentId(id))
                .ConfigureAwait(false);
        }

        // Assert (Then)
        Assert.AreEqual(
            expected,
            outcome,
            "The request should be answered with why nothing came back.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes a request for November 2026, the month the tests' application starts in.
    /// </summary>
    /// <param name="kind">The kind to keep, if any.</param>
    /// <param name="organization">The organization to keep, if any.</param>
    /// <param name="owner">The owner to keep, if any.</param>
    /// <param name="contact">The contact to keep, or <see langword="null"/>.</param>
    /// <returns>The request.</returns>
    private static AppointmentCollectionRequest CreateNovember(
        AppointmentKind? kind = null,
        OrganizationId? organization = null,
        UserId? owner = null,
        ContactId? contact = null)
    {
        DateTime first = new DateTime(2026, 11, 1, 0, 0, 0, DateTimeKind.Unspecified);
        return new AppointmentCollectionRequest
        {
            Period = new OfficePeriod(new OfficeTime(first), new OfficeTime(first.AddMonths(1))),
            Kind = kind,
            Organization = organization,
            Contact = contact,
            Owner = owner,
        };
    }

    /// <summary>
    /// Makes a change from Taylor Dummy.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="version">The version the form was filled from.</param>
    /// <param name="values">The values it sends.</param>
    /// <returns>The request.</returns>
    private static AppointmentUpdateRequest CreateUpdate(AppointmentId id, int version, AppointmentValues values)
    {
        return new AppointmentUpdateRequest
        {
            Id = id,
            Version = new VersionNumber(version),
            Values = values,
            ChangedBy = UserSeed.TaylorDummy,
        };
    }

    /// <summary>
    /// Reads the appointments a request asks for.
    /// </summary>
    /// <param name="services">The started services.</param>
    /// <param name="request">The request.</param>
    /// <returns>The appointments.</returns>
    private static Task<AppointmentSummary[]> ListAsync(ServiceProvider services, AppointmentCollectionRequest request)
    {
        return AppointmentServiceCalls.CallAsync<IAppointmentService, AppointmentSummary[]>(
            services,
            appointments => appointments.ListAsync(request));
    }

    /// <summary>
    /// Reads one appointment.
    /// </summary>
    /// <param name="services">The started services.</param>
    /// <param name="id">The appointment's identifier.</param>
    /// <returns>The appointment, or <see langword="null"/> when none on the calendar has the identifier.</returns>
    private static Task<AppointmentSingleResponse?> FindAsync(ServiceProvider services, AppointmentId id)
    {
        return AppointmentServiceCalls.CallAsync<IAppointmentService, AppointmentSingleResponse?>(
            services,
            appointments => appointments.FindAsync(id));
    }

    /// <summary>
    /// Sends a change to an appointment.
    /// </summary>
    /// <param name="services">The started services.</param>
    /// <param name="request">The change.</param>
    /// <returns>What became of it.</returns>
    private static Task<AppointmentOutcome> UpdateAsync(ServiceProvider services, AppointmentUpdateRequest request)
    {
        return AppointmentServiceCalls.CallAsync<IAppointmentService, AppointmentOutcome>(
            services,
            appointments => appointments.UpdateAsync(request));
    }

    /// <summary>
    /// Reads the values an appointment holds, as its form would be filled with them.
    /// </summary>
    /// <param name="services">The started services.</param>
    /// <param name="id">The appointment's identifier.</param>
    /// <returns>The values.</returns>
    private static async Task<AppointmentValues> ReadValuesAsync(ServiceProvider services, AppointmentId id)
    {
        AppointmentSingleResponse found = await FindAsync(services, id).ConfigureAwait(false)
            ?? throw new InvalidOperationException("The appointment should be on the calendar.");
        return new AppointmentValues
        {
            Title = found.Title,
            Kind = found.Kind,
            Period = found.Period,
            Organization = found.Organization.Id,
            Contact = found.Contact?.Id,
            Owner = found.Owner.Id,
        };
    }

    #endregion Private Methods
}
