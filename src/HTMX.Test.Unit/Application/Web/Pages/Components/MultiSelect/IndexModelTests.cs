namespace HTMX.Test.Unit.Application.Web.Pages.Components.MultiSelect;

using System;
using System.Globalization;
using System.Linq;
using HTMX.Application.Web.Pages.Components.MultiSelect;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the people its form adds
/// and takes away, where the keyboard goes, and what HTMX is answered with.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page starts with two people, and an address that names some with those.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <param name="ids">The ids in it, separated by spaces.</param>
    /// <param name="names">The names chosen.</param>
    [TestMethod]
    [DataRow("", "", "Pat Example, Sam Sample", DisplayName = "At first")]
    [DataRow("?person=10003&person=1&person=10003", "10003 1 10003", "Blake Prototype", DisplayName = "One, twice, and nobody's id")]
    [DataRow("?person=0", "0", "", DisplayName = "Nobody")]
    public void OnGet_PeopleInTheAddress_ShowsThem(string query, string ids, string names)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None, query);

        // Act (When)
        page.OnGet(Ids(ids), null, null, null, null);

        // Assert (Then)
        Assert.AreEqual(
            (names, (string?)null),
            (Names(page), page.People.FocusedId),
            "The people the address names should be chosen, and the keyboard left alone.");
    }

    /// <summary>
    /// Unit test to verify that the text adds the person it names, and otherwise says why it adds nobody and stays.
    /// </summary>
    /// <param name="find">The text sent.</param>
    /// <param name="names">The names chosen after it.</param>
    /// <param name="text">What the input should hold.</param>
    /// <param name="message">What is said, or refused.</param>
    [TestMethod]
    [DataRow("jordan", "Pat Example, Jordan Demo", null, "Jordan Demo added.", DisplayName = "One person")]
    [DataRow("pat", "Pat Example", "pat", "Pat Example is already chosen.", DisplayName = "Someone chosen")]
    [DataRow("front", "Pat Example", "front", "3 people match \u201cfront\u201d. Choose one.", DisplayName = "Several")]
    [DataRow("zzz", "Pat Example", "zzz", "No person matches \u201czzz\u201d.", DisplayName = "Nobody")]
    [DataRow("", "Pat Example", "", null, DisplayName = "No text")]
    public void OnGet_TextSent_AddsWhomItNames(string find, string names, string? text, string? message)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None, $"?person=10011&find={find}");

        // Act (When)
        page.OnGet([10011], find, null, null, null);

        // Assert (Then)
        Assert.AreEqual(
            (names, text, message, "find"),
            (Names(page), page.People.Text, page.People.Said ?? page.People.Refusal, page.People.FocusedId),
            "The person named should be added, or the text kept, with the keyboard in the input.");
    }

    /// <summary>
    /// Unit test to verify that a person pressed among several is added.
    /// </summary>
    [TestMethod]
    public void OnGet_APersonPicked_AddsThem()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None, "?person=10011&find=front&pick=10009");

        // Act (When)
        page.OnGet([10011], "front", null, 10009, null);

        // Assert (Then)
        Assert.AreEqual(
            ("Pat Example, Lee Sampler", "Lee Sampler added.", (string?)null),
            (Names(page), page.People.Said, page.People.Text),
            "The person pressed should be added, and the input emptied.");
    }

    /// <summary>
    /// Unit test to verify that Remove takes a person away and gives the keyboard to the next Remove, else the one
    /// before, else the input.
    /// </summary>
    /// <param name="ids">The ids of the people chosen, separated by spaces.</param>
    /// <param name="removed">The id of the one to take away.</param>
    /// <param name="focused">The id of the element that takes the keyboard.</param>
    /// <param name="count">How many are left, in words.</param>
    [TestMethod]
    [DataRow("10001 10002 10003", 10002L, "remove-10003", "2 people are chosen.", DisplayName = "In the middle")]
    [DataRow("10001 10002", 10002L, "remove-10001", "1 person is chosen.", DisplayName = "The last")]
    [DataRow("10001", 10001L, "find", "Nobody is chosen.", DisplayName = "The only one")]
    public void OnGet_Remove_MovesTheKeyboardOn(string ids, long removed, string focused, string count)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial, $"?find=&remove={removed}");

        // Act (When)
        IActionResult result = page.OnGet(Ids(ids), string.Empty, null, null, removed);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.PeopleExample, focused, count),
            ((result as PartialViewResult)?.ViewName, page.People.FocusedId, page.People.Count),
            "HTMX should get the form without the person, the keyboard on the next thing to press.");
    }

    /// <summary>
    /// Unit test to verify that a page a boosted link loaded leaves the keyboard to its heading.
    /// </summary>
    [TestMethod]
    public void OnGet_ByABoostedLink_FocusesTheHeadingAlone()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Boosted, "?person=10011&find=jordan");

        // Act (When)
        page.OnGet([10011], "jordan", null, null, null);

        // Assert (Then)
        Assert.AreEqual(
            (true, (string?)null),
            (page.HeadingFocused, page.People.FocusedId),
            "One element alone should take the keyboard.");
    }

    /// <summary>
    /// Unit test to verify that the suggestions leave out whoever is chosen.
    /// </summary>
    [TestMethod]
    public void OnGetSuggest_SomeoneChosen_LeavesThemOut()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial, "?person=10003&find=workshop");

        // Act (When)
        PartialViewResult? result = page.OnGetSuggest([10003], "workshop") as PartialViewResult;
        HTMX.Application.Web.Pages.Components.ComboBox.ComboSuggestions? suggestions =
            result?.Model as HTMX.Application.Web.Pages.Components.ComboBox.ComboSuggestions;

        // Assert (Then)
        Assert.AreEqual(
            "Jordan Demo, Kit Dummy, Pat Example, Sam Sample",
            string.Join(", ", suggestions?.Options.Select(static person => person.Name) ?? []),
            "Everyone who matches but the one chosen should be suggested.");
    }

    #endregion Public Methods

    #region Private Methods

    private static string Names(IndexModel page)
    {
        return string.Join(", ", page.People.Chosen.Select(static person => person.Name));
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
        PageContext context = PageRequests.Create(kind, "/Components/MultiSelect/Index");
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
