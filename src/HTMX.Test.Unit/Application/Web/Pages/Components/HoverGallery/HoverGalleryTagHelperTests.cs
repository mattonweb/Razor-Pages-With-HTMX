namespace HTMX.Test.Unit.Application.Web.Pages.Components.HoverGallery;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.HoverGallery;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="HoverGalleryTagHelper"/> class: the utilities the
/// frame and each picture get, that the frame is one image, and that a part the hover gallery does not have is
/// refused.
/// </summary>
[TestClass]
public sealed class HoverGalleryTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each part gets its utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the frame.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "aspect-video", DisplayName = "The frame, 16:9")]
    [DataRow("", "max-h-64", DisplayName = "The frame, 256px high at most")]
    [DataRow("", "auto-cols-fr", DisplayName = "The frame, its zones sharing its width")]
    [DataRow("", "[&>span]:z-1", DisplayName = "The zones, above the pictures")]
    [DataRow("", "[&:not(:has(>span:hover))>div:first-of-type]:visible", DisplayName = "The first, with no zone")]
    [DataRow(
        "",
        "[&:has(>span:nth-of-type(4):hover)>div:nth-of-type(4)]:visible",
        DisplayName = "The fourth, over the fourth zone")]
    [DataRow("picture", "invisible", DisplayName = "A picture, hidden until chosen")]
    [DataRow("picture", "inset-0", DisplayName = "A picture, over the whole frame")]
    [DataRow("picture", "[&_svg]:size-16", DisplayName = "A picture, its icon at 64px")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new HoverGalleryTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the frame is one image to assistive technology, and a picture is not one of its own.
    /// </summary>
    /// <param name="part">The part.</param>
    /// <param name="image">Whether it should be an image.</param>
    [TestMethod]
    [DataRow("", true, DisplayName = "The frame, an image")]
    [DataRow("picture", false, DisplayName = "A picture, decoration inside it")]
    public void Process_APart_IsAnImageOnlyForTheFrame(string part, bool image)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new HoverGalleryTagHelper(), attribute);
        bool said = output.Attributes.TryGetAttribute("role", out TagHelperAttribute? role)
            && role.Value?.ToString() == "img";

        // Assert (Then)
        Assert.AreEqual(
            image,
            said,
            "Only the frame should be an image to assistive technology.");
    }

    /// <summary>
    /// Unit test to verify that a part the hover gallery does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("zone");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new HoverGalleryTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A hover gallery has no part named zone, so it should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the hover-gallery attribute for a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the frame.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("hover-gallery")
            : new TagHelperAttribute("hover-gallery", new HtmlString(part));
    }

    #endregion Private Methods
}
