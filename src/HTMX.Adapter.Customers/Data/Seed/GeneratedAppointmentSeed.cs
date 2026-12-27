namespace HTMX.Adapter.Customers.Data.Seed;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Entities;

/// <summary>
/// The appointments that fill the calendar for 60 days either side of the day the application started, beside the 8 in
/// <see cref="AppointmentSeed"/>. Every run on the same day builds the same ones.
/// </summary>
/// <remarks>
/// <para>
/// Each weekday gets one to six, so a month shows quiet days and days with more than fit, and weekends get none. How many
/// there are in all depends on which weekday the application starts.
/// </para>
/// <para>
/// Each is with a generated contact, who joined an active organization at least 75 days before the application started,
/// or, every 4th time, with their organization and no one in particular; the contacts written out have parts of their
/// own to play. It was created ten days before it takes place, or an hour
/// before the application started if that is sooner, but always before its contact was archived. So a few are with
/// contacts archived since, as they would be in a calendar that had been in use.
/// </para>
/// </remarks>
internal static class GeneratedAppointmentSeed
{
    private const long FirstIdentifier = 10009;
    private const int DaysEitherSide = 60;
    private const int ContactJoinedDaysAgo = 75;
    private const int BookedDaysAhead = 10;
    private const int PlaceholderLogisticsEvery = 7;
    private const int NoContactEvery = 4;

    // Shares no factor with the 444 contacts there are to choose from, or the 11 of them at Placeholder Logistics, so the
    // steps reach every one before they repeat. 37 divides 444, and met the same 12 people over and over.
    private const int ContactStep = 53;

    // No appointment is created in the last hour, which belongs to the changes written out by hand.
    private static readonly TimeSpan QuietHour = TimeSpan.FromHours(1);

    private static readonly AppointmentKind[] Kinds =
        [AppointmentKind.Call, AppointmentKind.Meeting, AppointmentKind.Visit];

    // How many appointments each weekday in turn gets. There are seven, so the pattern moves along the week.
    private static readonly int[] Counts = [3, 1, 4, 2, 6, 2, 3];

    // When each appointment of a day starts. The owners take turns, so none has two at once.
    private static readonly TimeOnly[] Starts =
    [
        new TimeOnly(9, 0),
        new TimeOnly(10, 30),
        new TimeOnly(11, 0),
        new TimeOnly(13, 15),
        new TimeOnly(14, 0),
        new TimeOnly(15, 30),
    ];

    // Active throughout, and at least 129 days old, which is before the first of these appointments was created.
    private static readonly UserId[] Owners =
    [
        UserSeed.DemoUser,
        UserSeed.TaylorDummy,
        new UserId(10012),
        new UserId(10013),
        new UserId(10014),
    ];

    private static readonly string[] VisitTitles =
    [
        "Demonstrate the prototype", "Deliver the samples", "Inspect the mock-up", "Install the test fixture",
    ];

    private static readonly string[] CallTitles =
    [
        "Check on the trial", "Confirm the dummy figures", "Follow up on the sample quote", "Talk through the draft",
    ];

    private static readonly string[] MeetingTitles =
    [
        "Agree the example terms", "Plan the pilot", "Quarterly review", "Walk through the template",
    ];

    /// <summary>
    /// Creates the appointments, in the order they take place.
    /// </summary>
    /// <param name="startedOn">When the application started, in UTC.</param>
    /// <param name="today">The day the application started, by the office's clock.</param>
    /// <param name="organizations">Every seed organization, as its current row.</param>
    /// <param name="contacts">Every seed contact, as their current row.</param>
    /// <returns>New instances on every call.</returns>
    internal static Appointment[] Create(
        DateTime startedOn,
        DateOnly today,
        Organization[] organizations,
        Contact[] contacts)
    {
        ArgumentNullException.ThrowIfNull(organizations);
        ArgumentNullException.ThrowIfNull(contacts);
        HashSet<OrganizationId> active =
        [
            .. organizations
                .Where(static organization => organization.ArchivedOn is null)
                .Select(static organization => organization.Id),
        ];
        DateTime joinedBefore = startedOn.AddDays(-ContactJoinedDaysAgo);
        Contact[] candidates =
        [
            .. contacts
                .Where(static contact => contact.Id.Value >= GeneratedContactSeed.FirstIdentifier)
                .Where(contact => contact.CreatedOn <= joinedBefore && active.Contains(contact.OrganizationId)),
        ];
        Contact[] atPlaceholderLogistics =
        [
            .. candidates.Where(static contact => contact.OrganizationId == OrganizationSeed.PlaceholderLogistics),
        ];

        // One slot per appointment: a weekday, and its place among that day's appointments.
        (int Offset, int Place)[] slots =
        [
            .. Enumerable.Range(-DaysEitherSide, (DaysEitherSide * 2) + 1)
                .Where(offset => IsWeekday(today.AddDays(offset)))
                .SelectMany(static (offset, index) => PlacesOn(offset, index)),
        ];
        return
        [
            .. slots.Select((slot, index) =>
                CreateOne(
                    index,
                    today.AddDays(slot.Offset).ToDateTime(Starts[slot.Place]),
                    ChooseContact(index, candidates, atPlaceholderLogistics),
                    startedOn.AddDays(slot.Offset - BookedDaysAhead),
                    startedOn - QuietHour)),
        ];
    }

    /// <summary>
    /// Says whether a day is from Monday to Friday.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> when it is.</returns>
    private static bool IsWeekday(DateOnly day)
    {
        return day.DayOfWeek != DayOfWeek.Saturday && day.DayOfWeek != DayOfWeek.Sunday;
    }

    /// <summary>
    /// Gives one weekday its places: as many as the pattern says.
    /// </summary>
    /// <param name="offset">How many days the weekday is after the application's start; negative for before.</param>
    /// <param name="index">The weekday's position among them all, from 0.</param>
    /// <returns>The day with each of its places, from 0.</returns>
    private static IEnumerable<(int Offset, int Place)> PlacesOn(int offset, int index)
    {
        return Enumerable.Range(0, Counts[index % Counts.Length]).Select(place => (offset, place));
    }

    /// <summary>
    /// Chooses the contact an appointment is with, far from the one before: someone at Placeholder Logistics every 7th
    /// time, so that one organization has a calendar worth filtering by, and anyone otherwise.
    /// </summary>
    /// <param name="index">The appointment's position, from 0.</param>
    /// <param name="candidates">Every contact to choose from.</param>
    /// <param name="atPlaceholderLogistics">The ones at Placeholder Logistics.</param>
    /// <returns>The contact.</returns>
    private static Contact ChooseContact(int index, Contact[] candidates, Contact[] atPlaceholderLogistics)
    {
        if (index % PlaceholderLogisticsEvery != 0)
        {
            return candidates[(index * ContactStep) % candidates.Length];
        }

        int turn = index / PlaceholderLogisticsEvery;
        return atPlaceholderLogistics[(turn * ContactStep) % atPlaceholderLogistics.Length];
    }

    /// <summary>
    /// Creates one appointment: its kind, title, length and owner worked out from its position.
    /// </summary>
    /// <param name="index">The appointment's position, from 0.</param>
    /// <param name="start">When it starts, by the office's clock.</param>
    /// <param name="contact">The contact it is with, or whose organization it is with.</param>
    /// <param name="bookedOn">When it would be created, in UTC, if nothing came sooner.</param>
    /// <param name="latest">The latest any is created, in UTC.</param>
    /// <returns>The appointment.</returns>
    private static Appointment CreateOne(
        int index,
        DateTime start,
        Contact contact,
        DateTime bookedOn,
        DateTime latest)
    {
        AppointmentKind kind = Kinds[index % Kinds.Length];
        UserId owner = Owners[index % Owners.Length];
        DateTime createdOn = Earliest(bookedOn, latest, contact.ArchivedOn - QuietHour ?? latest);
        return new Appointment
        {
            Id = new AppointmentId(FirstIdentifier + index),
            Title = ChooseTitle(kind, index / Kinds.Length),
            Kind = kind,
            StartsAt = new OfficeTime(start),
            EndsAt = new OfficeTime(start + LengthOf(kind)),
            OrganizationId = contact.OrganizationId,
            ContactId = index % NoContactEvery == NoContactEvery - 1 ? null : contact.Id,
            OwnerId = owner,
            CreatedOn = createdOn,
            CreatedBy = owner,
            LastModifiedOn = createdOn,
            LastModifiedBy = owner,
            Version = new VersionNumber(1),
        };
    }

    /// <summary>
    /// Finds the earliest of some moments.
    /// </summary>
    /// <param name="moments">The moments.</param>
    /// <returns>The earliest.</returns>
    private static DateTime Earliest(params DateTime[] moments)
    {
        return moments.Min();
    }

    /// <summary>
    /// Says how long an appointment of a kind lasts.
    /// </summary>
    /// <param name="kind">The kind.</param>
    /// <returns>Half an hour for a call, an hour for a meeting, and an hour and a half for a visit.</returns>
    private static TimeSpan LengthOf(AppointmentKind kind)
    {
        return kind switch
        {
            AppointmentKind.Call =>
                TimeSpan.FromMinutes(30),
            AppointmentKind.Meeting =>
                TimeSpan.FromMinutes(60),
            _ =>
                TimeSpan.FromMinutes(90),
        };
    }

    /// <summary>
    /// Chooses a title that suits a kind of appointment.
    /// </summary>
    /// <param name="kind">The kind.</param>
    /// <param name="index">The appointment's position among its kind, from 0.</param>
    /// <returns>The title.</returns>
    private static AppointmentTitle ChooseTitle(AppointmentKind kind, int index)
    {
        string[] titles = kind switch
        {
            AppointmentKind.Call =>
                CallTitles,
            AppointmentKind.Meeting =>
                MeetingTitles,
            _ =>
                VisitTitles,
        };
        return new AppointmentTitle(titles[index % titles.Length]);
    }
}
