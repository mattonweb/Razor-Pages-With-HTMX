namespace HTMX.Application.Web.Pages.Components.Dock;

/// <summary>
/// A place of this application in the dock on the Dock page: its link in the dock, and what the phone's screen says
/// about it while it is current.
/// </summary>
public sealed record DockPlace
{
    /// <summary>
    /// Gets the place's name in the query string, such as "users".
    /// </summary>
    required public string Key { get; init; }

    /// <summary>
    /// Gets the label under the place's icon in the dock, such as "Users".
    /// </summary>
    required public string Label { get; init; }

    /// <summary>
    /// Gets the name of the place's icon in the sprite, such as "users".
    /// </summary>
    required public string Icon { get; init; }

    /// <summary>
    /// Gets what the screen says about the place.
    /// </summary>
    required public string Text { get; init; }

    /// <summary>
    /// Gets the page the screen's link leads to, such as "/Users/Index".
    /// </summary>
    required public string Page { get; init; }

    /// <summary>
    /// Gets the words of the screen's link, such as "Open users".
    /// </summary>
    required public string LinkText { get; init; }
}
