namespace HTMX.Application.Web.Pages.Components.ItemList;

using System.Collections.Generic;

/// <summary>
/// The invented settings in the List page's list of switches.
/// </summary>
public static class ListSettings
{
    /// <summary>
    /// Gets every setting, in the order the list shows them.
    /// </summary>
    public static IReadOnlyList<ListSetting> All { get; } =
    [
        new ListSetting
        {
            Name = "weekly",
            Title = "Weekly summary",
            Hint = "Every Monday, what changed in the week before.",
            Icon = "calendar",
        },
        new ListSetting
        {
            Name = "mentions",
            Title = "Mentions",
            Hint = "When someone names you in a note.",
            Icon = "user",
        },
        new ListSetting
        {
            Name = "archived",
            Title = "Archived records",
            Hint = "When a record you follow is archived.",
            Icon = "archive",
        },
    ];
}
