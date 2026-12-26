namespace HTMX.Test.Unit.Application.Web.Pages.Components.Carousel;

using System;
using System.Collections.Generic;
using HTMX.Application.Web.Pages.Components.Carousel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Carousel page, which shows
/// the slide its query string names, steps round the slides in a loop, and answers HTMX with the carousel alone.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page shows the slide its query string names, the nearest there is when it is out
    /// of range, says where it is, and sends Previous and Next round in a loop.
    /// </summary>
    /// <param name="slide">The query string's value, or <see langword="null"/>.</param>
    /// <param name="number">The slide's number, as the page keeps it.</param>
    /// <param name="previous">The slide Previous should go to.</param>
    /// <param name="next">The slide Next should go to.</param>
    [TestMethod]
    [DataRow(null, 1, 5, 2, DisplayName = "No slide named, the first, Previous to the last")]
    [DataRow(3, 3, 2, 4, DisplayName = "The third, between the second and the fourth")]
    [DataRow(5, 5, 4, 1, DisplayName = "The last, Next to the first")]
    [DataRow(9, 5, 4, 1, DisplayName = "Past the last, the last")]
    [DataRow(-2, 1, 5, 2, DisplayName = "Before the first, the first")]
    public void OnGet_ASlide_ShowsIt(int? slide, int number, int previous, int next)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(slide);

        // Assert (Then)
        Assert.AreEqual(
            (number, $"{number} of 5", CarouselSlides.All[number - 1].Title, previous, next),
            (page.Number, page.Place, page.Slide.Title, page.Previous, page.Next),
            "The page should show the slide named, or the nearest, with Previous and Next going round.");
    }

    /// <summary>
    /// Unit test to verify that the example with thumbnails shows the picture its own query string value names, the
    /// nearest there is when it is out of range, and goes round in a loop.
    /// </summary>
    /// <param name="chosen">The query string's value, or <see langword="null"/>.</param>
    /// <param name="number">The number of the picture that should show.</param>
    /// <param name="previous">The picture Previous should go to.</param>
    /// <param name="next">The picture Next should go to.</param>
    [TestMethod]
    [DataRow(null, 1, 3, 2, DisplayName = "No picture named, the first")]
    [DataRow(3, 3, 2, 1, DisplayName = "The last, Next to the first")]
    [DataRow(9, 3, 2, 1, DisplayName = "Past the last, the last")]
    public void Picture_ANumber_IsTheOneShown(int? chosen, int number, int previous, int next)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.ChosenPicture = chosen;

        // Assert (Then)
        Assert.AreEqual(
            (number, $"{number} of 3", CarouselPictures.All[number - 1].Title, previous, next),
            (page.PictureNumber, page.PicturePlace, page.Picture.Title, page.PreviousPicture, page.NextPicture),
            "The example should show the picture named, or the nearest, with Previous and Next going round.");
    }

    /// <summary>
    /// Unit test to verify that HTMX asking for a picture gets the example with thumbnails rather than the tour.
    /// </summary>
    [TestMethod]
    public void OnGet_PictureAskedForByHtmx_AnswersTheThumbnails()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.ChosenPicture = 1;

        // Act (When)
        IActionResult result = page.OnGet(null);

        // Assert (Then)
        Assert.AreEqual(
            IndexModel.ThumbnailsExample,
            (result as PartialViewResult)?.ViewName,
            "HTMX should get the example with thumbnails alone.");
    }

    /// <summary>
    /// Unit test to verify that HTMX asking for the carousel gets it alone, varying by the request type, with the
    /// heading left alone.
    /// </summary>
    [TestMethod]
    public void OnGet_PartialRequest_AnswersTheCarousel()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet(2);
        string vary = page.Response.Headers.Vary.ToString();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.TourPartial, "HX-Request-Type", false),
            ((result as PartialViewResult)?.ViewName, vary, page.HeadingFocused),
            "HTMX should get the carousel alone, varying by the request type, the heading left alone.");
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
        IActionResult result = page.OnGet(4);

        // Assert (Then)
        Assert.AreEqual(
            (true, focused),
            (result is PageResult, page.HeadingFocused),
            "The whole page should come back, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that a slide's address names it, and the first slide's has no query string.
    /// </summary>
    /// <param name="number">The slide's number.</param>
    /// <param name="value">The query string's value, or an empty string for none.</param>
    [TestMethod]
    [DataRow(1, "", DisplayName = "The first, no query string")]
    [DataRow(4, "4", DisplayName = "The fourth, named")]
    public void SlideRouteValues_ASlide_NamesIt(int number, string value)
    {
        // Arrange (Given)
        int slide = number;

        // Act (When)
        Dictionary<string, string> values = IndexModel.SlideRouteValues(slide);

        // Assert (Then)
        Assert.AreEqual(
            value,
            values.GetValueOrDefault(IndexModel.SlideKey, string.Empty),
            "The address should name the slide, except the first.");
    }

    /// <summary>
    /// Unit test to verify that a dot is named by its slide's number and title, and has an id of its own.
    /// </summary>
    [TestMethod]
    public void DotLabel_ASlide_NamesItsNumberAndTitle()
    {
        // Arrange (Given)
        const int Number = 2;

        // Act (When)
        string label = IndexModel.DotLabel(Number);
        string id = IndexModel.DotId(Number);

        // Assert (Then)
        Assert.AreEqual(
            ("Slide 2: " + CarouselSlides.All[1].Title, "carousel-slide-2"),
            (label, id),
            "The dot should be named by its slide's number and title, with an id of its own.");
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
            PageContext = PageRequests.Create(kind, "/Components/Carousel/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
