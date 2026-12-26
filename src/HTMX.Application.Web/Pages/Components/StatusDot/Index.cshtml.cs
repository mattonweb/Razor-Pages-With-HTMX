namespace HTMX.Application.Web.Pages.Components.StatusDot;

using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Status dot page, at /components/status-dot: each tone and size of the dot as an example with its code, drawn by
/// <see cref="StatusDotTagHelper"/>, which sits beside this page, so that the component is one folder.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Shows the page.
    /// </summary>
    public void OnGet()
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }
}
