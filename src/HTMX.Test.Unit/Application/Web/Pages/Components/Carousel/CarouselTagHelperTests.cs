namespace HTMX.Test.Unit.Application.Web.Pages.Components.Carousel;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Carousel;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="CarouselTagHelper"/> class: the utilities each
/// part gets, what each part tells assistive technology, and that a part the carousel does not have is refused.
/// </summary>
[TestClass]
public sealed class CarouselTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each part gets its utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("slide", "gap-3", DisplayName = "The slide, its caption 12px under the picture")]
    [DataRow("picture", "aspect-video", DisplayName = "The picture, 16:9")]
    [DataRow("picture", "max-h-64", DisplayName = "The picture, 256px high at most")]
    [DataRow("picture", "border-line", DisplayName = "The picture, drawn by its border")]
    [DataRow("picture", "[&_svg]:size-16", DisplayName = "The picture, its icon at 64px")]
    [DataRow("controls", "gap-1", DisplayName = "The controls, 4px apart")]
    [DataRow("controls", "justify-center", DisplayName = "The controls, centered")]
    [DataRow("dot", "size-6", DisplayName = "A dot, a 24px target")]
    [DataRow("dot", "before:size-2.5", DisplayName = "A dot, a 10px circle")]
    [DataRow("dot", "aria-[current=true]:before:bg-accent-fill", DisplayName = "The slide shown's dot, filled")]
    [DataRow(
        "dot",
        "forced-colors:aria-[current=true]:before:bg-[color:Highlight]",
        DisplayName = "The slide shown's dot, the highlight in forced colors")]
    [DataRow("picture", "[&>img]:object-cover", DisplayName = "The picture, an image cropped")]
    [DataRow("thumbnail", "w-16", DisplayName = "A thumbnail, 64px wide")]
    [DataRow("thumbnail", "aria-[current=true]:border-accent", DisplayName = "The slide shown's thumbnail, ringed")]
    [DataRow("thumbnails", "flex-wrap", DisplayName = "The thumbnails, wrapping")]
    [DataRow("count", "tabular-nums", DisplayName = "The count, in figures of equal width")]
    [DataRow("strip", "snap-mandatory", DisplayName = "The strip, each slide coming to rest")]
    [DataRow("strip", "[&>li]:w-[85%]", DisplayName = "The strip, the next slide's edge showing")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new CarouselTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the region and the frame draw nothing of their own.
    /// </summary>
    /// <param name="part">The part, or an empty name for the region.</param>
    [TestMethod]
    [DataRow("", DisplayName = "The region")]
    [DataRow("slides", DisplayName = "The frame")]
    public void Process_TheRegionOrTheFrame_AddsNoUtility(string part)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new CarouselTagHelper(), attribute);

        // Assert (Then)
        Assert.IsEmpty(
            ComponentRuns.ClassesOf(output),
            "The region and the frame should draw nothing of their own.");
    }

    /// <summary>
    /// Unit test to verify that each part tells assistive technology what it is.
    /// </summary>
    /// <param name="part">The part, or an empty name for the region.</param>
    /// <param name="name">The attribute it should carry.</param>
    /// <param name="value">The attribute's value.</param>
    [TestMethod]
    [DataRow("", "aria-roledescription", "carousel", DisplayName = "The region, a carousel")]
    [DataRow("slides", "aria-live", "polite", DisplayName = "The frame, a polite live region")]
    [DataRow("slide", "role", "group", DisplayName = "The slide, a group")]
    [DataRow("slide", "aria-roledescription", "slide", DisplayName = "The slide, described as a slide")]
    [DataRow("picture", "aria-hidden", "true", DisplayName = "The picture, hidden")]
    [DataRow("strip", "tabindex", "0", DisplayName = "The strip, taking the keyboard")]
    public void Process_APart_SaysWhatItIs(string part, string name, string value)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new CarouselTagHelper(), attribute);
        string? said = output.Attributes.TryGetAttribute(name, out TagHelperAttribute? found)
            ? found.Value?.ToString()
            : null;

        // Assert (Then)
        Assert.AreEqual(
            value,
            said,
            $"The part should say {name}=\"{value}\".");
    }

    /// <summary>
    /// Unit test to verify that a part the carousel does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("caption");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new CarouselTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A carousel has no part named caption, so it should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the carousel attribute for a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the region.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("carousel")
            : new TagHelperAttribute("carousel", new HtmlString(part));
    }

    #endregion Private Methods
}
