namespace HTMX.Test.Unit.Application.Web.Pages.Components.SidePanel;

using System;
using HTMX.Application.Web.Pages.Components.SidePanel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="RecordModel"/> class: an invented supplier's own
/// page, where its name in the Side panel page's grid leads without script.
/// </summary>
[TestClass]
public sealed class RecordModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a supplier's page shows it, its heading focused only when HTMX loaded the page.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public void OnGet_ASupplier_ShowsIt(string kind, bool focused)
    {
        // Arrange (Given)
        RecordModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = page.OnGet(10001);

        // Assert (Then)
        Assert.AreEqual(
            (true, "Example Freight", focused),
            (result is PageResult, page.Supplier?.Name, page.HeadingFocused),
            "The supplier's page should show it, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that an id no supplier has answers 404.
    /// </summary>
    [TestMethod]
    public void OnGet_AnIdNoSupplierHas_AnswersNotFound()
    {
        // Arrange (Given)
        RecordModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        IActionResult result = page.OnGet(99);

        // Assert (Then)
        Assert.IsInstanceOfType<NotFoundResult>(
            result,
            "An id no supplier has should answer 404.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static RecordModel CreatePage(HtmxRequest kind)
    {
        return new RecordModel
        {
            PageContext = PageRequests.Create(kind, "/Components/SidePanel/Record"),
        };
    }

    #endregion Private Methods
}
