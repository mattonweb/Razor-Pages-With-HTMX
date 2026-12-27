namespace HTMX.Application.Web.Pages.Components.ThemeController;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

/// <summary>
/// The Theme controller page, at /components/theme-controller, which explains the control in the header, and the
/// handler every page's control posts to. The control is drawn by <see cref="ThemeControllerTagHelper"/>, which sits
/// beside this page, so that the component is one folder, and the choice is kept by <see cref="ThemeCookie"/>.
/// </summary>
/// <remarks>
/// A press posts the mode chosen and the address of the page it was pressed on. The server keeps the choice in a
/// cookie; HTMX gets the control back with the choice pressed and morphs it into the header, and the application's
/// script sets the root element's mode from it. The answer also raises <see cref="ThemeChanged"/>, by which this page's
/// menu example, a second control, draws itself again. Without HTMX the post redirects to the page it was pressed on,
/// which the layout draws in the new mode.
/// </remarks>
public sealed class IndexModel : PageModel
{
    /// <summary>
    /// The event HTMX raises once a choice is kept, which a control elsewhere on the page listens for.
    /// </summary>
    public const string ThemeChanged = "theme-changed";

    // Where a press goes back to when the address it sent is not one of this application's.
    private const string Home = "/";

    /// <summary>
    /// Gets a value indicating whether the page's heading takes the focus: when HTMX loaded the page, as by a boosted
    /// link or Back, since HTMX moves the keyboard nowhere itself.
    /// </summary>
    public bool HeadingFocused { get; private set; }

    /// <summary>
    /// Gets the mode chosen, which the menu example draws.
    /// </summary>
    public ThemeChoice Choice { get; private set; }

    /// <summary>
    /// Shows the page.
    /// </summary>
    public void OnGet()
    {
        this.Choice = ThemeCookie.Read(this.Request);
        this.HeadingFocused = HtmxHeaders.IsHtmxRequest(this.Request);
    }

    /// <summary>
    /// Keeps the mode chosen: HTMX gets the control with it pressed, and the browser on its own is sent back to the
    /// page the control was pressed on.
    /// </summary>
    /// <param name="theme">The mode chosen: system, light or dark.</param>
    /// <param name="returnUrl">The address of the page the control was pressed on.</param>
    /// <returns>The control for HTMX; a redirect otherwise; bad request for a mode there is not.</returns>
    public IActionResult OnPost(string? theme, string? returnUrl)
    {
        ThemeChoice? chosen = Parse(theme);
        if (chosen is null)
        {
            return this.BadRequest();
        }

        ThemeChoice choice = chosen.Value;
        ThemeCookie.Write(this.Response, choice);
        string back = returnUrl is not null && this.Url.IsLocalUrl(returnUrl) ? returnUrl : Home;
        if (!HtmxHeaders.IsHtmxRequest(this.Request))
        {
            return this.LocalRedirect(back);
        }

        HtmxHeaders.RaiseEvent(this.Response, ThemeChanged);
        return this.Partial(ThemeControl.Partial, new ThemeControl { Choice = choice, ReturnUrl = back });
    }

    /// <summary>
    /// Reads the mode a button sent by the name it posts, and nothing else: not a number, as an enum would take.
    /// </summary>
    /// <param name="theme">The mode's name.</param>
    /// <returns>The mode, or <see langword="null"/> for a name that is not one.</returns>
    private static ThemeChoice? Parse(string? theme)
    {
        return theme switch
        {
            "system" =>
                ThemeChoice.System,
            "light" =>
                ThemeChoice.Light,
            "dark" =>
                ThemeChoice.Dark,
            _ =>
                null,
        };
    }
}
