namespace HTMX.Test.Unit.Adapter.Customers.Data.Seed;

using System;
using System.Linq;
using System.Threading.Tasks;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Data;
using HTMX.Adapter.Customers.Data.Seed;
using HTMX.Adapter.Customers.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the appointments <see cref="AppointmentSeed"/> and
/// <see cref="GeneratedAppointmentSeed"/> put in the database, through <see cref="SeedWriter"/>: how many, when, and
/// that they keep the application's own rules.
/// </summary>
[TestClass]
public sealed class AppointmentSeedTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the seed's identifiers run on from 10001 without a gap, as every record's do.
    /// </summary>
    [TestMethod]
    public async Task WriteAsync_NewDatabase_NumbersAppointmentsFrom10001()
    {
        // Arrange (Given)
        FakeTimeProvider clock = TestDatabase.CreateClock();

        // Act (When)
        SeededAppointments seeded = await SeedAndReadAsync(clock).ConfigureAwait(false);
        long[] identifiers = [.. seeded.Appointments.Select(static appointment => appointment.Id.Value).Order()];

        // Assert (Then)
        CollectionAssert.AreEqual(
            Enumerable.Range(0, identifiers.Length).Select(static index => 10001L + index).ToArray(),
            identifiers,
            "The identifiers should run from 10001 without a gap.");
    }

    /// <summary>
    /// Unit test to verify that, whichever day of the week the application starts, there are between 260 and 270
    /// appointments, some of them that day, and one weekday at least with six, more than a month's square can show.
    /// </summary>
    /// <param name="days">How many days after the tests' start time the application starts.</param>
    [TestMethod]
    [DataRow(0)]
    [DataRow(1)]
    [DataRow(2)]
    [DataRow(3)]
    [DataRow(4)]
    [DataRow(5)]
    [DataRow(6)]
    public async Task WriteAsync_EachDayOfTheWeek_FillsTheCalendarAroundToday(int days)
    {
        // Arrange (Given)
        FakeTimeProvider clock = TestDatabase.CreateClock();
        clock.Advance(TimeSpan.FromDays(days));
        DateTime today = TestDatabase.StartedOn.Date.AddDays(days);

        // Act (When)
        SeededAppointments seeded = await SeedAndReadAsync(clock).ConfigureAwait(false);
        ILookup<DateTime, Appointment> byDay = seeded.Appointments
            .ToLookup(static appointment => appointment.StartsAt.Value.Date);

        // Assert (Then)
        Assert.IsInRange(
            260,
            270,
            seeded.Appointments.Length,
            "The seed should hold between 260 and 270 appointments.");
        Assert.IsGreaterThanOrEqualTo(
            4,
            byDay[today].Count(),
            "The day the application starts should have at least the four written for it.");
        Assert.IsGreaterThanOrEqualTo(
            6,
            byDay.Max(static day => day.Count()),
            "Some day should have at least six.");
    }

    /// <summary>
    /// Unit test to verify that the calendar is built around the office's day, not UTC's: at 03:00 UTC it is still the
    /// evening before in an office five hours behind.
    /// </summary>
    [TestMethod]
    public async Task WriteAsync_OfficeBehindUtc_BuildsAroundTheOfficesDay()
    {
        // Arrange (Given)
        FakeTimeProvider clock = new FakeTimeProvider(new DateTimeOffset(2026, 11, 7, 3, 0, 0, TimeSpan.Zero));
        clock.SetLocalTimeZone(TimeZoneInfo.CreateCustomTimeZone("Office", TimeSpan.FromHours(-5), "Office", "Office"));

        // Act (When)
        SeededAppointments seeded = await SeedAndReadAsync(clock).ConfigureAwait(false);
        Appointment first = seeded.Appointments
            .Single(static appointment => appointment.Id == AppointmentSeed.PlaceholderOrder);

        // Assert (Then)
        Assert.AreEqual(
            new DateTime(2026, 11, 6, 9, 30, 0, DateTimeKind.Unspecified),
            first.StartsAt.Value,
            "The first appointment should be on November 6, the office's day.");
        Assert.AreEqual(
            DateTimeKind.Unspecified,
            first.StartsAt.Value.Kind,
            "An office time should be read back with no time zone.");
    }

    /// <summary>
    /// Unit test to verify that every appointment starts and ends on one day, the rule the service enforces.
    /// </summary>
    [TestMethod]
    public async Task WriteAsync_NewDatabase_KeepsEveryAppointmentWithinOneDay()
    {
        // Arrange (Given)
        FakeTimeProvider clock = TestDatabase.CreateClock();

        // Act (When)
        SeededAppointments seeded = await SeedAndReadAsync(clock).ConfigureAwait(false);
        Appointment[] wrong =
        [
            .. seeded.Appointments.Where(static appointment =>
                appointment.EndsAt.Value <= appointment.StartsAt.Value
                || appointment.EndsAt.Value.Date != appointment.StartsAt.Value.Date),
        ];

        // Assert (Then)
        Assert.IsEmpty(
            wrong,
            "Every appointment should end after it starts, on the same day.");
    }

    /// <summary>
    /// Unit test to verify that every appointment was created while the organization, the contact and the owner it names
    /// existed and were active, and before the application started, and that its contact belongs to its organization.
    /// </summary>
    [TestMethod]
    public async Task WriteAsync_NewDatabase_NamesOnlyRecordsActiveWhenItWasCreated()
    {
        // Arrange (Given)
        FakeTimeProvider clock = TestDatabase.CreateClock();

        // Act (When)
        SeededAppointments seeded = await SeedAndReadAsync(clock).ConfigureAwait(false);
        Appointment[] wrong = [.. seeded.Appointments.Where(appointment => !KeepsTheRules(appointment, seeded))];

        // Assert (Then)
        Assert.IsEmpty(
            wrong,
            "Every appointment should have been allowed when it was created.");
    }

    /// <summary>
    /// Unit test to verify that the calendar has something of everything it must show: each kind, appointments with no
    /// contact, and ones whose organization, contact or owner has been archived since.
    /// </summary>
    [TestMethod]
    public async Task WriteAsync_NewDatabase_ShowsEveryKindAndEveryArchivedParty()
    {
        // Arrange (Given)
        FakeTimeProvider clock = TestDatabase.CreateClock();

        // Act (When)
        SeededAppointments seeded = await SeedAndReadAsync(clock).ConfigureAwait(false);
        Appointment[] appointments = seeded.Appointments;

        // Assert (Then)
        Assert.HasCount(
            3,
            appointments.Select(static appointment => appointment.Kind).Distinct(),
            "There should be visits, calls and meetings.");
        Assert.IsTrue(
            appointments.Any(static appointment => appointment.ContactId is null),
            "Some appointments should be with no one in particular.");
        Assert.IsTrue(
            appointments.Any(appointment => OrganizationOf(appointment, seeded).ArchivedOn is not null),
            "Some appointment's organization should be archived.");
        Assert.IsTrue(
            appointments.Any(appointment => ContactOf(appointment, seeded)?.ArchivedOn is not null),
            "Some appointment's contact should be archived.");
        Assert.IsTrue(
            appointments.Any(appointment => OwnerOf(appointment, seeded).ArchivedOn is not null),
            "Some appointment's owner should be archived.");
    }

    /// <summary>
    /// Unit test to verify that the appointments are with many different people, and not the same few over and over.
    /// </summary>
    [TestMethod]
    public async Task WriteAsync_NewDatabase_MeetsManyDifferentContacts()
    {
        // Arrange (Given)
        FakeTimeProvider clock = TestDatabase.CreateClock();

        // Act (When)
        SeededAppointments seeded = await SeedAndReadAsync(clock).ConfigureAwait(false);
        int contacts = seeded.Appointments
            .Where(static appointment => appointment.ContactId is not null)
            .Select(static appointment => appointment.ContactId)
            .Distinct()
            .Count();

        // Assert (Then)
        Assert.IsGreaterThanOrEqualTo(
            150,
            contacts,
            "The appointments should be with at least 150 different contacts.");
    }

    /// <summary>
    /// Unit test to verify that the records the demonstration deletes have no appointments to keep them: Fictional
    /// Freight, Draft Distribution, Darcy Dataset and Casey Mockup.
    /// </summary>
    [TestMethod]
    public async Task WriteAsync_NewDatabase_LeavesTheDeletableRecordsFree()
    {
        // Arrange (Given)
        FakeTimeProvider clock = TestDatabase.CreateClock();
        OrganizationId[] organizations = [new OrganizationId(10002), OrganizationSeed.DraftDistribution];
        UserId casey = new UserId(10002);

        // Act (When)
        SeededAppointments seeded = await SeedAndReadAsync(clock).ConfigureAwait(false);
        Appointment[] naming =
        [
            .. seeded.Appointments.Where(appointment =>
                organizations.Contains(appointment.OrganizationId)
                || appointment.ContactId == ContactSeed.DarcyDataset
                || appointment.OwnerId == casey),
        ];

        // Assert (Then)
        Assert.IsEmpty(
            naming,
            "No appointment should name a record that is meant to be deletable.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Says whether an appointment could have been created when it says it was.
    /// </summary>
    /// <param name="appointment">The appointment.</param>
    /// <param name="seeded">The records it may name.</param>
    /// <returns><see langword="true"/> when it could.</returns>
    private static bool KeepsTheRules(Appointment appointment, SeededAppointments seeded)
    {
        DateTime on = appointment.CreatedOn;
        Organization organization = OrganizationOf(appointment, seeded);
        Contact? contact = ContactOf(appointment, seeded);
        User owner = OwnerOf(appointment, seeded);
        return on < TestDatabase.StartedOn
            && WasActive(on, organization.CreatedOn, organization.ArchivedOn)
            && WasActive(on, owner.CreatedOn, owner.ArchivedOn)
            && (contact is null
                || (contact.OrganizationId == organization.Id
                    && WasActive(on, contact.CreatedOn, contact.ArchivedOn)));
    }

    /// <summary>
    /// Says whether a record existed and was active at a moment.
    /// </summary>
    /// <param name="on">The moment.</param>
    /// <param name="createdOn">When the record was created.</param>
    /// <param name="archivedOn">When it was archived, if it was.</param>
    /// <returns><see langword="true"/> when it was.</returns>
    private static bool WasActive(DateTime on, DateTime createdOn, DateTime? archivedOn)
    {
        return createdOn < on && (archivedOn is null || on < archivedOn);
    }

    /// <summary>
    /// Finds the organization an appointment is with.
    /// </summary>
    /// <param name="appointment">The appointment.</param>
    /// <param name="seeded">The records it may name.</param>
    /// <returns>The organization.</returns>
    private static Organization OrganizationOf(Appointment appointment, SeededAppointments seeded)
    {
        return seeded.Organizations.Single(organization => organization.Id == appointment.OrganizationId);
    }

    /// <summary>
    /// Finds the contact an appointment is with.
    /// </summary>
    /// <param name="appointment">The appointment.</param>
    /// <param name="seeded">The records it may name.</param>
    /// <returns>The contact, or <see langword="null"/> for no one in particular.</returns>
    private static Contact? ContactOf(Appointment appointment, SeededAppointments seeded)
    {
        return seeded.Contacts.SingleOrDefault(contact => contact.Id == appointment.ContactId);
    }

    /// <summary>
    /// Finds the user whose appointment it is.
    /// </summary>
    /// <param name="appointment">The appointment.</param>
    /// <param name="seeded">The records it may name.</param>
    /// <returns>The owner.</returns>
    private static User OwnerOf(Appointment appointment, SeededAppointments seeded)
    {
        return seeded.Users.Single(user => user.Id == appointment.OwnerId);
    }

    /// <summary>
    /// Seeds a new database and reads back the appointments and what they name.
    /// </summary>
    /// <param name="clock">The clock the seed writer reads.</param>
    /// <returns>What was read.</returns>
    private static async Task<SeededAppointments> SeedAndReadAsync(FakeTimeProvider clock)
    {
        using (InMemoryDatabase database = await TestDatabase.CreateSeededAsync(clock).ConfigureAwait(false))
        {
            using (CustomersDatabaseContext context = TestDatabase.CreateContext(database))
            {
                return new SeededAppointments
                {
                    Appointments = await context.Set<Appointment>().ToArrayAsync().ConfigureAwait(false),
                    Organizations = await context.Set<Organization>().ToArrayAsync().ConfigureAwait(false),
                    Contacts = await context.Set<Contact>().ToArrayAsync().ConfigureAwait(false),
                    Users = await context.Set<User>().ToArrayAsync().ConfigureAwait(false),
                };
            }
        }
    }

    #endregion Private Methods
}
