namespace HTMX.Application.Web.Pages.Components.Mask;

using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Mask page, at /components/mask: the application's illustration cut to each of the brand's shapes by
/// <see cref="MaskTagHelper"/>, which sits beside this page, so that the component is one folder. It needs no HTMX.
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
