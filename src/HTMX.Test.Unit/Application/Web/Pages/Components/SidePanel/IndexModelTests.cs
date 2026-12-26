namespace HTMX.Test.Unit.Application.Web.Pages.Components.SidePanel;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.SidePanel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Side panel page, whose
/// sample shows the supplier the query string selects in its side panel, and answers HTMX with its card alone.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus when HTMX loaded the page, as a boosted link or Back
    /// does, and not when the browser loaded it on its own.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_LoadedByHtmx_FocusesTheHeading(string kind, bool focused)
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

    /// <summary>
    /// Unit test to verify that a supplier HTMX asked for from the sample answers with its card alone, the panel open
    /// on that supplier, and moves no keyboard to the page's heading.
    /// </summary>
    [TestMethod]
    public void OnGet_PartialRequest_AnswersTheSampleAlone()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet(10003);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.SamplePartial, "Placeholder Parts", false),
            ((result as PartialViewResult)?.ViewName, page.Selected?.Name, page.HeadingFocused),
            "HTMX should get the sample alone, its panel on the supplier, and the heading left alone.");
    }

    /// <summary>
    /// Unit test to verify that the panel shows the supplier the query string selects, and stays closed when it
    /// selects none or one no supplier has.
    /// </summary>
    /// <param name="selected">The id sent, or a negative number for none.</param>
    /// <param name="expected">The name of the supplier shown, or an empty string for none.</param>
    [TestMethod]
    [DataRow(-1, "", DisplayName = "None, closed")]
    [DataRow(10002, "Sample Supplies", DisplayName = "A supplier, shown")]
    [DataRow(99, "", DisplayName = "An id no supplier has, closed")]
    public void OnGet_SupplierSelected_ShowsItInThePanel(int selected, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        int? sent = selected < 0 ? null : selected;

        // Act (When)
        page.OnGet(sent);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            page.Selected?.Name ?? string.Empty,
            "The panel should show the supplier selected, or stay closed.");
    }

    /// <summary>
    /// Unit test to verify that only the supplier the panel shows is selected, for its row.
    /// </summary>
    [TestMethod]
    public void IsSelected_SupplierShown_SelectsOnlyItsRow()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.OnGet(10005);

        // Act (When)
        int selected = 0;
        foreach (SidePanelSample row in page.Rows)
        {
            selected += page.IsSelected(row) ? row.Id : 0;
        }

        // Assert (Then)
        Assert.AreEqual(
            10005,
            selected,
            "Only Test Timber's row should be selected.");
    }

    /// <summary>
    /// Unit test to verify that a supplier's link is named by its id, which the panel names as the link that opened it.
    /// </summary>
    [TestMethod]
    public void LinkId_ASupplier_NamesItsLink()
    {
        // Arrange (Given)
        SidePanelSample sample = SidePanelSamples.All.First(static supplier => supplier.Id == 10003);

        // Act (When)
        string id = IndexModel.LinkId(sample);

        // Assert (Then)
        Assert.AreEqual(
            "supplier-10003",
            id,
            "The link should be named by the supplier's id.");
    }

    /// <summary>
    /// Unit test to verify that a request that passes answers HTMX with the closed panel in place of the open one, its
    /// form empty, the button that opens it focused, and a toast.
    /// </summary>
    [TestMethod]
    public void OnPost_ARequestByHtmx_AnswersTheClosedPanelAndTheToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Input = new SupplierRequestInput { Name = "Test Tiles", Email = "tiles@example.com" };

        // Act (When)
        IActionResult result = page.OnPost();
        string swap = page.Response.Headers["HX-Reswap"].ToString();

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.RequestedPartial, "outerHTML", string.Empty, true, false),
            ((result as PartialViewResult)?.ViewName, swap, page.Input.Name, page.OpenerFocused, page.RequestRefused),
            "HTMX should get the closed, empty panel in place of the open one, its button focused.");
        Assert.AreEqual(
            "Request for Test Tiles checked. Nothing was saved.",
            page.Toast?.Message,
            "The toast should name the supplier asked for.");
    }

    /// <summary>
    /// Unit test to verify that a request that passes without HTMX redirects back to the page, with the toast waiting.
    /// </summary>
    [TestMethod]
    public void OnPost_ARequestWithoutHtmx_RedirectsWithTheToast()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.Input = new SupplierRequestInput { Name = "Test Tiles", Email = "tiles@example.com" };

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (true, "Request for Test Tiles checked. Nothing was saved."),
            (result is RedirectToPageResult, page.TempData["ToastMessage"] as string),
            "The browser should be sent back to the page, the toast waiting in TempData.");
    }

    /// <summary>
    /// Unit test to verify that a refused request answers 422 with its panel drawn open, alone for HTMX and within the
    /// page without it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="partial">Whether the panel should come alone.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Partial), true, DisplayName = "With HTMX")]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Without HTMX")]
    public void OnPost_ARefusedRequest_KeepsItsPanelOpen(string kind, bool partial)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));
        page.ModelState.AddModelError("Input.Email", "Enter an email address.");

        // Act (When)
        IActionResult result = page.OnPost();

        // Assert (Then)
        Assert.AreEqual(
            (StatusCodes.Status422UnprocessableEntity, partial, true),
            (page.Response.StatusCode, result is PartialViewResult, page.RequestRefused),
            "A refused request should answer 422 with its panel open.");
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
        PageContext context = PageRequests.Create(kind, "/Components/SidePanel/Index");
        return new IndexModel
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    #endregion Private Methods
}
