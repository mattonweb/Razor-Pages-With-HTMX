namespace HTMX.Application.Web.Pages.Components.FilterBox;

/// <summary>
/// An invented project in the Filter box page's sample list. A sample has no record page, so its title is plain text
/// rather than a link.
/// </summary>
public sealed record FilterBoxSample
{
    /// <summary>
    /// Gets the project's name, the row's title, such as Atlas.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets the invented person who leads the project, which the title's second line shows, and which the filter reads
    /// as well as the name.
    /// </summary>
    required public string Lead { get; init; }
}
