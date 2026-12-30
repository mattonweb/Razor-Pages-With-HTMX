namespace HTMX.Application.Web.Pages.Components.Grid;

/// <summary>
/// A column the Grid page's sample grid can be sorted by, named in the query string in lower case.
/// </summary>
public enum GridSampleColumn
{
    /// <summary>
    /// By name, A to Z first.
    /// </summary>
    Name,

    /// <summary>
    /// By group, A to Z first.
    /// </summary>
    Group,

    /// <summary>
    /// By status, active before pending before archived.
    /// </summary>
    Status,

    /// <summary>
    /// By the day each sample last changed, the newest first.
    /// </summary>
    Updated,

    /// <summary>
    /// By how many items each sample has, the most first.
    /// </summary>
    Items,
}
