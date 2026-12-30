namespace HTMX.Adapter.Customers.Providers;

using System;
using System.Linq;
using System.Linq.Expressions;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Entities;

/// <summary>
/// The orders the organizations list can be read in. <see cref="OrganizationProvider"/> adds one to the query for every page, and
/// <see cref="OrganizationSeek"/> has the condition that starts a page just past a cursor in the same order.
/// </summary>
internal static class OrganizationOrder
{
    /// <summary>
    /// Sorts organizations by a column, then by identifier in the same direction, so that ties keep one order from page
    /// to page and an index on the column and the identifier can give the whole order.
    /// </summary>
    /// <param name="organizations">The organizations to sort.</param>
    /// <param name="contacts">Every contact, which the Contacts column counts.</param>
    /// <param name="column">What to sort by.</param>
    /// <param name="direction">Which way to sort.</param>
    /// <param name="names">Which way the names go within each status, when sorted by it.</param>
    /// <returns>The sorted organizations.</returns>
    internal static IOrderedQueryable<Organization> Sort(
        IQueryable<Organization> organizations,
        IQueryable<Contact> contacts,
        OrganizationSortColumn column,
        SortDirection direction,
        SortDirection names)
    {
        if (column == OrganizationSortColumn.Status)
        {
            return ByStatus(organizations, direction, names);
        }

        IOrderedQueryable<Organization> sorted = column switch
        {
            OrganizationSortColumn.Industry =>
                OrderBy(organizations, static organization => organization.Industry, direction),
            OrganizationSortColumn.Contacts =>
                OrderBy(
                    organizations,
                    organization => contacts.Count(contact => contact.OrganizationId == organization.Id),
                    direction),
            OrganizationSortColumn.Updated =>
                OrderBy(organizations, static organization => organization.LastModifiedOn, direction),
            _ =>
                OrderBy(organizations, static organization => organization.Name, direction),
        };
        return direction == SortDirection.Descending
            ? sorted.ThenByDescending(static organization => organization.Id)
            : sorted.ThenBy(static organization => organization.Id);
    }

    /// <summary>
    /// Sorts organizations by whether they are archived, then by name and identifier. A status has only two values, so the names
    /// give the list its order, and they have a direction of their own: turning the statuses round leaves the names A
    /// to Z.
    /// </summary>
    /// <param name="organizations">The organizations to sort.</param>
    /// <param name="direction">Which way the statuses go: ascending is active, then archived.</param>
    /// <param name="names">Which way the names go within each status.</param>
    /// <returns>The sorted organizations.</returns>
    private static IOrderedQueryable<Organization> ByStatus(
        IQueryable<Organization> organizations,
        SortDirection direction,
        SortDirection names)
    {
        IOrderedQueryable<Organization> sorted = OrderBy(organizations, static organization => organization.ArchivedOn != null, direction);
        return names == SortDirection.Descending
            ? sorted.ThenByDescending(static organization => organization.Name).ThenByDescending(static organization => organization.Id)
            : sorted.ThenBy(static organization => organization.Name).ThenBy(static organization => organization.Id);
    }

    /// <summary>
    /// Orders organizations by one key in one direction.
    /// </summary>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <param name="organizations">The organizations to order.</param>
    /// <param name="key">The key to order by.</param>
    /// <param name="direction">Which way to order.</param>
    /// <returns>The ordered organizations.</returns>
    private static IOrderedQueryable<Organization> OrderBy<TKey>(
        IQueryable<Organization> organizations,
        Expression<Func<Organization, TKey>> key,
        SortDirection direction)
    {
        return direction == SortDirection.Descending
            ? organizations.OrderByDescending(key)
            : organizations.OrderBy(key);
    }
}
