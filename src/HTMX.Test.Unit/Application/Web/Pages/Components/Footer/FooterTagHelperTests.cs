namespace HTMX.Test.Unit.Application.Web.Pages.Components.Footer;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Footer;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="FooterTagHelper"/> class: the utilities the footer
/// and each of its parts get, and that a part the footer does not have is refused.
/// </summary>
[TestClass]
public sealed class FooterTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the footer and each part get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the footer itself.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "border-t", DisplayName = "The footer, a top border")]
    [DataRow("", "p-6", DisplayName = "The footer, 24px of padding")]
    [DataRow("columns", "grid-cols-[repeat(auto-fit,minmax(10rem,1fr))]", DisplayName = "The columns, 160px at least")]
    [DataRow("columns", "gap-6", DisplayName = "The columns, 24px apart")]
    [DataRow("product", "gap-2", DisplayName = "The product, 8px between its lines")]
    [DataRow("name", "[&_svg]:size-7", DisplayName = "The name, a 28px logo")]
    [DataRow("name", "font-semibold", DisplayName = "The name, semibold")]
    [DataRow("group", "content-start", DisplayName = "A group, at the top of its column")]
    [DataRow("title", "text-fg-muted", DisplayName = "A title, muted")]
    [DataRow("links", "list-none", DisplayName = "The links, no bullets")]
    [DataRow("bottom", "border-t", DisplayName = "The bottom, a top border")]
    [DataRow("bottom", "flex-wrap", DisplayName = "The bottom, its items wrapping")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new FooterTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the footer does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("copyright");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new FooterTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A footer has no part named copyright, so it should be refused.");
    }

    /// <summary>
    /// Unit test to verify that a layout adds its utilities, and that the usual one, named or not, does not.
    /// </summary>
    /// <param name="layout">The layout, as the view names it, or <see langword="null"/> when it names none.</param>
    /// <param name="expected">Whether the line layout's utility should be there.</param>
    [TestMethod]
    [DataRow(null, false, DisplayName = "No layout named")]
    [DataRow("columns", false, DisplayName = "The usual layout")]
    [DataRow("line", true, DisplayName = "The other layout")]
    public void Process_ALayout_AddsItsUtilities(string? layout, bool expected)
    {
        // Arrange (Given)
        FooterTagHelper helper = new FooterTagHelper { Layout = layout };

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(helper, new TagHelperAttribute("footer"));
        bool added = ComponentRuns.ClassesOf(output).Contains("justify-center");

        // Assert (Then)
        Assert.AreEqual(
            expected,
            added,
            "Only the line layout should have its utility.");
    }

    /// <summary>
    /// Unit test to verify that a layout a footer does not have is refused rather than drawn as the usual one.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownLayout_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        FooterTagHelper helper = new FooterTagHelper { Layout = "diagonal" };
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(helper, new TagHelperAttribute("footer"));
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "An unknown layout should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the footer attribute for a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the footer itself.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("footer")
            : new TagHelperAttribute("footer", new HtmlString(part));
    }

    #endregion Private Methods
}
