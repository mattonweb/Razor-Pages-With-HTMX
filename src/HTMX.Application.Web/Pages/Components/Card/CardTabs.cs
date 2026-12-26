namespace HTMX.Application.Web.Pages.Components.Card;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// The tabs in the header of the Card page's invented order, in order.
/// </summary>
public static class CardTabs
{
    /// <summary>
    /// Gets every tab, in order, the first of which shows until another is chosen.
    /// </summary>
    public static IReadOnlyList<CardTab> All { get; } =
    [
        new CardTab { Name = "delivery", Title = "Delivery", Text = "To Pat Example, 1 Sample Street, on Thursday." },
        new CardTab { Name = "items", Title = "Items", Text = "Two sample mugs and one invented notebook." },
        new CardTab { Name = "payment", Title = "Payment", Text = "Invoiced to Group B at the end of the month." },
    ];

    /// <summary>
    /// Finds the tab an address names.
    /// </summary>
    /// <param name="name">The name, or <see langword="null"/> when the address has none.</param>
    /// <returns>The tab, or the first when no tab has that name.</returns>
    public static CardTab Find(string? name)
    {
        return All.FirstOrDefault(tab => string.Equals(tab.Name, name, StringComparison.OrdinalIgnoreCase)) ?? All[0];
    }
}
