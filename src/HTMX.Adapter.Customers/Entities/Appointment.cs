namespace HTMX.Adapter.Customers.Entities;

using System;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// A visit, a call or a meeting with a customer, as the Appointments table holds it: when it is, who it is with, whose
/// it is, and who created, last changed and, once deleted, deleted it.
/// </summary>
/// <remarks>
/// <para>
/// When the appointment is, <see cref="StartsAt"/> to <see cref="EndsAt"/>, is by the office's clock; every other date
/// is in UTC.
/// </para>
/// <para>
/// An appointment keeps a version number, so a save from an out-of-date form is refused, but no history. A deleted
/// appointment keeps its row, with <see cref="DeletedOn"/> set, so that Undo can bring the same one back; every query
/// for the calendar leaves it out, and it never keeps another record from being deleted.
/// </para>
/// </remarks>
internal sealed record Appointment
{
    /// <summary>
    /// Gets the identifier, which the database assigns when the appointment is first saved.
    /// </summary>
    public AppointmentId Id { get; init; }

    /// <summary>
    /// Gets what the appointment is about.
    /// </summary>
    required public AppointmentTitle Title { get; init; }

    /// <summary>
    /// Gets how the appointment is held.
    /// </summary>
    required public AppointmentKind Kind { get; init; }

    /// <summary>
    /// Gets when the appointment starts, by the office's clock.
    /// </summary>
    required public OfficeTime StartsAt { get; init; }

    /// <summary>
    /// Gets when the appointment ends, by the office's clock: the first moment after it.
    /// </summary>
    required public OfficeTime EndsAt { get; init; }

    /// <summary>
    /// Gets the organization the appointment is with.
    /// </summary>
    required public OrganizationId OrganizationId { get; init; }

    /// <summary>
    /// Gets the person the appointment is with, or <see langword="null"/> for no one in particular.
    /// </summary>
    public ContactId? ContactId { get; init; }

    /// <summary>
    /// Gets the user whose appointment it is.
    /// </summary>
    required public UserId OwnerId { get; init; }

    /// <summary>
    /// Gets when the appointment was created.
    /// </summary>
    required public DateTime CreatedOn { get; init; }

    /// <summary>
    /// Gets who created the appointment.
    /// </summary>
    required public UserId CreatedBy { get; init; }

    /// <summary>
    /// Gets when the appointment was last changed, which is when it was created until its first change.
    /// </summary>
    required public DateTime LastModifiedOn { get; init; }

    /// <summary>
    /// Gets who changed the appointment last.
    /// </summary>
    required public UserId LastModifiedBy { get; init; }

    /// <summary>
    /// Gets when the appointment was deleted, or <see langword="null"/> while it is on the calendar.
    /// </summary>
    public DateTime? DeletedOn { get; init; }

    /// <summary>
    /// Gets who deleted the appointment, or <see langword="null"/> while it is on the calendar.
    /// </summary>
    public UserId? DeletedBy { get; init; }

    /// <summary>
    /// Gets the number of the appointment's current version. A save that started from an older number is refused.
    /// </summary>
    required public VersionNumber Version { get; init; }
}
