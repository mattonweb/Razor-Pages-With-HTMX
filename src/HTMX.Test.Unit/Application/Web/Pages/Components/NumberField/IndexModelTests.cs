namespace HTMX.Test.Unit.Application.Web.Pages.Components.NumberField;

using System;
using HTMX.Application.Web.Pages.Components.NumberField;
using Microsoft.AspNetCore.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Number field page, which
/// prices seats in an invented workshop.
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
        page.OnGet(seats: null);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that the seats are priced within the limits, and that anything else is kept as typed, with
    /// no price.
    /// </summary>
    /// <param name="query">The query string sent.</param>
    /// <param name="seats">The seats, as the framework binds them.</param>
    /// <param name="shown">The number the page should show.</param>
    /// <param name="total">The price, or <see langword="null"/> when so many cannot be booked.</param>
    [TestMethod]
    [DataRow("", null, "2", "$90", DisplayName = "None sent, two")]
    [DataRow("?seats=1", "1", "1", "$45", DisplayName = "The fewest")]
    [DataRow("?seats=20", "20", "20", "$900", DisplayName = "The most")]
    [DataRow("?seats=0", "0", "0", null, DisplayName = "Under the fewest")]
    [DataRow("?seats=21", "21", "21", null, DisplayName = "Over the most")]
    [DataRow("?seats=", null, "", null, DisplayName = "Emptied")]
    [DataRow("?seats=1.5", "1.5", "1.5", null, DisplayName = "Not a whole number")]
    public void OnGet_ANumberOfSeats_PricesItOrKeepsItAsTyped(string query, string? seats, string shown, string? total)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);
        page.Request.QueryString = new QueryString(query);

        // Act (When)
        page.OnGet(seats);

        // Assert (Then)
        Assert.AreEqual(
            (shown, total),
            (page.Seats, page.Total),
            "The page should price seats within the limits, and keep any other number as it was typed.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Creates the page as the framework would for one request.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        return new IndexModel { PageContext = PageRequests.Create(kind, "/Components/NumberField/Index") };
    }

    #endregion Private Methods
}
