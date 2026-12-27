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
    /// Unit test to verify that the from-and-to example shows the projects in its range, kept within the scale and in
    /// order, and raises its lower thumb past the middle of the scale.
    /// </summary>
    /// <param name="from">The smallest team sent, or <see langword="null"/>.</param>
    /// <param name="to">The largest team sent, or <see langword="null"/>.</param>
    /// <param name="range">The range shown.</param>
    /// <param name="found">What the live region says.</param>
    /// <param name="raised">Whether the lower thumb is on top.</param>
    [TestMethod]
    [DataRow(null, null, "5-12", "4 of 8 projects: Beacon, Compass, Harbor, Orchard", false, DisplayName = "No range")]
    [DataRow(
        8,
        3,
        "3-8",
        "4 of 8 projects: Atlas, Beacon, Compass, Orchard",
        false,
        DisplayName = "The wrong way round")]
    [DataRow(
        1,
        99,
        "2-20",
        "8 of 8 projects: Atlas, Beacon, Compass, Harbor, Lantern, Meadow, Orchard, Summit",
        false,
        DisplayName = "Past the scale")]
    [DataRow(20, 20, "20-20", "1 of 8 projects: Summit", true, DisplayName = "Both at the highest")]
    [DataRow(9, 11, "9-11", "0 of 8 projects", false, DisplayName = "None in the range")]
    public void OnGet_ARange_ShowsTheProjectsInIt(int? from, int? to, string range, string found, bool raised)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(null, from, to);

        // Assert (Then)
        Assert.AreEqual(
            (range, found, raised),
            ($"{page.From}-{page.To}", page.Between, page.FromRaised),
            "The example should show the projects in the range, kept within the scale and in order.");
    }

    /// <summary>
    /// Unit test to verify that a size's place along the scale is a percentage, its decimals after a point.
    /// </summary>
    /// <param name="size">The size.</param>
    /// <param name="expected">Its place.</param>
    [TestMethod]
    [DataRow(2, "0%", DisplayName = "The lowest")]
    [DataRow(5, "16.67%", DisplayName = "Between two whole percentages")]
    [DataRow(20, "100%", DisplayName = "The highest")]
    public void PlaceOf_ASize_SaysHowFarAlongItIs(int size, string expected)
    {
        // Act (When)
        string place = IndexModel.PlaceOf(size);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            place,
            "The place should be the size's share of the scale.");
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
    /// Unit test to verify that the page loaded whole gets the whole page, its heading focused only when HTMX loaded
    /// it.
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
