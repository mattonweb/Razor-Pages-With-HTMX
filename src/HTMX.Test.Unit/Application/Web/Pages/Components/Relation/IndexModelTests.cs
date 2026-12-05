namespace HTMX.Test.Unit.Application.Web.Pages.Components.Relation;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Relation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Relation field page, whose
/// sample names the lead the query string gives, answers HTMX with its card alone, and opens its picker on the lead.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus when HTMX loaded the page, as a boosted link or Back
    /// does, and not when the browser loaded it on its own, and that the field's button does not.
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
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = page.OnGet(null);

        // Assert (Then)
        Assert.AreEqual(
            (true, focused, false),
            (result is PageResult, page.HeadingFocused, page.ButtonFocused),
            "The whole page should come back, its heading focused only when HTMX loaded it, and its button not.");
    }

    /// <summary>
    /// Unit test to verify that a lead the picker chose with HTMX answers with the sample's card alone, naming that
    /// lead, with the keyboard on the field's button rather than the page's heading.
    /// </summary>
    [TestMethod]
    public void OnGet_PartialRequest_AnswersTheSampleFieldAlone()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet(10002);

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.SampleFieldPartial, "Sam Sample", true, false),
            ((result as PartialViewResult)?.ViewName, page.Lead?.Name, page.ButtonFocused, page.HeadingFocused),
            "HTMX should get the sample field alone, naming the lead, with the keyboard on its button.");
    }

    /// <summary>
    /// Unit test to verify that the field names the person the query string gives, archived or not, and nobody when
    /// the identifier is missing or names nobody.
    /// </summary>
    /// <param name="lead">The lead's identifier, as sent.</param>
    /// <param name="expected">The lead's name, or "nobody".</param>
    [TestMethod]
    [DataRow(null, "nobody", DisplayName = "No lead")]
    [DataRow(10001L, "Pat Example", DisplayName = "A lead the picker lists")]
    [DataRow(10006L, "Drew Stub", DisplayName = "An archived lead, still named")]
    [DataRow(99999L, "nobody", DisplayName = "An identifier that names nobody")]
    public void OnGet_LeadGiven_NamesThatPerson(long? lead, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(lead);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            page.Lead?.Name ?? "nobody",
            "The field should name the person the query string gives, or nobody.");
    }

    /// <summary>
    /// Unit test to verify that only the lead's radio is checked in the picker.
    /// </summary>
    [TestMethod]
    public void IsChosen_LeadGiven_ChecksOnlyTheLeadsRadio()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.OnGet(10004);

        // Act (When)
        string[] chosen = [.. RelationSamples.Choices.Where(page.IsChosen).Select(static person => person.Name)];

        // Assert (Then)
        Assert.AreEqual(
            "Casey Mockup",
            string.Join(", ", chosen),
            "Only the lead's radio should be checked.");
    }

    /// <summary>
    /// Unit test to verify that the picker opens on the lead's radio, and on the first radio when the picker does not
    /// list the lead: when nobody is chosen, or the lead is archived.
    /// </summary>
    /// <param name="lead">The lead's identifier, as sent.</param>
    /// <param name="expected">The name beside the radio the picker opens on.</param>
    [TestMethod]
    [DataRow(10005L, "Jordan Demo", DisplayName = "A lead the picker lists, their radio")]
    [DataRow(null, "Alex Placeholder", DisplayName = "No lead, the first radio")]
    [DataRow(10006L, "Alex Placeholder", DisplayName = "An archived lead, the first radio")]
    public void OpensOn_LeadGiven_OpensOnOneRadio(long? lead, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.OnGet(lead);

        // Act (When)
        string[] opensOn = [.. RelationSamples.Choices.Where(page.OpensOn).Select(static person => person.Name)];

        // Assert (Then)
        Assert.AreEqual(
            expected,
            string.Join(", ", opensOn),
            "The picker should open on one radio: the lead's, or the first.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the page for one request, with the metadata a partial answer needs.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        return new IndexModel
        {
            PageContext = PageRequests.Create(kind, "/Components/Relation/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
