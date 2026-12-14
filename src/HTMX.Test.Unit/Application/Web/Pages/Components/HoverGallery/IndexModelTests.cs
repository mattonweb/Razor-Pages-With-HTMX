namespace HTMX.Test.Unit.Application.Web.Pages.Components.HoverGallery;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.HoverGallery;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Hover gallery page, which
/// previews the tour's first four slides, and whose heading takes the focus only when HTMX loaded it.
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
    /// Unit test to verify that the gallery shows the tour's first four slides, and is named for all of them.
    /// </summary>
    [TestMethod]
    public void Slides_Always_AreTheTourFirstFourNamedTogether()
    {
        // Arrange (Given)
        const string Expected = "The tour's first four slides: Organizations, Users, History and Components";

        // Act (When)
        string titles = string.Join(",", IndexModel.Slides.Select(static slide => slide.Title));

        // Assert (Then)
        Assert.AreEqual(
            ("Organizations,Users,History,Components", Expected),
            (titles, IndexModel.Label),
            "The gallery should show the tour's first four slides, named together.");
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
            PageContext = PageRequests.Create(kind, "/Components/HoverGallery/Index"),
        };
    }

    #endregion Private Methods
}
