namespace HTMX.Application.Web.Pages.Components.ItemList;

/// <summary>
/// One of the List page's invented settings, a row with a switch.
/// </summary>
public sealed record ListSetting
{
    /// <summary>
    /// Gets the setting's name, which the form sends when it is on, such as <c>weekly</c>.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets the setting's title, its switch's label.
    /// </summary>
    required public string Title { get; init; }

    /// <summary>
    /// Gets what the setting does, the row's second line.
    /// </summary>
    required public string Hint { get; init; }

    /// <summary>
    /// Gets the icon that leads the row, by its name in the sprite.
    /// </summary>
    required public string Icon { get; init; }
}
