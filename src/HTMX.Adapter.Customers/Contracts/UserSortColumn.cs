namespace HTMX.Adapter.Customers.Contracts;

/// <summary>
/// What a list of users can be sorted by.
/// </summary>
public enum UserSortColumn
{
    /// <summary>
    /// The user's name as the application shows it, however it is capitalized.
    /// </summary>
    Name,

    /// <summary>
    /// The name the user signs in with, however it is capitalized.
    /// </summary>
    Username,

    /// <summary>
    /// The user's email address, however it is capitalized.
    /// </summary>
    Email,

    /// <summary>
    /// Whether the user is archived: active before archived, and by name, A to Z, within each.
    /// </summary>
    Status,

    /// <summary>
    /// When the user was last changed.
    /// </summary>
    Updated,
}
