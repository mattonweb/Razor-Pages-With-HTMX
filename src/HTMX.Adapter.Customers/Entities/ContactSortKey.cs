namespace HTMX.Adapter.Customers.Entities;

using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// The contact a cursor names, as an organization's list of contacts sorts them: where the sorted column puts them, as
/// <see cref="ContactPlace"/> has it, then their name, and their identifier, which settles a tie. The next page starts
/// just past these values.
/// </summary>
/// <remarks>
/// Unlike the other entities, it has no table: a query reads it from the contact's row, and nothing saves it.
/// </remarks>
internal sealed record ContactSortKey
{
    /// <summary>
    /// Gets the contact's identifier.
    /// </summary>
    required public ContactId Id { get; init; }

    /// <summary>
    /// Gets a value indicating whether the contact is in the later of the column's two groups.
    /// </summary>
    required public bool IsLater { get; init; }

    /// <summary>
    /// Gets the contact's text in the sorted column, empty when the column has none for them.
    /// </summary>
    required public string Text { get; init; }

    /// <summary>
    /// Gets the contact's name.
    /// </summary>
    required public DisplayName Name { get; init; }
}
