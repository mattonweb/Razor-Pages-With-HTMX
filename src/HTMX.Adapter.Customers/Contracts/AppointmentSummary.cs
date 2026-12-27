namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// One appointment as a calendar shows it: when it is, what it is about, and who it is with.
/// </summary>
public sealed record AppointmentSummary
{
    /// <summary>
    /// Gets the appointment's identifier.
    /// </summary>
    required public AppointmentId Id { get; init; }

    /// <summary>
    /// Gets what the appointment is about.
    /// </summary>
    required public AppointmentTitle Title { get; init; }

    /// <summary>
    /// Gets how the appointment is held.
    /// </summary>
    required public AppointmentKind Kind { get; init; }

    /// <summary>
    /// Gets when the appointment is, by the office's clock.
    /// </summary>
    required public OfficePeriod Period { get; init; }

    /// <summary>
    /// Gets the organization the appointment is with, which may have been archived since.
    /// </summary>
    required public OrganizationReference Organization { get; init; }

    /// <summary>
    /// Gets the person the appointment is with, who may have been archived since, or <see langword="null"/> for no one
    /// in particular.
    /// </summary>
    public ContactReference? Contact { get; init; }

    /// <summary>
    /// Gets the user whose appointment it is, who may have been archived since.
    /// </summary>
    required public UserReference Owner { get; init; }

    /// <summary>
    /// Gets the number of the appointment's current version, which a change or a delete names.
    /// </summary>
    required public VersionNumber Version { get; init; }
}
