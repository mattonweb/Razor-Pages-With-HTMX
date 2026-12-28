namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// An organization as the calendar offers it, to filter by or to make an appointment with: with its industry, which tells
/// organizations of similar names apart.
/// </summary>
public sealed record AppointmentOrganization
{
    /// <summary>
    /// Gets the organization, which may have been archived since.
    /// </summary>
    required public OrganizationReference Organization { get; init; }

    /// <summary>
    /// Gets the industry the organization works in.
    /// </summary>
    required public Industry Industry { get; init; }
}
