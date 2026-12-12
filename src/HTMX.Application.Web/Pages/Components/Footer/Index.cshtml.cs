namespace HTMX.Application.Web.Pages.Components.Footer;

using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Footer page, at /components/footer: the foot of a front page for this application, its product and its links
/// grouped by where they lead, drawn by <see cref="FooterTagHelper"/>, which sits beside this page, so that the
/// component is one folder.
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
