namespace HTMX.Test.Unit.Application.Web.Pages.Components.Reorder;

using System;
using System.Globalization;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Reorder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the order its address
/// gives, and what a drag and a button do to it, with HTMX and without it.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the steps come in the order the address gives, each once, whatever it holds.
    /// </summary>
    /// <param name="ids">The ids in the address, separated by spaces.</param>
    /// <param name="order">The ids expected.</param>
    [TestMethod]
    [DataRow("", "10001 10002 10003 10004 10005", DisplayName = "None")]
    [DataRow("10005 10004 10003 10002 10001", "10005 10004 10003 10002 10001", DisplayName = "All, backward")]
    [DataRow("10003 1 10003", "10003 10001 10002 10004 10005", DisplayName = "One, twice, and no step's id")]
    public void OnGet_AnOrder_ShowsEveryStepOnce(string ids, string order)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None, string.Empty);

        // Act (When)
        page.OnGet(Ids(ids));

        // Assert (Then)
        Assert.AreEqual(
            order,
            Order(page),
            "Every step should show once, those named first.");
    }

    /// <summary>
    /// Unit test to verify that a button moves its step one place, that a drag's order is taken as it is sent, and that
    /// the toast says where the step is now.
    /// </summary>
    /// <param name="moved">The id of the step dragged, or <see langword="null"/>.</param>
    /// <param name="up">The id of the step to move up, or <see langword="null"/>.</param>
    /// <param name="down">The id of the step to move down, or <see langword="null"/>.</param>
    /// <param name="order">The ids expected, from 10002, 10001, 10003, 10004 and 10005.</param>
    /// <param name="message">What the toast says.</param>
    [TestMethod]
    [DataRow(10002L, null, null, "10002 10001 10003 10004 10005", "Set up the room is now 1 of 5. Nothing was kept.", DisplayName = "Dragged")]
    [DataRow(null, 10003L, null, "10002 10003 10001 10004 10005", "Test the sound is now 2 of 5. Nothing was kept.", DisplayName = "Up")]
    [DataRow(null, null, 10004L, "10002 10001 10003 10005 10004", "Welcome the guests is now 5 of 5. Nothing was kept.", DisplayName = "Down")]
    [DataRow(null, 10002L, null, "10002 10001 10003 10004 10005", "Set up the room is now 1 of 5. Nothing was kept.", DisplayName = "Up from the top")]
    [DataRow(null, null, 10005L, "10002 10001 10003 10004 10005", "Serve lunch is now 5 of 5. Nothing was kept.", DisplayName = "Down from the bottom")]
    [DataRow(1L, null, null, "10002 10001 10003 10004 10005", "Nothing moved.", DisplayName = "No step's id")]
    public void OnPostMove_ByHtmx_AnswersTheNewOrder(long? moved, long? up, long? down, string order, string message)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial, string.Empty);

        // Act (When)
        IActionResult result = page.OnPostMove([10002, 10001, 10003, 10004, 10005], moved, up, down);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.MovedPartial, order, message),
            ((result as PartialViewResult)?.ViewName, Order(page), page.Toast?.Message),
            "HTMX should get the steps in their new order, and a toast that says it.");
    }

    /// <summary>
    /// Unit test to verify that without HTMX a button redirects to the new order, and the page then shows the toast and
    /// gives the keyboard back to the button.
    /// </summary>
    [TestMethod]
    public void OnPostMove_WithoutHtmx_RedirectsAndGivesTheKeyboardBack()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None, string.Empty);

        // Act (When)
        RedirectToPageResult? result = page.OnPostMove([10001, 10002], null, null, 10001) as RedirectToPageResult;
        string[]? order = result?.RouteValues?["step"] as string[];
        page.OnGet(null);

        // Assert (Then)
        Assert.AreEqual(
            ("10002 10001 10003 10004 10005", "down-10001", "Load the van is now 2 of 5. Nothing was kept."),
            (string.Join(' ', order ?? []), page.FocusedId, page.Toast?.Message),
            "The browser should be sent to the new order, with the toast and the keyboard waiting.");
    }

    #endregion Public Methods

    #region Private Methods

    private static string Order(IndexModel page)
    {
        return string.Join(' ', page.Steps.Select(static step => step.Id));
    }

    private static long[] Ids(string ids)
    {
        return [.. ids
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(static id => long.Parse(id, CultureInfo.InvariantCulture))];
    }

    /// <summary>
    /// Makes the page for one request.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <param name="query">The request's query string, or an empty string.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind, string query)
    {
        PageContext context = PageRequests.Create(kind, "/Components/Reorder/Index");
        HttpRequest request = context.HttpContext.Request;
        request.QueryString = new QueryString(query);
        return new IndexModel
        {
            PageContext = context,
            MetadataProvider = new EmptyModelMetadataProvider(),
            Url = new StubUrlHelper(context),
            TempData = new TempDataDictionary(context.HttpContext, new StubTempDataProvider()),
        };
    }

    #endregion Private Methods
}
