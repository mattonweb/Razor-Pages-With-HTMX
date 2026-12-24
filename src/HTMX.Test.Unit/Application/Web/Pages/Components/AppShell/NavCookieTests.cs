namespace HTMX.Test.Unit.Application.Web.Pages.Components.AppShell;

using HTMX.Application.Web.Pages.Components.AppShell;
using Microsoft.AspNetCore.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="NavCookie"/> class: the shell's value it reads from
/// a request.
/// </summary>
[TestClass]
public sealed class NavCookieTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that only a cookie that says rail draws the nav a rail. One that says full must not draw it
    /// full, since that would cover every page in a narrow window.
    /// </summary>
    /// <param name="cookie">The cookie's value, or an empty string for no cookie.</param>
    /// <param name="expected">The shell's value expected, or an empty string for none.</param>
    [TestMethod]
    [DataRow("", "", DisplayName = "No cookie")]
    [DataRow("rail", "rail", DisplayName = "Rail")]
    [DataRow("full", "", DisplayName = "Full, which is never kept")]
    [DataRow("sideways", "", DisplayName = "A value that names nothing")]
    public void ShellValue_ACookie_GivesRailAlone(string cookie, string expected)
    {
        // Arrange (Given)
        DefaultHttpContext http = new DefaultHttpContext();
        if (cookie.Length > 0)
        {
            http.Request.Headers.Cookie = $"{NavCookie.Name}={cookie}";
        }

        // Act (When)
        string value = NavCookie.ShellValue(http.Request);

        // Assert (Then)
        Assert.AreEqual(expected, value, "Only a cookie that says rail should draw the nav a rail.");
    }

    #endregion Public Methods
}
