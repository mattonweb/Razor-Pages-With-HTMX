namespace HTMX.Application.Web.Pages.Contacts;

using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// The header of one of the organization picker's columns: how the column is sorted, and where pressing it leads.
/// </summary>
public sealed record OrganizationPickerHeader
{
    /// <summary>
    /// Gets the column.
    /// </summary>
    required public OrganizationSortColumn Column { get; init; }

    /// <summary>
    /// Gets <c>ascending</c> or <c>descending</c> for the sorted column, its header's <c>aria-sort</c>, or
    /// <see langword="null"/> for the others.
    /// </summary>
    public string? AriaSort { get; init; }

    /// <summary>
    /// Gets the address that answers with the list sorted as a press of the header asks.
    /// </summary>
    required public string SortAction { get; init; }
}
