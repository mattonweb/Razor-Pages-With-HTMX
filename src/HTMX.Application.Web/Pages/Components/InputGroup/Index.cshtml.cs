namespace HTMX.Application.Web.Pages.Components.InputGroup;

using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Input group page, at /components/input-group: each kind of group as an example with its code, drawn by
/// <see cref="InputGroupTagHelper"/>, which sits beside this page, so that the component is one folder. One example
/// checks an invented site's address, which is in the query string, and keeps nothing.
/// </summary>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link, since HTMX moves the keyboard nowhere itself, and not when the browser loaded it on its own.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the name checked, in small letters, or <see langword="null"/> when none was.
    /// </summary>
    public string? Site { get; private set; }

    /// <summary>
    /// Gets why the name cannot be used, or <see langword="null"/> when it is free or none was checked.
    /// </summary>
    public string? Refusal { get; private set; }

    /// <summary>
    /// Shows the page, with the answer about a name when the address holds one. HTMX takes the field out of the same
    /// page.
    /// </summary>
    /// <param name="site">The name to check, or <see langword="null"/>.</param>
    public void OnGet(string? site)
    {
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
        if (site is null)
        {
            return;
        }

        this.Site = site.Trim().ToLowerInvariant();
        this.Refusal = InputGroupSites.RefusalOf(this.Site);
    }
}
