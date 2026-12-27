namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// What a calendar can be narrowed to: every organization and every owner that an appointment on it names, whatever
/// the period, so that no choice is one that could never match.
/// </summary>
public sealed record AppointmentChoicesResponse
{
    /// <summary>
    /// Gets the organizations, by name.
    /// </summary>
    required public AppointmentOrganization[] Organizations { get; init; }

    /// <summary>
    /// Gets the owners, by name.
    /// </summary>
    required public UserReference[] Owners { get; init; }
}
