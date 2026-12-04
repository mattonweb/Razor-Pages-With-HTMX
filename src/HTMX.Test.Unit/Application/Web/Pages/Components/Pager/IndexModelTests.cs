namespace HTMX.Test.Unit.Application.Web.Pages.Components.Pager;

using System;
using System.Collections.Generic;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages.Components.Pager;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Pager page, whose sample
/// orders show the page and the page size the query string names.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus when HTMX loaded the page, as a boosted link, Back,
    /// Previous, Next and Rows per page do, and not when the browser loaded it on its own.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link, or by Previous or Next")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_LoadedByHtmx_FocusesTheHeading(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet(10010L, null, null);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that the page shows the orders the query string names, at the size it names, with after
    /// winning when both cursors are sent, and the first page or 10 rows for what it does not name.
    /// </summary>
    /// <param name="after">The number the page starts after, as sent.</param>
    /// <param name="before">The number the page ends before, as sent.</param>
    /// <param name="size">The page size, as sent.</param>
    /// <param name="expected">The page's first and last numbers, and its size.</param>
    [TestMethod]
    [DataRow(null, null, null, "10001-10010 at 10", DisplayName = "Nothing named, the first page at 10 rows")]
    [DataRow(10010L, null, null, "10011-10020 at 10", DisplayName = "After an order")]
    [DataRow(null, 10021L, null, "10011-10020 at 10", DisplayName = "Before an order")]
    [DataRow(10010L, 10021L, 25, "10011-10035 at 25", DisplayName = "Both, after wins, at 25 rows")]
    [DataRow(null, null, 7, "10001-10010 at 10", DisplayName = "A size not offered, 10 rows")]
    public void OnGet_QueryGiven_ShowsThePageItNames(long? after, long? before, int? size, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(after, before, size);
        IReadOnlyList<PagerSample> items = page.Orders.Items;
        string shown = $"{items[0].Number}-{items[items.Count - 1].Number} at {page.PageSize}";

        // Assert (Then)
        Assert.AreEqual(
            expected,
            shown,
            "The page should show the orders and the size the query string names, or the defaults.");
    }

    /// <summary>
    /// Unit test to verify that Previous's and Next's links name their cursor, and the page size only when it is not
    /// the default, so that the default size has one address.
    /// </summary>
    [TestMethod]
    public void RouteValues_Cursor_NamesItAndAnyPageSizeNotTheDefault()
    {
        // Arrange (Given)
        IndexModel tens = CreatePage(HtmxRequest.None);
        IndexModel twentyFives = CreatePage(HtmxRequest.None);
        tens.OnGet(10010L, null, null);
        twentyFives.OnGet(10010L, null, 25);

        // Act (When)
        Dictionary<string, string> previous = tens.RouteValues(new PagerSampleCursor(10011, CursorPosition.Before));
        Dictionary<string, string> next = twentyFives.RouteValues(new PagerSampleCursor(10035, CursorPosition.After));

        // Assert (Then)
        Assert.AreEqual(
            (1, "10011", 2, "10035", "25"),
            (previous.Count, previous["before"], next.Count, next["after"], next["size"]),
            "Previous should name its cursor alone at 10 rows, and Next its cursor and 25 rows.");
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
            PageContext = PageRequests.Create(kind, "/Components/Pager/Index"),
        };
    }

    #endregion Private Methods
}
