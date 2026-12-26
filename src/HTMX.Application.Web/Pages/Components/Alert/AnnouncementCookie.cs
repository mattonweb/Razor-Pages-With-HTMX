namespace HTMX.Application.Web.Pages.Components.Alert;

using System;
using Microsoft.AspNetCore.Http;

/// <summary>
/// Keeps in a cookie that the user has dismissed the Alert page's announcement, so that the server leaves it out of
/// every page it draws after.
/// </summary>
/// <remarks>
/// The browser holds the cookie until it closes, which is long enough for a sample. The server alone reads it, so
/// script cannot reach it, and it goes over HTTPS only, which browsers relax for an application on this machine's own
/// address. An application whose users sign in would keep this with the user's record instead, so that it holds on every
/// device they use.
/// </remarks>
public static class AnnouncementCookie
{
    /// <summary>
    /// The cookie's name.
    /// </summary>
    public const string Name = "announcement";

    // The one value kept; an announcement still shown is the absence of the cookie.
    private const string DismissedValue = "dismissed";

    /// <summary>
    /// Says whether a request's user has dismissed the announcement.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <returns>Whether it was dismissed.</returns>
    public static bool IsDismissed(HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return request.Cookies[Name] == DismissedValue;
    }

    /// <summary>
    /// Keeps that the announcement was dismissed, or forgets it, so that it shows again.
    /// </summary>
    /// <param name="response">The response that keeps it.</param>
    /// <param name="dismissed">Whether it was dismissed.</param>
    public static void Write(HttpResponse response, bool dismissed)
    {
        ArgumentNullException.ThrowIfNull(response);
        CookieOptions options = new CookieOptions
        {
            HttpOnly = true,
            Path = "/components/alert",
            SameSite = SameSiteMode.Lax,
            Secure = true,
        };
        if (!dismissed)
        {
            response.Cookies.Delete(Name, options);
            return;
        }

        response.Cookies.Append(Name, DismissedValue, options);
    }
}
