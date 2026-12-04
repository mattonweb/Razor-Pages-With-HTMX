namespace HTMX.Application.Web.Pages.Components.Hero;

using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Hero page, at /components/hero: the opening of a landing page, drawn by <see cref="HeroTagHelper"/>, which sits
/// beside this page, so that the component is one folder, with a sample that opens a landing page for invented
/// projects.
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
