namespace HTMX.Test.Unit.Application.Web.Pages.Components.Alert;

using System;
using HTMX.Application.Web.Pages.Components.Alert;
using Microsoft.AspNetCore.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="AnnouncementCookie"/> class: what it reads from a
/// request, and the cookie it writes or takes away.
/// </summary>
[TestClass]
public sealed class AnnouncementCookieTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that only the value the cookie keeps counts as dismissed.
    /// </summary>
    /// <param name="cookie">The cookie's value, or an empty string for no cookie.</param>
    /// <param name="expected">Whether the announcement was dismissed.</param>
    [TestMethod]
    [DataRow("", false, DisplayName = "No cookie")]
    [DataRow("dismissed", true, DisplayName = "Dismissed")]
    [DataRow("other", false, DisplayName = "Another value")]
    public void IsDismissed_ACookie_ReadsIt(string cookie, bool expected)
    {
        // Arrange (Given)
        DefaultHttpContext http = new DefaultHttpContext();
        if (cookie.Length > 0)
        {
            http.Request.Headers.Cookie = $"{AnnouncementCookie.Name}={cookie}";
        }

        // Act (When)
        bool dismissed = AnnouncementCookie.IsDismissed(http.Request);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            dismissed,
            "Only the value the cookie keeps should count as dismissed.");
    }

    /// <summary>
    /// Unit test to verify that dismissing writes the cookie, for the server alone, and showing again takes it away.
    /// </summary>
    /// <param name="dismissed">Whether the announcement was dismissed.</param>
    /// <param name="start">How the header should start.</param>
    [TestMethod]
    [DataRow(true, "announcement=dismissed;", DisplayName = "Dismissed")]
    [DataRow(false, "announcement=; expires=Thu, 01 Jan 1970", DisplayName = "Shown again")]
    public void Write_AChoice_KeepsOrForgetsIt(bool dismissed, string start)
    {
        // Arrange (Given)
        DefaultHttpContext http = new DefaultHttpContext();

        // Act (When)
        AnnouncementCookie.Write(http.Response, dismissed);
        string header = http.Response.Headers.SetCookie.ToString();
        bool kept = header.StartsWith(start, StringComparison.Ordinal);
        bool serverOnly = header.Contains("httponly", StringComparison.Ordinal);

        // Assert (Then)
        Assert.IsTrue(
            kept && serverOnly,
            $"The cookie should start \"{start}\" and be the server's alone, not \"{header}\".");
    }

    #endregion Public Methods
}
