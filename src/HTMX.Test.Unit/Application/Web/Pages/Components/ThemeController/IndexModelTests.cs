namespace HTMX.Test.Unit.Application.Web.Pages.Components.ThemeController;

using System;
using HTMX.Application.Web.Pages.Components.ThemeController;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Theme controller page and
/// the handler every page's control posts to, which keeps the choice and answers with the control for HTMX and with a
/// redirect to the page it was pressed on otherwise.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading is focused only when HTMX loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public void OnGet_AnyRequest_FocusesTheHeadingForHtmx(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should be focused only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that a choice sent by HTMX is kept and answered with the control, the choice pressed.
    /// </summary>
    [TestMethod]
    public void OnPost_HtmxRequest_AnswersTheControl()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        PartialViewResult? partial = page.OnPost("dark", "/organizations?page=2") as PartialViewResult;
        ThemeControl? control = partial?.Model as ThemeControl;
        bool kept = page.Response.Headers.SetCookie.ToString().StartsWith("theme=dark;", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (ThemeControl.Partial, ThemeChoice.Dark, "/organizations?page=2", true),
            (partial?.ViewName, control?.Choice, control?.ReturnUrl, kept),
            "HTMX should get the control with Dark pressed and the page's address, and the cookie keep it.");
    }

    /// <summary>
    /// Unit test to verify that a choice sent without HTMX redirects to the page it was pressed on, or home when the
    /// address is not one of this application's.
    /// </summary>
    /// <param name="returnUrl">The address sent.</param>
    /// <param name="expected">The address redirected to.</param>
    [TestMethod]
    [DataRow("/users", "/users", DisplayName = "A page of this application")]
    [DataRow("https://example.com/", "/", DisplayName = "Another site")]
    [DataRow(null, "/", DisplayName = "No address")]
    public void OnPost_WithoutHtmx_RedirectsBack(string? returnUrl, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        LocalRedirectResult? redirect = page.OnPost("light", returnUrl) as LocalRedirectResult;

        // Assert (Then)
        Assert.AreEqual(
            expected,
            redirect?.Url,
            "The post should redirect to the page it was pressed on, or home.");
    }

    /// <summary>
    /// Unit test to verify that a mode there is not, a number among them, is refused and keeps nothing.
    /// </summary>
    /// <param name="theme">The mode sent.</param>
    [TestMethod]
    [DataRow("purple", DisplayName = "A name that is not a mode")]
    [DataRow("1", DisplayName = "A number")]
    [DataRow(null, DisplayName = "None")]
    public void OnPost_UnknownMode_ReturnsBadRequest(string? theme)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnPost(theme, "/");

        // Assert (Then)
        Assert.AreEqual(
            (true, 0),
            (result is BadRequestResult, page.Response.Headers.SetCookie.Count),
            "A mode there is not should be refused, with no cookie.");
    }

    /// <summary>
    /// Unit test to verify that a choice raises an event for another control on the page when HTMX sent it, and only
    /// then.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="expected">The event raised, or an empty string.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), IndexModel.ThemeChanged, DisplayName = "Sent by HTMX")]
    [DataRow(nameof(HtmxRequest.None), "", DisplayName = "Sent by the browser")]
    public void OnPost_AChoice_RaisesTheEventForHtmx(string kind, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnPost("dark", "/");

        // Assert (Then)
        Assert.AreEqual(
            expected,
            page.Response.Headers["HX-Trigger"].ToString(),
            "Only HTMX should be asked to raise the event.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with the metadata a partial answer needs and an address helper.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/ThemeController/Index");
        return new IndexModel
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            Url = new StubUrlHelper(context),
        };
    }

    #endregion Private Methods
}
