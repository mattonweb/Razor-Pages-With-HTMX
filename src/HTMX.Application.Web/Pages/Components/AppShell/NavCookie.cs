namespace HTMX.Application.Web.Pages.Components.AppShell;

using System;
using Microsoft.AspNetCore.Http;

/// <summary>
/// Reads the cookie that keeps the side nav a rail, so that the server draws every page's nav as the user left it,
/// from the start.
/// </summary>
/// <remarks>
/// The menu button needs script, so the application's script writes the cookie, as the button is pressed in a window
/// wide enough for the full nav, and no request is needed. Only the rail is kept, since the full nav is what a wide
/// window has without a choice, and pressing the button again takes the cookie away. In a narrow window the full nav
/// covers the page and closes with a link, so what the button does there is not kept.
/// </remarks>
public static class NavCookie
{
    /// <summary>
    /// The cookie's name, which the application's script also writes.
    /// </summary>
    public const string Name = "nav";

    // The one value kept, which is also the shell's data-nav for it.
    private const string Rail = "rail";

    /// <summary>
    /// Gives the shell's <c>data-nav</c> for a request, which the <c>rail:</c> variant in app.css reads.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <returns><c>rail</c> when the user chose it; otherwise an empty string, which leaves the nav to the window's
    /// width.</returns>
    public static string ShellValue(HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return request.Cookies[Name] == Rail ? Rail : string.Empty;
    }
}
