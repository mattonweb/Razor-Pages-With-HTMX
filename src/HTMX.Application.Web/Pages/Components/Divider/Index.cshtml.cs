namespace HTMX.Application.Web.Pages.Components.Divider;

using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Divider page, at /components/divider: a project summary parted by a line, a choice of two ways in parted by a
/// labeled line, and a row of actions parted by a vertical line, each drawn by <see cref="DividerTagHelper"/>, which
/// sits beside this page, so that the component is one folder.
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
