namespace HTMX.Test.Unit.Application.Web.Pages.Components.Dock;

using System;
using System.Collections.Generic;
using HTMX.Application.Web.Pages.Components.Dock;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Dock page, whose place
/// shown is in the query string, answered with the phone's screen alone to HTMX and the whole page otherwise.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page shows the place the query string names, or the first when it names none.
    /// </summary>
    /// <param name="place">The place's name in the query string, or <see langword="null"/> for none.</param>
    /// <param name="label">The label of the place that should be shown.</param>
    [TestMethod]
    [DataRow(null, "Home", DisplayName = "No place named, the first")]
    [DataRow("users", "Users", DisplayName = "Users, named")]
    [DataRow("nowhere", "Home", DisplayName = "A name of no place, the first")]
    public void OnGet_APlace_ShowsIt(string? place, string label)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(place);

        // Assert (Then)
        Assert.AreEqual(
            label,
            page.Current.Label,
            "The page should show the place named, or the first.");
    }

    /// <summary>
    /// Unit test to verify that HTMX asking for a place gets the phone's screen alone, the answer varying by the
    /// request type, and the heading left alone.
    /// </summary>
    [TestMethod]
    public void OnGet_PartialRequest_AnswersTheScreen()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet("organizations");
        string vary = page.Response.Headers.Vary.ToString();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.ScreenPartial, "HX-Request-Type", false),
            ((result as PartialViewResult)?.ViewName, vary, page.HeadingFocused),
            "HTMX should get the screen alone, varying by the request type, the heading left alone.");
    }

    /// <summary>
    /// Unit test to verify that a request for the whole page gets it, its heading focused only when HTMX loaded it.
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
        IActionResult result = page.OnGet("users");

        // Assert (Then)
        Assert.AreEqual(
            (true, focused),
            (result is PageResult, page.HeadingFocused),
            "The whole page should come back, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that a place's address names it, except the first's, and that its link has an id of its
    /// own.
    /// </summary>
    /// <param name="index">The place's position in the dock, from 0.</param>
    /// <param name="value">The place's name in the query string, or an empty one for none.</param>
    /// <param name="id">The id of its link.</param>
    [TestMethod]
    [DataRow(0, "", "dock-home", DisplayName = "Home, no query string")]
    [DataRow(2, "users", "dock-users", DisplayName = "Users, named")]
    public void PlaceRouteValues_APlace_NamesIt(int index, string value, string id)
    {
        // Arrange (Given)
        DockPlace place = DockPlaces.All[index];

        // Act (When)
        Dictionary<string, string> values = IndexModel.PlaceRouteValues(place);

        // Assert (Then)
        Assert.AreEqual(
            (value, id),
            (values.GetValueOrDefault(IndexModel.PlaceKey, string.Empty), IndexModel.LinkId(place)),
            "The address should name the place, except the first, and its link should have an id of its own.");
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
            PageContext = PageRequests.Create(kind, "/Components/Dock/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
