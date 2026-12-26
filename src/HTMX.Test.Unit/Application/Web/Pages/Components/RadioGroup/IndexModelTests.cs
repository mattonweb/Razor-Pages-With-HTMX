namespace HTMX.Test.Unit.Application.Web.Pages.Components.RadioGroup;

using System;
using HTMX.Application.Web.Pages.Components.RadioGroup;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Radio group
/// page, whose order's total follows the way it is delivered.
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
        IndexModel page = new IndexModel
        {
            PageContext = PageRequests.Create(Enum.Parse<HtmxRequest>(kind), "/Components/RadioGroup/Index"),
        };

        // Act (When)
        page.OnGet(delivery: null);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that the order is delivered the way the address says, or the first way when it names none.
    /// </summary>
    /// <param name="delivery">The way, as sent.</param>
    /// <param name="total">The order's total.</param>
    [TestMethod]
    [DataRow(null, "$46.00", DisplayName = "None chosen")]
    [DataRow("express", "$54.00", DisplayName = "Express")]
    [DataRow("collect", "$42.00", DisplayName = "Collected")]
    [DataRow("pigeon", "$46.00", DisplayName = "No such way")]
    public void OnGet_ADelivery_GivesItsTotal(string? delivery, string total)
    {
        // Arrange (Given)
        IndexModel page = new IndexModel
        {
            PageContext = PageRequests.Create(HtmxRequest.Partial, "/Components/RadioGroup/Index"),
        };

        // Act (When)
        page.OnGet(delivery);

        // Assert (Then)
        Assert.AreEqual(
            total,
            page.Delivery.Total,
            "The total should follow the way the order is delivered.");
    }

    #endregion Public Methods
}
