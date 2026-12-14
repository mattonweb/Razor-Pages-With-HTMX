namespace HTMX.Test.Unit.Application.Web.Pages.Components.TextRotate;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.TextRotate;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="TextRotateTagHelper"/> class: the utilities the
/// box and the words get, that the words are hidden from assistive technology, and that a part the text rotate does
/// not have is refused.
/// </summary>
[TestClass]
public sealed class TextRotateTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each part gets its utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the box.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "h-[1lh]", DisplayName = "The box, one line high")]
    [DataRow("", "overflow-hidden", DisplayName = "The box, clipping the words not showing")]
    [DataRow("", "align-bottom", DisplayName = "The box, its bottom on the line's")]
    [DataRow("words", "animate-text-rotate", DisplayName = "The words, turning")]
    [DataRow("words", "[&>*]:block", DisplayName = "The words, one to a line")]
    [DataRow("words", "[&:has(>:nth-child(4):last-child)]:[--words:4]", DisplayName = "The words, four counted")]
    [DataRow("words", "motion-reduce:animate-none", DisplayName = "The words, still under reduced motion")]
    [DataRow(
        "words",
        "motion-reduce:translate-y-[calc((var(--words)_-_1)*-1lh)]",
        DisplayName = "The words, on the last under reduced motion")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new TextRotateTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the words are hidden from assistive technology, and the box is not.
    /// </summary>
    /// <param name="part">The part.</param>
    /// <param name="hidden">Whether it should be hidden.</param>
    [TestMethod]
    [DataRow("words", true, DisplayName = "The words, hidden")]
    [DataRow("", false, DisplayName = "The box, read")]
    public void Process_APart_IsHiddenOnlyWhenItMoves(string part, bool hidden)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new TextRotateTagHelper(), attribute);
        bool said = output.Attributes.TryGetAttribute("aria-hidden", out TagHelperAttribute? value)
            && value.Value?.ToString() == "true";

        // Assert (Then)
        Assert.AreEqual(
            hidden,
            said,
            "Only the words should be hidden from assistive technology.");
    }

    /// <summary>
    /// Unit test to verify that a part the text rotate does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("word");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new TextRotateTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A text rotate has no part named word, so it should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the text-rotate attribute for a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the box.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("text-rotate")
            : new TagHelperAttribute("text-rotate", new HtmlString(part));
    }

    #endregion Private Methods
}
