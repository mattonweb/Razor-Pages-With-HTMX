namespace HTMX.Application.Web.Pages.Components.Tabs;

/// <summary>
/// A section of the Tabs page's sample record, one to a tab, named in the query string in lower case.
/// </summary>
public enum TabsSection
{
    /// <summary>
    /// The record's fields, the section a record shows first.
    /// </summary>
    Details,

    /// <summary>
    /// The record's versions, the newest first.
    /// </summary>
    History,

    /// <summary>
    /// The notes written about the record, the newest first.
    /// </summary>
    Notes,
}
