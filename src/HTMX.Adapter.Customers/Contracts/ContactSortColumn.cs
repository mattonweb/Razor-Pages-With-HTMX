namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// What an organization's list of contacts can be sorted by.
/// </summary>
public enum ContactSortColumn
{
    /// <summary>
    /// The contact's name, however it is capitalized.
    /// </summary>
    Name,

    /// <summary>
    /// The contact's email address, however it is capitalized. Contacts without one come last, either way.
    /// </summary>
    Email,

    /// <summary>
    /// The contact's first telephone number, as it is written. Contacts without one come last, either way.
    /// </summary>
    Phone,

    /// <summary>
    /// Whether the contact is archived: active before archived.
    /// </summary>
    Status,
}
