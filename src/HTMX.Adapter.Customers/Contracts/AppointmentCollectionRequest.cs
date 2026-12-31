namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// Which appointments to read: every one that overlaps a period, narrowed by kind, organization, contact
/// and owner.
/// </summary>
public sealed record AppointmentCollectionRequest
{
    /// <summary>
    /// Gets the period the calendar shows. An appointment that only touches it, ending as it starts or starting as it
    /// ends, is not in it.
    /// </summary>
    required public OfficePeriod Period { get; init; }

    /// <summary>
    /// Gets the kind to keep, or <see langword="null"/> for every kind.
    /// </summary>
    public AppointmentKind? Kind { get; init; }

    /// <summary>
    /// Gets the organization to keep, or <see langword="null"/> for every organization.
    /// </summary>
    public OrganizationId? Organization { get; init; }

    /// <summary>
    /// Gets the contact to keep, or <see langword="null"/> for every contact and for appointments that name none.
    /// </summary>
    public ContactId? Contact { get; init; }

    /// <summary>
    /// Gets the owner to keep, or <see langword="null"/> for every owner.
    /// </summary>
    public UserId? Owner { get; init; }
}
