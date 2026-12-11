namespace HTMX.Test.Unit.Application.Web.Pages.Components.RangeSlider;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.RangeSlider;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Range slider page, which
/// shows the projects whose team is no larger than the size its query string names, kept within the slider's scale,
/// and answers HTMX with the list and its count alone.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page limits the projects to the size the query string names, kept within the
    /// slider's scale, and counts them.
    /// </summary>
    /// <param name="size">The size, as the query string names it, or <see langword="null"/>.</param>
    /// <param name="shown">The size shown.</param>
    /// <param name="names">The projects shown, in order.</param>
    [TestMethod]
    [DataRow(8, 8, "Atlas,Beacon,Compass,Lantern,Orchard", DisplayName = "Eight people")]
    [DataRow(null, 20, "Atlas,Beacon,Compass,Harbor,Lantern,Meadow,Orchard,Summit", DisplayName = "No size")]
    [DataRow(1, 2, "Lantern", DisplayName = "Below the scale")]
    [DataRow(99, 20, "Atlas,Beacon,Compass,Harbor,Lantern,Meadow,Orchard,Summit", DisplayName = "Above the scale")]
    public void OnGet_ASize_ShowsTheProjectsNoLarger(int? size, int shown, string names)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(size);
        string projects = string.Join(",", page.Projects.Select(static project => project.Name));

        // Assert (Then)
        Assert.AreEqual(
            (shown, names),
            (page.Size, projects),
            "The page should show the projects no larger than the size, kept within the scale.");
    }

    /// <summary>
    /// Unit test to verify that the count says how many projects show of how many.
    /// </summary>
    [TestMethod]
    public void Count_AfterASize_SaysHowManyShow()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(5);

        // Assert (Then)
        Assert.AreEqual(
            "Showing 3 of 8 projects",
            page.Count,
            "The count should say how many projects show of how many.");
    }

    /// <summary>
    /// Unit test to verify that HTMX asking for the list gets it alone with its count, with a cache told to keep it
    /// apart from the page, and the heading left alone.
    /// </summary>
    [TestMethod]
    public void OnGet_PartialRequest_AnswersTheListAndItsCount()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet(12);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.ProjectsAnswerPartial, "HX-Request-Type", false),
            ((result as PartialViewResult)?.ViewName, page.Response.Headers.Vary.ToString(), page.HeadingFocused),
            "HTMX should get the list and its count alone, varying by the request type, with the heading left alone.");
    }

    /// <summary>
    /// Unit test to verify that the page loaded whole gets the whole page, its heading focused only when HTMX loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_WholePageRequest_AnswersThePage(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = page.OnGet(null);

        // Assert (Then)
        Assert.AreEqual(
            (true, focused),
            (result is PageResult, page.HeadingFocused),
            "The whole page should come back, its heading focused only when HTMX loaded it.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with the metadata a partial answer needs.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        return new IndexModel
        {
            PageContext = PageRequests.Create(kind, "/Components/RangeSlider/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
