namespace HTMX.Application.Web.Pages.Components;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Megamenu;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Components section's first page, at /components: a card for each page that shows one component on its
/// own, apart from the records, working with HTMX and without it.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by the side
    /// nav's boosted link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the component pages, in alphabetical order.
    /// </summary>
    public IReadOnlyList<MegamenuLink> Links { get; } =
    [
        .. MegamenuGroups.All
            .SelectMany(static group => group.Links)
            .OrderBy(static link => link.Name, StringComparer.OrdinalIgnoreCase),
    ];

    /// <summary>
    /// Shows the cards.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }
}
