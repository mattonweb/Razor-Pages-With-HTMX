namespace HTMX.Application.Web.Pages.Components.Field;

/// <summary>
/// The kinds of project the Field page's sample form offers in its select.
/// </summary>
public enum FieldSampleKind
{
    /// <summary>
    /// A project for the team's own use.
    /// </summary>
    Internal = 1,

    /// <summary>
    /// A project for a client.
    /// </summary>
    Client = 2,

    /// <summary>
    /// A project that finds something out.
    /// </summary>
    Research = 3,
}
