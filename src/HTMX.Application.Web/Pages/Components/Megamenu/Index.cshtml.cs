namespace HTMX.Application.Web.Pages.Components.Megamenu;

using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Megamenu page, at /components/megamenu: a bar of the brand's five sections, each a button that opens a panel
/// of links to its component pages, drawn by <see cref="MegamenuTagHelper"/>, which sits beside this page, so that the
/// component is one folder. It needs no HTMX and no script.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The page itself, whose link in the panels says it is the page the user is on.
    /// </summary>
    public const string Here = "/Components/Megamenu/Index";

    /// <summary>
    /// Gets the megamenu's groups, in order.
    /// </summary>
    public static IReadOnlyList<MegamenuGroup> Groups => MegamenuGroups.All;

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Shows the page, its heading focused when HTMX loaded it.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }
}
