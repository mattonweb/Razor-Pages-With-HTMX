namespace HTMX.Application.Web.Pages.Components.Megamenu;

using System.Collections.Generic;

/// <summary>
/// A group of places in a megamenu: the button in its bar and the links in the panel the button opens.
/// </summary>
public sealed record MegamenuGroup
{
    /// <summary>
    /// Gets the group's name, which the button says, such as "Layout".
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets the word the ids of the group's button and panel are made from, such as "layout".
    /// </summary>
    required public string Key { get; init; }

    /// <summary>
    /// Gets the group's links, in order.
    /// </summary>
    required public IReadOnlyList<MegamenuLink> Links { get; init; }
}
