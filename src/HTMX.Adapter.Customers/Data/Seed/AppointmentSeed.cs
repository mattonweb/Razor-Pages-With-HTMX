namespace HTMX.Adapter.Customers.Data.Seed;

using System;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Entities;

/// <summary>
/// The 8 appointments with a part to play. <see cref="GeneratedAppointmentSeed"/> fills the weeks around them.
/// </summary>
/// <remarks>
/// When each one is, is written as a day before or after the day the application started, so the calendar always opens on
/// a month with something in it, whatever the day of the week. When each was created is written as a time before the
/// application started, as in <see cref="UserSeed"/>, and is a time when everyone it names was active.
/// </remarks>
internal static class AppointmentSeed
{
    /// <summary>
    /// Gets the call to Ainsley Archetype, the first appointment on the day the application starts.
    /// </summary>
    internal static AppointmentId PlaceholderOrder { get; } = new AppointmentId(10001);

    /// <summary>
    /// Gets the meeting with Mockup Media, which was archived after it was made.
    /// </summary>
    internal static AppointmentId MockupMediaMeeting { get; } = new AppointmentId(10006);

    /// <summary>
    /// Gets the visit that belongs to Sam Sample, who was archived after it was made.
    /// </summary>
    internal static AppointmentId SamSampleVisit { get; } = new AppointmentId(10007);

    /// <summary>
    /// Creates the 8 appointments.
    /// </summary>
    /// <param name="startedOn">When the application started, in UTC.</param>
    /// <param name="today">The day the application started, by the office's clock.</param>
    /// <returns>New instances on every call.</returns>
    internal static Appointment[] Create(DateTime startedOn, DateOnly today) =>
    [
        new Appointment
        {
            Id = PlaceholderOrder,
            Title = new AppointmentTitle("Follow up on the placeholder order"),
            Kind = AppointmentKind.Call,
            StartsAt = At(today, 9, 30),
            EndsAt = At(today, 10, 0),
            OrganizationId = OrganizationSeed.PlaceholderLogistics,
            ContactId = ContactSeed.AinsleyArchetype,
            OwnerId = UserSeed.DemoUser,
            CreatedOn = startedOn.AddDays(-2),
            CreatedBy = UserSeed.DemoUser,
            LastModifiedOn = startedOn.AddDays(-2),
            LastModifiedBy = UserSeed.DemoUser,
            Version = new VersionNumber(1),
        },
        new Appointment
        {
            Id = new AppointmentId(10002),
            Title = new AppointmentTitle("Quote for 400 crates of mock milk"),
            Kind = AppointmentKind.Meeting,
            StartsAt = At(today, 14, 0),
            EndsAt = At(today, 15, 0),
            OrganizationId = new OrganizationId(10001),
            ContactId = new ContactId(10007),
            OwnerId = UserSeed.DemoUser,
            CreatedOn = startedOn.AddDays(-6),
            CreatedBy = UserSeed.DemoUser,
            LastModifiedOn = startedOn.AddDays(-6),
            LastModifiedBy = UserSeed.DemoUser,
            Version = new VersionNumber(1),
        },

        // Half an hour of it overlaps the meeting above, and both are Demo User's.
        new Appointment
        {
            Id = new AppointmentId(10003),
            Title = new AppointmentTitle("Welcome Imogen Instance"),
            Kind = AppointmentKind.Call,
            StartsAt = At(today, 14, 30),
            EndsAt = At(today, 15, 30),
            OrganizationId = OrganizationSeed.PlaceholderLogistics,
            ContactId = new ContactId(10008),
            OwnerId = UserSeed.DemoUser,
            CreatedOn = startedOn.AddMinutes(-10),
            CreatedBy = UserSeed.DemoUser,
            LastModifiedOn = startedOn.AddMinutes(-10),
            LastModifiedBy = UserSeed.DemoUser,
            Version = new VersionNumber(1),
        },

        // An apostrophe and an ampersand, which the pages must encode in text and attributes.
        new Appointment
        {
            Id = new AppointmentId(10004),
            Title = new AppointmentTitle("Proofs & Fern O'Footnote's corrections"),
            Kind = AppointmentKind.Meeting,
            StartsAt = At(today, 16, 0),
            EndsAt = At(today, 16, 45),
            OrganizationId = new OrganizationId(10004),
            ContactId = new ContactId(10006),
            OwnerId = UserSeed.TaylorDummy,
            CreatedOn = startedOn.AddDays(-4),
            CreatedBy = UserSeed.TaylorDummy,
            LastModifiedOn = startedOn.AddDays(-4),
            LastModifiedBy = UserSeed.TaylorDummy,
            Version = new VersionNumber(1),
        },

        // A long title, an early start, and no one in particular to see.
        new Appointment
        {
            Id = new AppointmentId(10005),
            Title = new AppointmentTitle(
                "Walk through the boilerplate agreement, its seventeen annexes and every wireframe that goes with them"),
            Kind = AppointmentKind.Visit,
            StartsAt = At(today.AddDays(1), 7, 15),
            EndsAt = At(today.AddDays(1), 11, 45),
            OrganizationId = OrganizationSeed.PlaceholderLogistics,
            OwnerId = UserSeed.TaylorDummy,
            CreatedOn = startedOn.AddDays(-9),
            CreatedBy = UserSeed.TaylorDummy,
            LastModifiedOn = startedOn.AddDays(-9),
            LastModifiedBy = UserSeed.TaylorDummy,
            Version = new VersionNumber(1),
        },

        // Made before Mockup Media was archived, so it is still on the calendar, marked.
        new Appointment
        {
            Id = MockupMediaMeeting,
            Title = new AppointmentTitle("Review the mockups"),
            Kind = AppointmentKind.Meeting,
            StartsAt = At(today.AddDays(2), 10, 0),
            EndsAt = At(today.AddDays(2), 11, 0),
            OrganizationId = OrganizationSeed.MockupMedia,
            ContactId = new ContactId(10002),
            OwnerId = UserSeed.DemoUser,
            CreatedOn = startedOn.AddDays(-25),
            CreatedBy = UserSeed.DemoUser,
            LastModifiedOn = startedOn.AddDays(-25),
            LastModifiedBy = UserSeed.DemoUser,
            Version = new VersionNumber(1),
        },

        // Made before Sam Sample was archived, so its owner is archived and someone should take it over.
        new Appointment
        {
            Id = SamSampleVisit,
            Title = new AppointmentTitle("Tour of the sample warehouse"),
            Kind = AppointmentKind.Visit,
            StartsAt = At(today.AddDays(2), 13, 0),
            EndsAt = At(today.AddDays(2), 14, 30),
            OrganizationId = OrganizationSeed.PlaceholderLogistics,
            OwnerId = UserSeed.SamSample,
            CreatedOn = startedOn.AddDays(-45),
            CreatedBy = UserSeed.SamSample,
            LastModifiedOn = startedOn.AddDays(-45),
            LastModifiedBy = UserSeed.SamSample,
            Version = new VersionNumber(1),
        },

        // Moved once, by someone other than its owner, so it is at version 2.
        new Appointment
        {
            Id = new AppointmentId(10008),
            Title = new AppointmentTitle("Hand over the handouts"),
            Kind = AppointmentKind.Visit,
            StartsAt = At(today.AddDays(-1), 15, 0),
            EndsAt = At(today.AddDays(-1), 16, 0),
            OrganizationId = new OrganizationId(10001),
            ContactId = new ContactId(10007),
            OwnerId = UserSeed.TaylorDummy,
            CreatedOn = startedOn.AddDays(-12),
            CreatedBy = UserSeed.TaylorDummy,
            LastModifiedOn = startedOn.AddDays(-3),
            LastModifiedBy = UserSeed.DemoUser,
            Version = new VersionNumber(2),
        },
    ];

    /// <summary>
    /// Makes the office time of an hour and a minute on a day.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <param name="hour">The hour, from 0 to 23.</param>
    /// <param name="minute">The minute.</param>
    /// <returns>The office time.</returns>
    private static OfficeTime At(DateOnly day, int hour, int minute)
    {
        return new OfficeTime(day.ToDateTime(new TimeOnly(hour, minute)));
    }
}
