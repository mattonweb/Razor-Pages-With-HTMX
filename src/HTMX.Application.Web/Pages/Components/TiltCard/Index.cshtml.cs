namespace HTMX.Application.Web.Pages.Components.TiltCard;

using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Tilt card page, at /components/tilt-card: three links to other component pages, each a card that leans away
/// from the pointer, drawn by <see cref="TiltCardTagHelper"/>, which sits beside this page, so that the component is
/// one folder. It needs no HTMX and no script.
/// </summary>
public sealed class IndexModel : PageModel
{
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
