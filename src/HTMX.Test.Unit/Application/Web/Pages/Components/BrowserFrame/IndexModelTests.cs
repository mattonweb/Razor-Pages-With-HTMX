namespace HTMX.Test.Unit.Application.Web.Pages.Components.BrowserFrame;

using System;
using HTMX.Application.Web.Pages.Components.BrowserFrame;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Browser frame page, whose
/// frames show the address of each view from the host the page was asked for, and whose heading takes the focus only
/// when HTMX loaded it.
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
    /// Unit test to verify that each frame's address is the host the page was asked for, then the view's path.
    /// </summary>
    [TestMethod]
    public void Addresses_AskedForOnAHost_StartWithThatHost()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.HttpContext.Request.Host = new HostString("example.test:8080");

        // Act (When)
        (string, string) addresses = (page.HomeAddress, page.CarouselAddress);

        // Assert (Then)
        Assert.AreEqual(
            ("example.test:8080/Index", "example.test:8080/Components/Carousel/Index?slide=2"),
            addresses,
            "Each address should be the host, then the view's path and query string.");
    }

    /// <summary>
    /// Unit test to verify that the second frame shows the Carousel page's second slide.
    /// </summary>
    [TestMethod]
    public void CarouselSlide_Always_IsTheSecond()
    {
        // Arrange (Given)
        int slide = IndexModel.Slide;

        // Act (When)
        string title = IndexModel.CarouselSlide.Title;

        // Assert (Then)
        Assert.AreEqual(
            (2, "Users"),
            (slide, title),
            "The second frame should show the second slide, Users.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with an address builder.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/BrowserFrame/Index");
        return new IndexModel
        {
            PageContext = context,
            Url = new StubUrlHelper(context),
        };
    }

    #endregion Private Methods
}
