namespace HTMX.Test.Unit.Application.Web.Pages.Components.Chip;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Chip;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Chip page, which shows
/// every option of the chip, and a row of filters, each a chip whose Remove lifts it.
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
            PageContext = PageRequests.Create(Enum.Parse<HtmxRequest>(kind), "/Components/Chip/Index"),
        };

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "Only a page that HTMX loaded should put the keyboard on its heading.");
    }

    /// <summary>
    /// Unit test to verify that HTMX gets the filters alone, without the ones the address lifts, and with the keyboard
    /// on the one after the one removed, on the one before it when it was the last, and on the link that puts them back
    /// when none is left.
    /// </summary>
    /// <param name="query">The address's query string.</param>
    /// <param name="source">The element HTMX names as the one that sent the request.</param>
    /// <param name="left">The keys of the filters left, in order.</param>
    /// <param name="focused">The key of the filter whose Remove takes the focus, or empty for the link.</param>
    [TestMethod]
    [DataRow("?status=any", "a#remove-status", "lead updated", "lead", DisplayName = "The first")]
    [DataRow("?lead=any", "a#remove-lead", "status updated", "updated", DisplayName = "One in the middle")]
    [DataRow("?updated=any", "a#remove-updated", "status lead", "lead", DisplayName = "The last")]
    [DataRow("?status=any&lead=any&updated=any", "a#remove-lead", "", "", DisplayName = "The only one left")]
    [DataRow("", "a", "status lead updated", "status", DisplayName = "All put back")]
    public void OnGet_ByHtmx_AnswersTheFiltersLeft(string query, string source, string left, string focused)
    {
        // Arrange (Given)
        IndexModel page = new IndexModel
        {
            PageContext = PageRequests.Create(HtmxRequest.Partial, "/Components/Chip/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
        HttpRequest request = page.PageContext.HttpContext.Request;
        request.QueryString = new QueryString(query);
        request.Headers["HX-Source"] = source;

        // Act (When)
        PartialViewResult? answer = page.OnGet() as PartialViewResult;
        string keys = string.Join(' ', page.Filters.Select(static filter => filter.Key));
        string focus = page.Filters.SingleOrDefault(page.IsFocused)?.Key ?? string.Empty;

        // Assert (Then)
        Assert.AreEqual(
            ("_RemoveExample", left, focused, focused.Length == 0),
            (answer?.ViewName, keys, focus, page.RestoreFocused),
            "HTMX should get the filters left, with the keyboard on the next.");
    }

    /// <summary>
    /// Unit test to verify that lifting one more filter keeps the ones already lifted.
    /// </summary>
    [TestMethod]
    public void RouteValuesWithout_OneAlreadyLifted_KeepsBoth()
    {
        // Arrange (Given)
        IndexModel page = new IndexModel
        {
            PageContext = PageRequests.Create(HtmxRequest.None, "/Components/Chip/Index"),
        };
        page.PageContext.HttpContext.Request.QueryString = new QueryString("?status=any");
        page.OnGet();

        // Act (When)
        string keys = string.Join(' ', page.RouteValuesWithout(page.Filters[0]).Keys);

        // Assert (Then)
        Assert.AreEqual(
            "status lead",
            keys,
            "The address should lift the filter removed as well as the one already lifted.");
    }

    #endregion Public Methods
}
