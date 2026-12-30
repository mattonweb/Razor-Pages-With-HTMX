namespace HTMX.Adapter.Customers.Entities;

/// <summary>
/// A contact beside where one sorted column puts them: in the earlier or the later of two groups, and by a text within
/// it. Every column fills in the same two values, so one order and one seek serve them all.
/// </summary>
/// <remarks>
/// It has no table: a query makes it from the contact's row, and nothing saves it.
/// </remarks>
internal sealed record ContactPlace
{
    /// <summary>
    /// Gets the contact.
    /// </summary>
    required public Contact Contact { get; init; }

    /// <summary>
    /// Gets a value indicating whether the contact is in the later group: the archived, sorted by status, or those with
    /// nothing in the column, sorted by email address or telephone number.
    /// </summary>
    required public bool IsLater { get; init; }

    /// <summary>
    /// Gets the contact's text in the column, empty when it has none for them.
    /// </summary>
    required public string Text { get; init; }
}
