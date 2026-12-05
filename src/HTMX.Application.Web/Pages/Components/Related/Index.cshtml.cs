namespace HTMX.Application.Web.Pages.Components.Related;

using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Related-record link page, at /components/related: another record, named by a link led by its type's icon,
/// drawn by <see cref="RelatedTagHelper"/>, which sits beside this page, so that the component is one folder, with
/// links to invented people in a record's fields and in a sentence.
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
