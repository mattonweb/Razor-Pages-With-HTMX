namespace HTMX.Adapter.Customers.Providers;

using System;
using System.Linq;
using System.Linq.Expressions;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Adapter.Customers.Entities;

/// <summary>
/// The orders the users list can be read in. <see cref="UserProvider"/> adds one to the query for every page, and
/// <see cref="UserSeek"/> has the condition that starts a page just past a cursor in the same order.
/// </summary>
internal static class UserOrder
{
    /// <summary>
    /// Sorts users by a column, then by identifier in the same direction, so that ties keep one order from page to page
    /// and an index on the column and the identifier can give the whole order.
    /// </summary>
    /// <param name="users">The users to sort.</param>
    /// <param name="column">What to sort by.</param>
    /// <param name="direction">Which way to sort.</param>
    /// <param name="names">Which way the names go within each status, when sorted by it.</param>
    /// <returns>The sorted users.</returns>
    internal static IOrderedQueryable<User> Sort(
        IQueryable<User> users,
        UserSortColumn column,
        SortDirection direction,
        SortDirection names)
    {
        if (column == UserSortColumn.Status)
        {
            return ByStatus(users, direction, names);
        }

        IOrderedQueryable<User> sorted = column switch
        {
            UserSortColumn.Username =>
                OrderBy(users, static user => user.Username, direction),
            UserSortColumn.Email =>
                OrderBy(users, static user => user.Email, direction),
            UserSortColumn.Updated =>
                OrderBy(users, static user => user.LastModifiedOn, direction),
            _ =>
                OrderBy(users, static user => user.DisplayName, direction),
        };
        return direction == SortDirection.Descending
            ? sorted.ThenByDescending(static user => user.Id)
            : sorted.ThenBy(static user => user.Id);
    }

    /// <summary>
    /// Sorts users by whether they are archived, then by name and identifier. A status has only two values, so the names
    /// give the list its order, and they have a direction of their own: turning the statuses round leaves the names A
    /// to Z.
    /// </summary>
    /// <param name="users">The users to sort.</param>
    /// <param name="direction">Which way the statuses go: ascending is active, then archived.</param>
    /// <param name="names">Which way the names go within each status.</param>
    /// <returns>The sorted users.</returns>
    private static IOrderedQueryable<User> ByStatus(
        IQueryable<User> users,
        SortDirection direction,
        SortDirection names)
    {
        IOrderedQueryable<User> sorted = OrderBy(users, static user => user.ArchivedOn != null, direction);
        return names == SortDirection.Descending
            ? sorted.ThenByDescending(static user => user.DisplayName).ThenByDescending(static user => user.Id)
            : sorted.ThenBy(static user => user.DisplayName).ThenBy(static user => user.Id);
    }

    /// <summary>
    /// Orders users by one key in one direction.
    /// </summary>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <param name="users">The users to order.</param>
    /// <param name="key">The key to order by.</param>
    /// <param name="direction">Which way to order.</param>
    /// <returns>The ordered users.</returns>
    private static IOrderedQueryable<User> OrderBy<TKey>(
        IQueryable<User> users,
        Expression<Func<User, TKey>> key,
        SortDirection direction)
    {
        return direction == SortDirection.Descending
            ? users.OrderByDescending(key)
            : users.OrderBy(key);
    }
}
