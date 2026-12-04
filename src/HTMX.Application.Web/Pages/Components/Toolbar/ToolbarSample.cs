namespace HTMX.Application.Web.Pages.Components.Toolbar;

/// <summary>
/// An invented project in the Toolbar page's sample list, active or archived. A sample has no record page, so its title
/// is plain text rather than a link.
/// </summary>
public sealed record ToolbarSample
{
    /// <summary>
    /// Gets the project's name, the row's title, such as Atlas, which the filter box searches.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets the invented person who leads the project, which the title's second line shows and the filter box searches.
    /// </summary>
    required public string Lead { get; init; }

    /// <summary>
    /// Gets a value indicating whether the project is archived, which puts it in the Archived view rather than the
    /// Active one, and mutes its row in the All view.
    /// </summary>
    required public bool Archived { get; init; }
}
