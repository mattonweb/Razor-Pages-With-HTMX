namespace HTMX.Test.Unit.Application.Web.Pages.Components.ThemeController;

using System;
using HTMX.Application.Web.Pages.Components.ThemeController;
using Microsoft.AspNetCore.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ThemeCookie"/> class: the choice it reads from a
/// request, the cookie it writes or takes away, and the root element's value for each choice.
/// </summary>
[TestClass]
public sealed class ThemeCookieTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a request's cookie is read as the choice it names, and anything else as System.
    /// </summary>
    /// <param name="cookie">The cookie's value, or an empty string for no cookie.</param>
    /// <param name="expected">The choice expected, by its name.</param>
    [TestMethod]
    [DataRow("", nameof(ThemeChoice.System), DisplayName = "No cookie")]
    [DataRow("light", nameof(ThemeChoice.Light), DisplayName = "Light")]
    [DataRow("dark", nameof(ThemeChoice.Dark), DisplayName = "Dark")]
    [DataRow("purple", nameof(ThemeChoice.System), DisplayName = "A value that names no mode")]
    public void Read_ACookie_ReadsTheChoice(string cookie, string expected)
    {
        // Arrange (Given)
        DefaultHttpContext http = new DefaultHttpContext();
        if (cookie.Length > 0)
        {
            http.Request.Headers.Cookie = $"{ThemeCookie.Name}={cookie}";
        }

        // Act (When)
        ThemeChoice choice = ThemeCookie.Read(http.Request);

        // Assert (Then)
        Assert.AreEqual(
            Enum.Parse<ThemeChoice>(expected),
            choice,
            "The cookie should be read as the choice it names, and anything else as System.");
    }

    /// <summary>
    /// Unit test to verify that a mode chosen is kept for a year in a cookie only the server reads, sent over HTTPS
    /// and with links from other sites.
    /// </summary>
    [TestMethod]
    public void Write_Dark_KeepsItInACookie()
    {
        // Arrange (Given)
        DefaultHttpContext http = new DefaultHttpContext();

        // Act (When)
        ThemeCookie.Write(http.Response, ThemeChoice.Dark);
        string header = http.Response.Headers.SetCookie.ToString();
        bool dark = header.StartsWith("theme=dark;", StringComparison.Ordinal);
        bool year = header.Contains("max-age=31536000", StringComparison.Ordinal);
        bool secure = header.Contains("secure", StringComparison.Ordinal);
        bool lax = header.Contains("samesite=lax", StringComparison.Ordinal);
        bool serverOnly = header.Contains("httponly", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (true, true, true, true, true),
            (dark, year, secure, lax, serverOnly),
            $"The cookie should keep dark for a year, secure, lax and for the server alone, not \"{header}\".");
    }

    /// <summary>
    /// Unit test to verify that System takes the cookie away.
    /// </summary>
    [TestMethod]
    public void Write_System_TakesTheCookieAway()
    {
        // Arrange (Given)
        DefaultHttpContext http = new DefaultHttpContext();

        // Act (When)
        ThemeCookie.Write(http.Response, ThemeChoice.System);
        string header = http.Response.Headers.SetCookie.ToString();
        bool emptied = header.StartsWith("theme=;", StringComparison.Ordinal);
        bool expired = header.Contains("expires=Thu, 01 Jan 1970", StringComparison.Ordinal);

        // Assert (Then)
        Assert.IsTrue(
            emptied && expired,
            $"System should take the cookie away, not \"{header}\".");
    }

    /// <summary>
    /// Unit test to verify that each choice gives the root element's value, which is also the name its button posts.
    /// </summary>
    /// <param name="choice">The choice, by its name.</param>
    /// <param name="expected">The value expected.</param>
    [TestMethod]
    [DataRow(nameof(ThemeChoice.System), "system", DisplayName = "System")]
    [DataRow(nameof(ThemeChoice.Light), "light", DisplayName = "Light")]
    [DataRow(nameof(ThemeChoice.Dark), "dark", DisplayName = "Dark")]
    public void RootValue_AChoice_GivesItsName(string choice, string expected)
    {
        // Act (When)
        string value = ThemeCookie.RootValue(Enum.Parse<ThemeChoice>(choice));

        // Assert (Then)
        Assert.AreEqual(
            expected,
            value,
            "The root element's value should name the choice.");
    }

    #endregion Public Methods
}
