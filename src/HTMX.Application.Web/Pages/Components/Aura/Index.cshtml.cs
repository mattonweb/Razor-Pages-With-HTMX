namespace HTMX.Application.Web.Pages.Components.Aura;

using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Aura page, at /components/aura: three links to other component pages, the first marked as the place to start
/// by a light around its card, and a button marked the same way, drawn by <see cref="AuraTagHelper"/>, which sits
/// beside this page, so that the component is one folder. It needs no HTMX and no script.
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
