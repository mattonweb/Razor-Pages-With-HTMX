namespace HTMX.Test.Unit.Application.Web.Pages.Components.PageHeader;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.PageHeader;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="PageHeaderTagHelper"/> class: the utilities the
/// header and each of its parts get, that a class the view wrote is kept and the attribute taken away, and that a part
/// the header does not have is refused.
/// </summary>
[TestClass]
public sealed class PageHeaderTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page header gives the part its attribute names that part's utilities, and gives the
    /// header itself its utilities when the attribute has no value.
    /// </summary>
    /// <param name="part">
    /// The part the attribute names, or <see langword="null"/> for an attribute with no value.
    /// </param>
    /// <param name="utility">One of that part's utilities.</param>
    [TestMethod]
    [DataRow(null, "mb-6", DisplayName = "Header, 24px above the page's content")]
    [DataRow(null, "gap-2", DisplayName = "Header, its trail, title row and muted line 8px apart")]
    [DataRow("title-row", "justify-between", DisplayName = "Title row, the title left and the actions right")]
    [DataRow("title-row", "flex-wrap", DisplayName = "Title row, the actions wrapping under the title")]
    [DataRow("title", "gap-3", DisplayName = "Title, the name, chip and badge 12px apart")]
    [DataRow("title", "items-center", DisplayName = "Title, the chip and badge centered on the name")]
    [DataRow("actions", "inline-flex", DisplayName = "Actions, as wide as they are")]
    [DataRow("actions", "gap-2", DisplayName = "Actions, 8px apart")]
    public void Process_PartNamed_AddsThePartsUtilities(string? part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part is null
            ? new TagHelperAttribute("page-header")
            : new TagHelperAttribute("page-header", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new PageHeaderTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a record's title keeps its name, chip and badge together at the left, rather than
    /// spread across the row as the title row spreads the title and the actions.
    /// </summary>
    [TestMethod]
    public void Process_Title_DoesNotSpreadItsParts()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("page-header", new HtmlString("title"));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new PageHeaderTagHelper(), attribute);
        bool spread = ComponentRuns.ClassesOf(output).Contains("justify-between");

        // Assert (Then)
        Assert.IsFalse(
            spread,
            "A record's title should keep its parts together.");
    }

    /// <summary>
    /// Unit test to verify that a page header with no value draws the header and no part, keeps the class the view gave
    /// it, and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_DrawsTheHeaderAndKeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("page-header");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mt-4");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new PageHeaderTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool header = classes.Contains("mb-6");
        bool kept = classes.Contains("mt-4");
        bool titleRow = classes.Contains("justify-between");
        bool attributeLeft = output.Attributes.ContainsName("page-header");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false, false),
            (header, kept, titleRow, attributeLeft),
            "The header should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part the page header does not have is refused rather than drawn as some other part.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("page-header", new HtmlString("sidebar"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new PageHeaderTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A part the page header does not have should be refused.");
    }

    #endregion Public Methods
}
