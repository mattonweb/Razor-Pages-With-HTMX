namespace HTMX.Test.Unit.Application.Web.Pages.Components.ComboBox;

using System;
using HTMX.Application.Web.Pages.Components.ComboBox;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the venue its form chooses,
/// and what HTMX is answered with.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the form chooses the venue pressed, else the one its text names, and says why when there
    /// is none.
    /// </summary>
    /// <param name="venue">The text sent.</param>
    /// <param name="pick">The id of the venue pressed, or <see langword="null"/>.</param>
    /// <param name="text">What the input should hold.</param>
    /// <param name="refusal">Why none was chosen, or <see langword="null"/>.</param>
    [TestMethod]
    [DataRow("quay", null, "Quay House", null, DisplayName = "Part of one name")]
    [DataRow("old mill", 10018L, "Old Mill", null, DisplayName = "One of several, pressed")]
    [DataRow("", null, "", "Choose a venue.", DisplayName = "Nothing typed")]
    [DataRow("zzz", null, "zzz", "No venue matches \u201czzz\u201d.", DisplayName = "No match, the text kept")]
    public void OnGet_TheFormSent_ChoosesOrSaysWhyNot(string venue, long? pick, string text, string? refusal)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None, $"?venue={venue}");

        // Act (When)
        page.OnGet(venue, null, pick);

        // Assert (Then)
        Assert.AreEqual(
            (text, refusal, true),
            (page.Venue.Text, page.Venue.Match.Refusal, page.Venue.IsFocused),
            "The input should hold the venue chosen, or the text and why, and take the keyboard.");
    }

    /// <summary>
    /// Unit test to verify that the page as it first loads refuses nothing, and that its heading takes the keyboard only
    /// when a boosted link loaded it.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    public void OnGet_NothingSent_ShowsAnEmptyField(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind), string.Empty);

        // Act (When)
        IActionResult result = page.OnGet(null, null, null);

        // Assert (Then)
        Assert.AreEqual(
            (true, focused, (string?)null, (string?)null),
            (result is PageResult, page.HeadingFocused, page.Venue.Text, page.Venue.Match.Refusal),
            "The page should load with an empty field and nothing refused.");
    }

    /// <summary>
    /// Unit test to verify that HTMX is answered with the form alone.
    /// </summary>
    [TestMethod]
    public void OnGet_ByHtmx_AnswersTheForm()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial, "?venue=granary");

        // Act (When)
        IActionResult result = page.OnGet("granary", null, null);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.VenueExample, "/Components/ComboBox/Index?venue=Granary&venueId=10011"),
            ((result as PartialViewResult)?.ViewName, page.Response.Headers["HX-Replace-Url"].ToString()),
            "HTMX should get the form, and the address of the venue chosen.");
    }

    /// <summary>
    /// Unit test to verify that the suggestions are the search's.
    /// </summary>
    [TestMethod]
    public void OnGetSuggest_Text_AnswersTheSuggestions()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial, "?venue=har");

        // Act (When)
        PartialViewResult? result = page.OnGetSuggest("har", null) as PartialViewResult;

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.SuggestionsPartial, 3),
            (result?.ViewName, (result?.Model as ComboSuggestions)?.Matching),
            "HTMX should get the three venues that match.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <param name="query">The request's query string, or an empty string.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind, string query)
    {
        PageContext context = PageRequests.Create(kind, "/Components/ComboBox/Index");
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
