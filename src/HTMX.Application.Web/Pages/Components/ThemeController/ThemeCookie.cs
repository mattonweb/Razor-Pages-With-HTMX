namespace HTMX.Application.Web.Pages.Components.ThemeController;

using System;
using Microsoft.AspNetCore.Http;

/// <summary>
/// Keeps the theme a user chose in a cookie, which the server reads to draw every page in that mode from the start.
/// </summary>
/// <remarks>
/// The cookie is read by the server alone, so script cannot reach it, and it is sent with every request to the
/// application, including one that arrives from a link on another site, so that the page it opens is drawn in the
/// mode chosen. It goes over HTTPS only, which browsers relax for an application on this machine's own address, as
/// it runs while it is developed. System is the absence of the cookie.
/// </remarks>
public static class ThemeCookie
{
    /// <summary>
    /// The cookie's name.
    /// </summary>
    public const string Name = "theme";

    // How long the choice is kept after it is made.
    private static readonly TimeSpan Kept = TimeSpan.FromDays(365);

    /// <summary>
    /// Reads the mode a request's user chose.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <returns>The choice, or <see cref="ThemeChoice.System"/> when there is none or the cookie holds no mode.</returns>
    public static ThemeChoice Read(HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        string? value = request.Cookies[Name];
        return value switch
        {
            "light" =>
                ThemeChoice.Light,
            "dark" =>
                ThemeChoice.Dark,
            _ =>
                ThemeChoice.System,
        };
    }

    /// <summary>
    /// Keeps a choice, or takes the cookie away for <see cref="ThemeChoice.System"/>.
    /// </summary>
    /// <param name="response">The response that keeps it.</param>
    /// <param name="choice">The choice.</param>
    public static void Write(HttpResponse response, ThemeChoice choice)
    {
        ArgumentNullException.ThrowIfNull(response);
        CookieOptions options = new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            MaxAge = Kept,
            Path = "/",
            SameSite = SameSiteMode.Lax,
            Secure = true,
        };
        if (choice == ThemeChoice.System)
        {
            response.Cookies.Delete(Name, options);
            return;
        }

        response.Cookies.Append(Name, RootValue(choice), options);
    }

    /// <summary>
    /// Gives the value of the root element's <c>data-theme</c> for a choice, which the stylesheet's tokens read: they
    /// pin a mode for <c>light</c> and <c>dark</c>, and for <c>system</c> pin none, so the page follows the operating
    /// system.
    /// </summary>
    /// <param name="choice">The choice.</param>
    /// <returns><c>system</c>, <c>light</c> or <c>dark</c>, which is also the name its button posts.</returns>
    public static string RootValue(ThemeChoice choice)
    {
        return choice switch
        {
            ThemeChoice.Light =>
                "light",
            ThemeChoice.Dark =>
                "dark",
            _ =>
                "system",
        };
    }
}
