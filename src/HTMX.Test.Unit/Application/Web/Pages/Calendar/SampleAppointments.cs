namespace HTMX.Test.Unit.Application.Web.Pages.Calendar;

using System;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// The appointments the calendar's tests show, with invented values.
/// </summary>
internal static class SampleAppointments
{
    /// <summary>
    /// Gets the owner of every one.
    /// </summary>
    internal static UserReference DemoUser { get; } = new UserReference
    {
        Id = new UserId(10001),
        Name = new DisplayName("Demo User"),
    };

    /// <summary>
    /// Gets the organization every one is with.
    /// </summary>
    internal static OrganizationReference DemoDairy { get; } = new OrganizationReference
    {
        Id = new OrganizationId(10001),
        Name = new OrganizationName("Demo Dairy"),
    };

    /// <summary>
    /// Gets what the calendar can be filtered by: the one organization and the one owner.
    /// </summary>
    internal static AppointmentChoicesResponse Choices { get; } = new AppointmentChoicesResponse
    {
        Organizations = [new AppointmentOrganization { Organization = DemoDairy, Industry = Industry.Retail }],
        Owners = [DemoUser],
    };

    /// <summary>
    /// Creates a call as a list shows it, for half an hour on the hour.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="day">The day.</param>
    /// <param name="hour">The hour it starts.</param>
    /// <returns>The appointment.</returns>
    internal static AppointmentSummary Call(long id, DateOnly day, int hour)
    {
        return new AppointmentSummary
        {
            Id = new AppointmentId(id),
            Title = new AppointmentTitle("Read the readme"),
            Kind = AppointmentKind.Call,
            Period = Period(day, hour),
            Organization = DemoDairy,
            Owner = DemoUser,
            Version = new VersionNumber(1),
        };
    }

    /// <summary>
    /// Creates the same call with every value it holds.
    /// </summary>
    /// <param name="id">The appointment's identifier.</param>
    /// <param name="day">The day.</param>
    /// <param name="hour">The hour it starts.</param>
    /// <param name="contact">Whom the call is with, or <see langword="null"/> for no one in particular.</param>
    /// <returns>The appointment.</returns>
    internal static AppointmentSingleResponse FullCall(
        long id,
        DateOnly day,
        int hour,
        ContactReference? contact = null)
    {
        RecordChange change = new RecordChange
        {
            On = new DateTime(2026, 3, 8, 9, 30, 0, DateTimeKind.Utc),
            By = DemoUser,
        };
        return new AppointmentSingleResponse
        {
            Id = new AppointmentId(id),
            Title = new AppointmentTitle("Read the readme"),
            Kind = AppointmentKind.Call,
            Period = Period(day, hour),
            Organization = DemoDairy,
            Contact = contact,
            Owner = DemoUser,
            Version = new VersionNumber(1),
            Created = change,
            LastModified = change,
        };
    }

    /// <summary>
    /// Gives half an hour, on the hour.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <param name="hour">The hour it starts.</param>
    /// <returns>The period.</returns>
    internal static OfficePeriod Period(DateOnly day, int hour)
    {
        return new OfficePeriod(
            new OfficeTime(day.ToDateTime(new TimeOnly(hour, 0))),
            new OfficeTime(day.ToDateTime(new TimeOnly(hour, 30))));
    }
}
