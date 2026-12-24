namespace HTMX.Application.Web.Pages;

using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The comparison page, at /comparison: how a single-page application and this one each meet the same needs, and when
/// each is the better choice.
/// </summary>
public sealed class ComparisonModel : PageModel
{
    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by the side
    /// nav's boosted link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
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
