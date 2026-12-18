namespace HTMX.Test.Unit.Application.Web.Pages.Components.Megamenu;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Megamenu;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Megamenu page, whose
/// heading takes the focus only when HTMX loaded it, and whose megamenu links every component page in the brand's five
/// sections.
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
    /// Unit test to verify that the megamenu's groups are the brand's five sections, in the brand's order.
    /// </summary>
    [TestMethod]
    public void Groups_Always_AreTheBrandsFiveSections()
    {
        // Arrange (Given)
        IReadOnlyList<MegamenuGroup> groups = IndexModel.Groups;

        // Act (When)
        string names = string.Join(",", groups.Select(static group => group.Name));

        // Assert (Then)
        Assert.AreEqual(
            "Layout,Navigation,Data display,Inputs,Feedback",
            names,
            "The groups should be the brand's five sections, in its order.");
    }

    /// <summary>
    /// Unit test to verify that every link leads to a component page under Pages/Components, no page twice, and that
    /// the page itself is among them.
    /// </summary>
    [TestMethod]
    public void Groups_Always_LinkEachComponentPageOnce()
    {
        // Arrange (Given)
        IReadOnlyList<MegamenuGroup> groups = IndexModel.Groups;

        // Act (When)
        string[] pages = [.. groups.SelectMany(static group => group.Links).Select(static link => link.Page)];
        int misplaced = pages.Count(static page =>
            !page.StartsWith("/Components/", StringComparison.Ordinal)
            || !page.EndsWith("/Index", StringComparison.Ordinal));

        // Assert (Then)
        Assert.AreEqual(
            (64, 64, 0, true),
            (pages.Length, pages.Distinct(StringComparer.Ordinal).Count(), misplaced, pages.Contains(IndexModel.Here)),
            "The groups should link 64 component pages once each, this page among them.");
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
            PageContext = PageRequests.Create(kind, "/Components/Megamenu/Index"),
        };
    }

    #endregion Private Methods
}
