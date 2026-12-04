namespace HTMX.Test.Unit.Application.Web.Pages.Components.EmptyState;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Application.Web.Pages.Components.EmptyState;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Empty state page, whose
/// samples are one empty state of each kind the application has.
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
        IndexModel page = new IndexModel
        {
            PageContext = PageRequests.Create(Enum.Parse<HtmxRequest>(kind), "/Components/EmptyState/Index"),
        };

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that the order the not-found sample names is one past the Pager page's last order, so that
    /// no sample order has it.
    /// </summary>
    [TestMethod]
    public void MissingOrder_PagerSamples_IsOnePastTheLastOrder()
    {
        // Arrange (Given)
        IReadOnlyList<long> orders = PagerOrders();

        // Act (When)
        long missing = IndexModel.MissingOrder;
        bool taken = orders.Contains(missing);

        // Assert (Then)
        Assert.AreEqual(
            (orders.Max() + 1, false),
            (missing, taken),
            "The missing order should be one past the last sample order, and no sample order should have it.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Reads the numbers of the Pager page's orders. The Pager's folder is named in full rather than in a using
    /// directive, since its page model is an IndexModel too.
    /// </summary>
    /// <returns>The orders' numbers, in order.</returns>
    private static IReadOnlyList<long> PagerOrders()
    {
        return [.. HTMX.Application.Web.Pages.Components.Pager.PagerSamples.All.Select(static order => order.Number)];
    }

    #endregion Private Methods
}
