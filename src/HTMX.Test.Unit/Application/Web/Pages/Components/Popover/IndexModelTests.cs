namespace HTMX.Test.Unit.Application.Web.Pages.Components.Popover;

using System;
using HTMX.Application.Web.Pages.Components.Popover;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Popover page, whose list
/// follows its filter and whose first popover asks for a supplier's details.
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
        page.OnGet(site: null);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that the list holds the suppliers at the sites chosen, and all of them when none is a site.
    /// </summary>
    /// <param name="sites">The sites, as sent, with commas between them.</param>
    /// <param name="chosen">How many of them are chosen.</param>
    /// <param name="shown">How many suppliers the list holds.</param>
    [TestMethod]
    [DataRow("", 0, 5, DisplayName = "None chosen")]
    [DataRow("North quay", 1, 2, DisplayName = "One site")]
    [DataRow("North quay,South quay", 2, 3, DisplayName = "Two sites")]
    [DataRow("Nowhere", 0, 5, DisplayName = "No such site")]
    public void OnGet_Sites_FilterTheList(string sites, int chosen, int shown)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(sites.Split(','));

        // Assert (Then)
        Assert.AreEqual(
            (chosen, shown),
            (page.Chosen.Count, page.Suppliers.Count),
            "The list should hold the suppliers at the sites chosen.");
    }

    /// <summary>
    /// Unit test to verify that a supplier's details are answered alone, and that an id no supplier has answers 404.
    /// </summary>
    [TestMethod]
    public void OnGetSupplier_FoundOrNot_AnswersItsDetailsOrNotFound()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult found = page.OnGetSupplier(10003);
        IActionResult missing = page.OnGetSupplier(99);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.SupplierPartial, true),
            ((found as PartialViewResult)?.ViewName, missing is NotFoundResult),
            "A supplier should be answered with its details, and an unknown id with 404.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the page as the framework would for one request, with TempData and what a partial needs to render.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        PageContext context = PageRequests.Create(kind, "/Components/Popover/Index");
        return new IndexModel
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    #endregion Private Methods
}
