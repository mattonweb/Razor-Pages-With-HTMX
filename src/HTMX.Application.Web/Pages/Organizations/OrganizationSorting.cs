namespace HTMX.Application.Web.Pages.Organizations;

using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// How a list of organizations sorts, wherever it is shown: on the organizations page and in the picker of a contact's
/// form.
/// </summary>
public static class OrganizationSorting
{
    /// <summary>
    /// Says which way a column sorts when it is first chosen.
    /// </summary>
    /// <param name="column">The column.</param>
    /// <returns>Ascending for names, industries and statuses, descending for counts and dates.</returns>
    public static SortDirection NaturalDirection(OrganizationSortColumn column)
    {
        return column is OrganizationSortColumn.Contacts or OrganizationSortColumn.Updated
            ? SortDirection.Descending
            : SortDirection.Ascending;
    }
}
