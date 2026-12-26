namespace HTMX.Application.Web.Pages.Components.Card;

/// <summary>
/// One of the tabs in the header of the Card page's invented order: its name in the address, its title and what the
/// card says while it is the current one.
/// </summary>
public sealed record CardTab
{
    /// <summary>
    /// Gets the tab's name in the query string, such as <c>items</c>.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets the tab's title, such as "Items".
    /// </summary>
    required public string Title { get; init; }

    /// <summary>
    /// Gets what the card says while the tab is the current one.
    /// </summary>
    required public string Text { get; init; }
}
