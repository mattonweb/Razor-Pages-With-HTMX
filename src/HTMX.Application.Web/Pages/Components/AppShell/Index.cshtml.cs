namespace HTMX.Application.Web.Pages.Components.AppShell;

using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The App shell page, at /components/app-shell: the frame around every page, this one included, which is its sample,
/// drawn in the layout by <see cref="AppShellTagHelper"/>, which sits beside this page, so that the component is one
/// folder. Its HTMX section ends with a clock only a signed-in visitor may read, which <see cref="ClockModel"/> answers,
/// and a room only a visitor with a pass may enter, which <see cref="RoomModel"/> answers.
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
