namespace HTMX.Application.Web.Pages.Components.Breadcrumbs;

using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Breadcrumbs page, at /components/breadcrumbs: where a page sits, shown by the page's own trail, drawn by
/// <see cref="BreadcrumbsTagHelper"/>, which sits beside this page, so that the component is one folder.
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
