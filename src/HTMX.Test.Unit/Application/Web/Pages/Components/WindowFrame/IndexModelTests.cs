namespace HTMX.Test.Unit.Application.Web.Pages.Components.WindowFrame;

using System;
using HTMX.Application.Web.Pages.Components.WindowFrame;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Window frame page, whose
/// console listens on the scheme and host the page was asked for, whose About box names the runtime, and whose heading
/// takes the focus only when HTMX loaded it.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus only when HTMX loaded the page.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_AnyRequest_FocusesTheHeadingOnlyForHtmx(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that the console listens on the scheme and host the page was asked for.
    /// </summary>
    [TestMethod]
    public void ListeningOn_AskedForOnAHost_IsThatSchemeAndHost()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.HttpContext.Request.Scheme = "https";
        page.HttpContext.Request.Host = new HostString("example.test:8080");

        // Act (When)
        string address = page.ListeningOn;

        // Assert (Then)
        Assert.AreEqual(
            "https://example.test:8080",
            address,
            "The console should listen on the scheme and host the page was asked for.");
    }

    /// <summary>
    /// Unit test to verify that the About box names the .NET runtime the application runs on.
    /// </summary>
    [TestMethod]
    public void Runtime_Always_NamesDotNet()
    {
        // Arrange (Given)
        const string Expected = ".NET ";

        // Act (When)
        string runtime = IndexModel.Runtime;

        // Assert (Then)
        Assert.IsTrue(
            runtime.StartsWith(Expected, StringComparison.Ordinal),
            $"The runtime should be named as .NET and its version, not \"{runtime}\".");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        return new IndexModel
        {
            PageContext = PageRequests.Create(kind, "/Components/WindowFrame/Index"),
        };
    }

    #endregion Private Methods
}
