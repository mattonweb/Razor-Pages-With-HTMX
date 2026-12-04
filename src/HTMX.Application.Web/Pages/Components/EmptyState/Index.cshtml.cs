namespace HTMX.Application.Web.Pages.Components.EmptyState;

using System.Linq;
using HTMX.Application.Web.Pages.Components.Pager;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Empty state page, at /components/empty-state: what a list or a record shows when it has nothing to show, one of
/// each kind the application has, drawn by <see cref="EmptyStateTagHelper"/>, which sits beside this page, so that the
/// component is one folder.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// Gets the number of an order that does not exist, which the sample for an address that names nothing gives: one
    /// past the Pager page's last order, so that its Back to orders link leads to orders that do.
    /// </summary>
    public static long MissingOrder => PagerSamples.All.Max(static sample => sample.Number) + 1;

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
