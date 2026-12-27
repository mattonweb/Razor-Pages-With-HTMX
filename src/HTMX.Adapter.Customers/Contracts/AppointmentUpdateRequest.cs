namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// A change to one appointment's values.
/// </summary>
public sealed record AppointmentUpdateRequest
{
    /// <summary>
    /// Gets the identifier of the appointment to change.
    /// </summary>
    required public AppointmentId Id { get; init; }

    /// <summary>
    /// Gets the version the change started from. A change from any other version is refused, so that one save never
    /// overwrites another without knowing it.
    /// </summary>
    required public VersionNumber Version { get; init; }

    /// <summary>
    /// Gets the values to save. An organization, a contact or an owner that differs from the appointment's own must be
    /// active.
    /// </summary>
    required public AppointmentValues Values { get; init; }

    /// <summary>
    /// Gets who is saving the change: the signed-in user.
    /// </summary>
    required public UserId ChangedBy { get; init; }
}
