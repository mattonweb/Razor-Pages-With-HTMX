namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// Which page of one organization's contacts to read, and how it is sorted. Archived contacts are among the rest.
/// </summary>
public sealed record ContactCollectionRequest
{
    /// <summary>
    /// Gets the organization whose contacts to read.
    /// </summary>
    required public OrganizationId Organization { get; init; }

    /// <summary>
    /// Gets what to sort by. Contacts who tie are by name, A to Z whichever way the column goes, and then in identifier
    /// order.
    /// </summary>
    required public ContactSortColumn Sort { get; init; }

    /// <summary>
    /// Gets which way to sort.
    /// </summary>
    required public SortDirection Direction { get; init; }

    /// <summary>
    /// Gets where the page lies, just after or just before one contact, or <see langword="null"/> for the first page.
    /// </summary>
    public ContactCursor? Cursor { get; init; }

    /// <summary>
    /// Gets how many contacts a page holds.
    /// </summary>
    required public PageSize PageSize { get; init; }
}
