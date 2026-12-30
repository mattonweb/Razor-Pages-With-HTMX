namespace HTMX.Adapter.Customers.Entities;

using System;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// The user a cursor names, as the list sorts them: their value in every sortable column, and their identifier, which
/// settles a tie. The next page starts just past these values, whichever column the list is sorted by.
/// </summary>
/// <remarks>
/// Unlike the other entities, it has no table: a query reads it from the user's row, and nothing saves it.
/// </remarks>
internal sealed record UserSortKey
{
    /// <summary>
    /// Gets the user's identifier.
    /// </summary>
    required public UserId Id { get; init; }

    /// <summary>
    /// Gets the person's name as the application shows it.
    /// </summary>
    required public DisplayName DisplayName { get; init; }

    /// <summary>
    /// Gets the name the user signs in with.
    /// </summary>
    required public Username Username { get; init; }

    /// <summary>
    /// Gets the user's email address.
    /// </summary>
    required public EmailAddress Email { get; init; }

    /// <summary>
    /// Gets a value indicating whether the user is archived.
    /// </summary>
    required public bool IsArchived { get; init; }

    /// <summary>
    /// Gets when the user was last changed, in UTC.
    /// </summary>
    required public DateTime LastModifiedOn { get; init; }
}
