namespace HTMX.Test.Unit.Application.Web.Pages;

using HTMX.Application.Web.Pages;
using Microsoft.AspNetCore.Http;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="HtmxHeaders"/> class: the HTMX headers the pages
/// read and write.
/// </summary>
[TestClass]
public sealed class HtmxHeadersTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a request counts as HTMX's when it says HX-Request, and when it is HTMX 4.0.2's
    /// request for Back or Forward, which says HX-History-Restore-Request without HX-Request.
    /// </summary>
    /// <param name="htmxRequest">The HX-Request header's value, or <see langword="null"/> for none.</param>
    /// <param name="historyRestore">The HX-History-Restore-Request header's value, or <see langword="null"/> for
    /// none.</param>
    /// <param name="expected">Whether the request should count as HTMX's.</param>
    [TestMethod]
    [DataRow(null, null, false, DisplayName = "The browser on its own")]
    [DataRow("true", null, true, DisplayName = "A request HTMX sent")]
    [DataRow(null, "true", true, DisplayName = "Back or Forward, as HTMX 4.0.2 sends it")]
    public void IsHtmxRequest_EachKindOfRequest_TellsHtmxFromTheBrowser(
        string? htmxRequest,
        string? historyRestore,
        bool expected)
    {
        // Arrange (Given)
        DefaultHttpContext http = new DefaultHttpContext();
        HttpRequest request = http.Request;
        IHeaderDictionary headers = request.Headers;
        headers["HX-Request"] = htmxRequest;
        headers["HX-History-Restore-Request"] = historyRestore;

        // Act (When)
        bool htmx = HtmxHeaders.IsHtmxRequest(request);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            htmx,
            "A request should count as HTMX's when either header says so.");
    }

    /// <summary>
    /// Unit test to verify that saying the response varies by HX-Request-Type keeps a Vary that another part of the
    /// application set first, so its cache variation survives.
    /// </summary>
    [TestMethod]
    public void VaryByRequestType_VaryAlreadySet_KeepsItAndAddsRequestType()
    {
        // Arrange (Given)
        DefaultHttpContext http = new DefaultHttpContext();
        HttpResponse response = http.Response;
        IHeaderDictionary headers = response.Headers;
        headers.Vary = "Accept-Encoding";

        // Act (When)
        HtmxHeaders.VaryByRequestType(response);

        // Assert (Then)
        CollectionAssert.AreEqual(
            new[] { "Accept-Encoding", "HX-Request-Type" },
            headers.Vary.ToArray(),
            "The response should keep the Vary already set and add HX-Request-Type after it.");
    }

    /// <summary>
    /// Unit test to verify that pushing an address writes it in HX-Push-Url, for HTMX to add to the history.
    /// </summary>
    [TestMethod]
    public void PushAddress_Address_WritesHxPushUrl()
    {
        // Arrange (Given)
        DefaultHttpContext http = new DefaultHttpContext();
        HttpResponse response = http.Response;

        // Act (When)
        HtmxHeaders.PushAddress(response, "/components/progress-bar?job=10001");

        // Assert (Then)
        IHeaderDictionary headers = response.Headers;
        Assert.AreEqual(
            "/components/progress-bar?job=10001",
            headers["HX-Push-Url"].ToString(),
            "The address should go in HX-Push-Url.");
    }

    /// <summary>
    /// Unit test to verify that raising an event writes its name in HX-Trigger, for HTMX to raise on the page.
    /// </summary>
    [TestMethod]
    public void RaiseEvent_Name_WritesHxTrigger()
    {
        // Arrange (Given)
        DefaultHttpContext http = new DefaultHttpContext();
        HttpResponse response = http.Response;

        // Act (When)
        HtmxHeaders.RaiseEvent(response, "notes-changed");

        // Assert (Then)
        IHeaderDictionary headers = response.Headers;
        Assert.AreEqual(
            "notes-changed",
            headers["HX-Trigger"].ToString(),
            "The event's name should go in HX-Trigger.");
    }

    /// <summary>
    /// Unit test to verify that loading a page with a reload writes its address in HX-Redirect.
    /// </summary>
    [TestMethod]
    public void LoadPageWithReload_Address_WritesHxRedirect()
    {
        // Arrange (Given)
        DefaultHttpContext http = new DefaultHttpContext();
        HttpResponse response = http.Response;

        // Act (When)
        HtmxHeaders.LoadPageWithReload(response, "/components/visitor-sign-in");

        // Assert (Then)
        IHeaderDictionary headers = response.Headers;
        Assert.AreEqual(
            "/components/visitor-sign-in",
            headers["HX-Redirect"].ToString(),
            "The address should go in HX-Redirect.");
    }

    /// <summary>
    /// Unit test to verify that the page a request comes from is read from HX-Current-URL as its path and query alone,
    /// and is nothing when the header is missing or not an absolute address.
    /// </summary>
    /// <param name="current">The HX-Current-URL header's value, or <see langword="null"/> for none.</param>
    /// <param name="expected">The page expected, or <see langword="null"/>.</param>
    [TestMethod]
    [DataRow("http://localhost/components/clock?tab=2", "/components/clock?tab=2", DisplayName = "An address")]
    [DataRow("https://elsewhere.example/organizations", "/organizations", DisplayName = "Another site's address")]
    [DataRow("/organizations", null, DisplayName = "A path alone")]
    [DataRow(null, null, DisplayName = "No header")]
    public void CurrentPage_EachHeader_ReadsThePathAndQuery(string? current, string? expected)
    {
        // Arrange (Given)
        DefaultHttpContext http = new DefaultHttpContext();
        HttpRequest request = http.Request;
        if (current is not null)
        {
            request.Headers["HX-Current-URL"] = current;
        }

        // Act (When)
        string? page = HtmxHeaders.CurrentPage(request);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            page,
            "The page should be the address's path and query, or nothing.");
    }

    /// <summary>
    /// Unit test to verify that a request counts as sent by an element when HTMX's HX-Source names its id, which HTMX
    /// writes tag#id with the id URI-encoded, and not when it names another element, an element with no id, or none.
    /// </summary>
    /// <param name="source">The HX-Source header's value, or <see langword="null"/> for none.</param>
    /// <param name="id">The element's id.</param>
    /// <param name="expected">Whether the request should count as sent by the element.</param>
    [TestMethod]
    [DataRow("a#product-clear-filter", "product-clear-filter", true, DisplayName = "The element, by its id")]
    [DataRow("a#clear%20filter", "clear filter", true, DisplayName = "An id the header URI-encodes")]
    [DataRow("a#product-status-all", "product-clear-filter", false, DisplayName = "Another element")]
    [DataRow("a", "product-clear-filter", false, DisplayName = "An element with no id")]
    [DataRow(null, "product-clear-filter", false, DisplayName = "The browser on its own, which names none")]
    public void IsSentBy_EachSource_FindsTheElementByItsId(string? source, string id, bool expected)
    {
        // Arrange (Given)
        DefaultHttpContext http = new DefaultHttpContext();
        HttpRequest request = http.Request;
        IHeaderDictionary headers = request.Headers;
        headers["HX-Source"] = source;

        // Act (When)
        bool sent = HtmxHeaders.IsSentBy(request, id);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            sent,
            "The request should count as the element's only when HX-Source names its id.");
    }

    /// <summary>
    /// Unit test to verify that an answer can ask HTMX to swap it in a way of its own.
    /// </summary>
    [TestMethod]
    public void SwapAs_AWay_NamesItInTheHeader()
    {
        // Arrange (Given)
        DefaultHttpContext http = new DefaultHttpContext();
        HttpResponse response = http.Response;

        // Act (When)
        HtmxHeaders.SwapAs(response, "outerHTML");

        // Assert (Then)
        Assert.AreEqual(
            "outerHTML",
            response.Headers["HX-Reswap"].ToString(),
            "HX-Reswap should name how to swap the answer.");
    }

    /// <summary>
    /// Unit test to verify that an answer can ask HTMX to swap it into another element than the request named.
    /// </summary>
    [TestMethod]
    public void SwapInto_AnElement_NamesItInTheHeader()
    {
        // Arrange (Given)
        DefaultHttpContext http = new DefaultHttpContext();
        HttpResponse response = http.Response;

        // Act (When)
        HtmxHeaders.SwapInto(response, "#one-field");

        // Assert (Then)
        Assert.AreEqual(
            "#one-field",
            response.Headers["HX-Retarget"].ToString(),
            "HX-Retarget should name the element.");
    }

    #endregion Public Methods
}
