namespace HTMX.Test.Unit.Application.Web.Pages.Components.Version;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Version;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="VersionTagHelper"/> class: the utilities a version
/// badge gets, and the current version's, in forced colors too, that an empty value draws a version that is not the
/// current one, that a class the view wrote is kept and the attribute taken away, and that a look the badge does not
/// have is refused.
/// </summary>
[TestClass]
public sealed class VersionTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a badge gets the utilities of its look: a version's when the attribute has no value,
    /// and the current version's when it says <c>current</c>.
    /// </summary>
    /// <param name="look">
    /// The look the attribute names, or <see langword="null"/> for an attribute with no value.
    /// </param>
    /// <param name="utility">One of that look's utilities.</param>
    [TestMethod]
    [DataRow(null, "h-[22px]", DisplayName = "A version, 22px high")]
    [DataRow(null, "min-w-8", DisplayName = "A version, at least 32px wide")]
    [DataRow(null, "px-1.5", DisplayName = "A version, 6px at each side")]
    [DataRow(null, "place-items-center", DisplayName = "A version, its figures centered")]
    [DataRow(null, "rounded-sm", DisplayName = "A version, its corners rounded")]
    [DataRow(null, "font-mono", DisplayName = "A version, in monospace")]
    [DataRow(null, "text-xs", DisplayName = "A version, in small figures")]
    [DataRow(null, "font-semibold", DisplayName = "A version, in semibold figures")]
    [DataRow(null, "bg-brand-subtle", DisplayName = "A version, on a pale violet fill")]
    [DataRow(null, "text-brand-text", DisplayName = "A version, in violet figures")]
    [DataRow(null, "forced-colors:border", DisplayName = "A version in forced colors, its shape kept by a border")]
    [DataRow("current", "min-w-8", DisplayName = "The current version, at least 32px wide")]
    [DataRow("current", "bg-brand", DisplayName = "The current version, filled with the violet")]
    [DataRow("current", "text-on-brand", DisplayName = "The current version, its figures light")]
    [DataRow("current", "forced-colors:border", DisplayName = "The current version in forced colors, a border")]
    [DataRow(
        "current",
        "forced-colors:bg-[color:Highlight]",
        DisplayName = "The current version in forced colors, in the theme's highlight")]
    [DataRow(
        "current",
        "forced-colors:text-[color:HighlightText]",
        DisplayName = "The current version in forced colors, its figures in the highlight's text")]
    [DataRow(
        "current",
        "forced-colors:forced-color-adjust-none",
        DisplayName = "The current version in forced colors, drawn by the badge itself")]
    public void Process_LookNamed_AddsTheLooksUtilities(string? look, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = look is null
            ? new TagHelperAttribute("version")
            : new TagHelperAttribute("version", new HtmlString(look));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new VersionTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The badge should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that an attribute with an empty value, as a view writes for a version that is not the
    /// current one when it chooses as it draws, draws a version, not the current one.
    /// </summary>
    [TestMethod]
    public void Process_EmptyValue_DrawsAVersionNotTheCurrentOne()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("version", string.Empty);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new VersionTagHelper(), attribute);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool version = classes.Contains("bg-brand-subtle");
        bool current = classes.Contains("bg-brand");

        // Assert (Then)
        Assert.AreEqual(
            (true, false),
            (version, current),
            "An empty value should draw a version badge that is not the current one.");
    }

    /// <summary>
    /// Unit test to verify that the badge keeps the class the view gave it and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_KeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("version");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "ml-2");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new VersionTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool drawn = classes.Contains("bg-brand-subtle");
        bool kept = classes.Contains("ml-2");
        bool attributeLeft = output.Attributes.ContainsName("version");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (drawn, kept, attributeLeft),
            "The badge should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a look the badge does not have is refused rather than drawn as a version.
    /// </summary>
    [TestMethod]
    public void Process_UnknownLook_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("version", new HtmlString("latest"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new VersionTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A look the badge does not have should be refused.");
    }

    #endregion Public Methods
}
