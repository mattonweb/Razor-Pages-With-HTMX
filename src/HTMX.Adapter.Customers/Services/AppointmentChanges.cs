namespace HTMX.Adapter.Customers.Services;

using System;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Entities;

/// <summary>
/// How each change to an appointment makes its row's next values. <see cref="AppointmentService"/> decides whether a
/// change may be made; these only make the row it saves, and need no query.
/// </summary>
internal static class AppointmentChanges
{
    /// <summary>
    /// Makes a new appointment's row: the values sent, at version 1, created and last changed now by whoever sent them.
    /// The database gives the identifier as the row is saved.
    /// </summary>
    /// <param name="request">The new appointment.</param>
    /// <param name="now">When it is created, in UTC.</param>
    /// <returns>The row, without an identifier.</returns>
    internal static Appointment Start(AppointmentCreateRequest request, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(request);
        AppointmentValues values = request.Values;
        return new Appointment
        {
            Title = values.Title,
            Kind = values.Kind,
            StartsAt = values.Period.Start,
            EndsAt = values.Period.End,
            OrganizationId = values.Organization,
            ContactId = values.Contact,
            OwnerId = values.Owner,
            CreatedOn = now,
            CreatedBy = request.CreatedBy,
            LastModifiedOn = now,
            LastModifiedBy = request.CreatedBy,
            Version = new VersionNumber(1),
        };
    }

    /// <summary>
    /// Reads the values an appointment holds now, as a form would send them.
    /// </summary>
    /// <param name="current">The row as it is now.</param>
    /// <returns>The values.</returns>
    internal static AppointmentValues ReadValues(Appointment current)
    {
        ArgumentNullException.ThrowIfNull(current);
        return new AppointmentValues
        {
            Title = current.Title,
            Kind = current.Kind,
            Period = new OfficePeriod(current.StartsAt, current.EndsAt),
            Organization = current.OrganizationId,
            Contact = current.ContactId,
            Owner = current.OwnerId,
        };
    }

    /// <summary>
    /// Gives an appointment's row new values, as its next version.
    /// </summary>
    /// <param name="current">The row as it is now.</param>
    /// <param name="request">The change.</param>
    /// <param name="now">When the change is saved, in UTC.</param>
    /// <returns>The row's new values.</returns>
    internal static Appointment Edit(Appointment current, AppointmentUpdateRequest request, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(current);
        ArgumentNullException.ThrowIfNull(request);
        AppointmentValues values = request.Values;
        return Advance(current, request.ChangedBy, now) with
        {
            Title = values.Title,
            Kind = values.Kind,
            StartsAt = values.Period.Start,
            EndsAt = values.Period.End,
            OrganizationId = values.Organization,
            ContactId = values.Contact,
            OwnerId = values.Owner,
        };
    }

    /// <summary>
    /// Takes an appointment off the calendar, as its next version, keeping everything it holds for a restore.
    /// </summary>
    /// <param name="current">The row as it is now.</param>
    /// <param name="by">Who is deleting it.</param>
    /// <param name="now">When, in UTC.</param>
    /// <returns>The row's new values.</returns>
    internal static Appointment Delete(Appointment current, UserId by, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(current);
        return Advance(current, by, now) with
        {
            DeletedOn = now,
            DeletedBy = by,
        };
    }

    /// <summary>
    /// Puts a deleted appointment back on the calendar, as its next version.
    /// </summary>
    /// <param name="current">The row as it is now.</param>
    /// <param name="by">Who is bringing it back.</param>
    /// <param name="now">When, in UTC.</param>
    /// <returns>The row's new values.</returns>
    internal static Appointment Restore(Appointment current, UserId by, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(current);
        return Advance(current, by, now) with
        {
            DeletedOn = null,
            DeletedBy = null,
        };
    }

    /// <summary>
    /// Moves a row on to its next version: what every change to an appointment records.
    /// </summary>
    /// <param name="current">The row as it is now.</param>
    /// <param name="by">Who is making the change.</param>
    /// <param name="now">When, in UTC.</param>
    /// <returns>The row at its next version, otherwise as it was.</returns>
    private static Appointment Advance(Appointment current, UserId by, DateTime now)
    {
        return current with
        {
            Version = new VersionNumber(current.Version.Value + 1),
            LastModifiedOn = now,
            LastModifiedBy = by,
        };
    }
}
