namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// An appointment as another record names it, such as the latest one with an organization: enough to find it on the
/// calendar.
/// </summary>
public sealed record AppointmentReference
{
    /// <summary>
    /// Gets the appointment's identifier.
    /// </summary>
    required public AppointmentId Id { get; init; }

    /// <summary>
    /// Gets when the appointment starts, by the office's clock.
    /// </summary>
    required public OfficeTime StartsAt { get; init; }

    /// <summary>
    /// Gets the name of the organization the appointment is with, as it is now.
    /// </summary>
    required public OrganizationName Organization { get; init; }
}
