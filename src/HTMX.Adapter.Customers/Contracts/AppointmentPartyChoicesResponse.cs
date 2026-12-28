namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// What a new appointment can name: every active organization and every active user, whether or not an appointment names
/// them yet. An organization's contacts are read once it is chosen, since there are too many to read them all.
/// </summary>
public sealed record AppointmentPartyChoicesResponse
{
    /// <summary>
    /// Gets the active organizations, by name.
    /// </summary>
    required public AppointmentOrganization[] Organizations { get; init; }

    /// <summary>
    /// Gets the active users, by name, any of whom can own an appointment.
    /// </summary>
    required public UserReference[] Owners { get; init; }
}
