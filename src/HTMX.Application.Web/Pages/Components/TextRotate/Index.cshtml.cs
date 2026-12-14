namespace HTMX.Application.Web.Pages.Components.TextRotate;

using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Text rotate page, at /components/text-rotate: a heading whose words take turns once, drawn by
/// <see cref="TextRotateTagHelper"/>, which sits beside this page, so that the component is one folder. It needs no
/// HTMX and no script.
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
