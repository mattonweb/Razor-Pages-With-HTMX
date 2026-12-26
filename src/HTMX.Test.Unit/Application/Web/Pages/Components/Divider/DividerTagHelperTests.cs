namespace HTMX.Test.Unit.Application.Web.Pages.Components.Divider;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Divider;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="DividerTagHelper"/> class: the utilities each kind
/// of divider gets, the orientation a vertical one says, and that a kind the divider does not have is refused.
/// </summary>
[TestClass]
public sealed class DividerTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each kind of divider gets its utilities.
    /// </summary>
    /// <param name="part">The kind, as the view names it, or an empty name for a horizontal divider.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "border-t", DisplayName = "Horizontal, a top border")]
    [DataRow("", "my-4", DisplayName = "Horizontal, 16px above and below")]
    [DataRow("vertical", "border-l", DisplayName = "Vertical, a left border")]
    [DataRow("vertical", "self-stretch", DisplayName = "Vertical, the row's height")]
    [DataRow("labeled", "before:border-t", DisplayName = "Labeled, a line before the label")]
    [DataRow("labeled", "after:border-t", DisplayName = "Labeled, a line after the label")]
    [DataRow("labeled", "text-fg-muted", DisplayName = "Labeled, a muted label")]
    [DataRow("labeled-start", "after:border-t", DisplayName = "Labeled at the start, a line after the label")]
    [DataRow("labeled-vertical", "before:border-l", DisplayName = "Vertical with a label, a line above it")]
    [DataRow("labeled-vertical", "after:min-h-4", DisplayName = "Vertical with a label, a line under it that shows")]
    public void Process_AKind_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new DividerTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The divider should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that only a vertical divider says its orientation, an hr being horizontal otherwise.
    /// </summary>
    /// <param name="part">The kind, as the view names it, or an empty name for a horizontal divider.</param>
    /// <param name="orientation">The orientation it should say, or an empty string for none.</param>
    [TestMethod]
    [DataRow("", "", DisplayName = "Horizontal, none")]
    [DataRow("vertical", "vertical", DisplayName = "Vertical")]
    [DataRow("labeled", "", DisplayName = "Labeled, none")]
    [DataRow("labeled-vertical", "", DisplayName = "Vertical with a label, none, since its text is read")]
    public void Process_AKind_SaysItsOrientationOnlyWhenVertical(string part, string orientation)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new DividerTagHelper(), attribute);
        string said = output.Attributes.TryGetAttribute("aria-orientation", out TagHelperAttribute? value)
            ? value.Value?.ToString() ?? string.Empty
            : string.Empty;

        // Assert (Then)
        Assert.AreEqual(
            orientation,
            said,
            "Only a vertical divider should say its orientation.");
    }

    /// <summary>
    /// Unit test to verify that a kind the divider does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownKind_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("dashed");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new DividerTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A divider has no kind named dashed, so it should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the divider attribute for a kind.
    /// </summary>
    /// <param name="part">The kind, or an empty name for a horizontal divider.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("divider")
            : new TagHelperAttribute("divider", new HtmlString(part));
    }

    #endregion Private Methods
}
