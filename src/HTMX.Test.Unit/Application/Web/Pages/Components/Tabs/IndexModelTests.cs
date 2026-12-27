namespace HTMX.Test.Unit.Application.Web.Pages.Components.Tabs;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Tabs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Tabs page, whose sample
/// record shows the section the query string names and answers HTMX with its card alone.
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
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        IActionResult result = page.OnGet(null);

        // Assert (Then)
        Assert.AreEqual(
            (true, focused),
            (result is PageResult, page.HeadingFocused),
            "The whole page should come back, its heading focused only when HTMX loaded it.");
    }

    /// <summary>
    /// Unit test to verify that a section HTMX asked for from the sample record answers with the record's card alone,
    /// showing that section, and moves no keyboard to the page's heading.
    /// </summary>
    [TestMethod]
    public void OnGet_PartialRequest_AnswersTheSampleRecordAlone()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Partial);

        // Act (When)
        IActionResult result = page.OnGet("notes");

        // Assert (Then)
        Assert.AreEqual(
            (IndexModel.SampleRecordPartial, TabsSection.Notes, false),
            ((result as PartialViewResult)?.ViewName, page.Section, page.HeadingFocused),
            "HTMX should get the sample record alone, showing the section it asked for, with the heading left alone.");
    }

    /// <summary>
    /// Unit test to verify that the vertical example shows the section its own key names, the first when the key is
    /// missing or names none, and marks that section's tab alone.
    /// </summary>
    /// <param name="setting">The section, as sent.</param>
    /// <param name="shown">The section the example should show, by its name in <see cref="TabsSetting"/>.</param>
    [TestMethod]
    [DataRow(null, nameof(TabsSetting.General), DisplayName = "None sent")]
    [DataRow("members", nameof(TabsSetting.Members), DisplayName = "One it has")]
    [DataRow("billing", nameof(TabsSetting.General), DisplayName = "One it does not have")]
    public void OnGet_ASetting_ShowsItInTheVerticalExample(string? setting, string shown)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(null, setting);
        string marked = string.Join(
            ",",
            Enum.GetValues<TabsSetting>().Where(tab => page.AriaCurrent(tab) == "page"));

        // Assert (Then)
        Assert.AreEqual(
            (shown, shown, TabsSection.Details),
            (page.Setting.ToString(), marked, page.Section),
            "The example should show the section asked for, its tab marked, and leave the sample record alone.");
    }

    /// <summary>
    /// Unit test to verify that each section of the vertical example has a name and a sentence of its own, and an
    /// address of its own but for the first, which is the page's.
    /// </summary>
    [TestMethod]
    public void LabelOf_EachSetting_IsItsOwn()
    {
        // Arrange (Given)
        TabsSetting[] settings = Enum.GetValues<TabsSetting>();

        // Act (When)
        int labels = settings.Select(IndexModel.LabelOf).Distinct().Count();
        int sentences = settings.Select(IndexModel.AboutOf).Distinct().Count();
        int addressed = settings.Count(static setting => IndexModel.SettingRouteValues(setting).Count == 1);

        // Assert (Then)
        Assert.AreEqual(
            (settings.Length, settings.Length, settings.Length - 1),
            (labels, sentences, addressed),
            "Each section should have its own name and sentence, and all but the first a value in the address.");
    }

    /// <summary>
    /// Unit test to verify that the sample record shows the section the query string names, and the details when the
    /// section is missing or one the record does not have.
    /// </summary>
    /// <param name="section">The section, as sent.</param>
    /// <param name="expected">The section shown, by its name in <see cref="TabsSection"/>.</param>
    [TestMethod]
    [DataRow(null, nameof(TabsSection.Details), DisplayName = "No section, the details")]
    [DataRow("history", nameof(TabsSection.History), DisplayName = "History")]
    [DataRow("NOTES", nameof(TabsSection.Notes), DisplayName = "Notes, in capitals")]
    [DataRow("photos", nameof(TabsSection.Details), DisplayName = "Unknown, the details")]
    public void OnGet_SectionGiven_ShowsThatSection(string? section, string expected)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);

        // Act (When)
        page.OnGet(section);

        // Assert (Then)
        Assert.AreEqual(
            Enum.Parse<TabsSection>(expected),
            page.Section,
            "The record should show the section asked for, or its details.");
    }

    /// <summary>
    /// Unit test to verify that only the shown section's tab says it is current.
    /// </summary>
    [TestMethod]
    public void AriaCurrent_HistoryShown_MarksOnlyHistory()
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.None);
        page.OnGet("history");

        // Act (When)
        string details = page.AriaCurrent(TabsSection.Details) ?? "none";
        string history = page.AriaCurrent(TabsSection.History) ?? "none";
        string notes = page.AriaCurrent(TabsSection.Notes) ?? "none";

        // Assert (Then)
        Assert.AreEqual(
            ("none", "page", "none"),
            (details, history, notes),
            "Only History's tab should say it is current.");
    }

    /// <summary>
    /// Unit test to verify that a tab's link names its section in the query string, and that the first section's link
    /// names none, so that the page has one address for it.
    /// </summary>
    [TestMethod]
    public void SectionRouteValues_EachSection_NamesItUnlessFirst()
    {
        // Arrange (Given)
        TabsSection[] sections = [TabsSection.Details, TabsSection.History, TabsSection.Notes];

        // Act (When)
        Dictionary<string, string>[] values = [.. sections.Select(IndexModel.SectionRouteValues)];

        // Assert (Then)
        Assert.AreEqual(
            (0, "history", "notes"),
            (values[0].Count, values[1]["section"], values[2]["section"]),
            "Details' link should name no section, and the others should name theirs.");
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
            PageContext = PageRequests.Create(kind, "/Components/Tabs/Index"),
            MetadataProvider = new EmptyModelMetadataProvider(),
        };
    }

    #endregion Private Methods
}
