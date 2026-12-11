namespace HTMX.Test.Unit.Application.Web.Pages.Components.Skeleton;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Skeleton;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="SkeletonTagHelper"/> class: the utilities each
/// shape gets, the fade and fill they share, that each is hidden from assistive technology, that a class the view wrote
/// is kept and the attribute taken away, and that a shape the skeleton does not have is refused.
/// </summary>
[TestClass]
public sealed class SkeletonTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that every shape gets the fill and the fade they share, slowed for reduced motion and gray
    /// in forced colors, and the utilities of its own form.
    /// </summary>
    /// <param name="shape">The shape, as the view names it, or an empty name for a block.</param>
    /// <param name="utility">One of the shape's utilities.</param>
    [TestMethod]
    [DataRow("", "animate-pulse", DisplayName = "A block, fading")]
    [DataRow("line", "before:bg-neutral-subtle", DisplayName = "A line, its bar filled")]
    [DataRow("circle", "motion-reduce:[animation-duration:4s]", DisplayName = "A circle, slower for reduced motion")]
    [DataRow("line", "forced-colors:before:bg-[color:GrayText]", DisplayName = "A line, gray in forced colors")]
    [DataRow("", "rounded-sm", DisplayName = "A block, its corners slightly rounded")]
    [DataRow("line", "h-5", DisplayName = "A line, the 20px line it stands for")]
    [DataRow("line", "before:inset-y-1", DisplayName = "A line, its 12px bar centered")]
    [DataRow("circle", "rounded-full", DisplayName = "A circle, round")]
    [DataRow("circle", "shrink-0", DisplayName = "A circle, never squeezed")]
    public void Process_AShape_AddsItsUtilities(string shape, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = AttributeFor(shape);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new SkeletonTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The shape should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that every shape is hidden from assistive technology.
    /// </summary>
    /// <param name="shape">The shape, as the view names it, or an empty name for a block.</param>
    [TestMethod]
    [DataRow("", DisplayName = "A block")]
    [DataRow("line", DisplayName = "A line")]
    [DataRow("circle", DisplayName = "A circle")]
    public void Process_AnyShape_HidesItFromAssistiveTechnology(string shape)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = AttributeFor(shape);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new SkeletonTagHelper(), attribute);
        bool found = output.Attributes.TryGetAttribute("aria-hidden", out TagHelperAttribute? hidden);

        // Assert (Then)
        Assert.AreEqual(
            (true, "true"),
            (found, hidden?.Value?.ToString()),
            "The shape should say aria-hidden=\"true\".");
    }

    /// <summary>
    /// Unit test to verify that a shape keeps the class the view gave it, its size, and leaves its attribute out of the
    /// page.
    /// </summary>
    [TestMethod]
    public void Process_Line_KeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = AttributeFor("line");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "w-40");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new SkeletonTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool drawn = classes.Contains("h-5");
        bool kept = classes.Contains("w-40");
        bool attributeLeft = output.Attributes.ContainsName("skeleton");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (drawn, kept, attributeLeft),
            "The line should be drawn, keep the view's width, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a shape the skeleton does not have is refused rather than drawn as a block.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownShape_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = AttributeFor("square");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new SkeletonTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A skeleton's shapes are line and circle, or a block, so square should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the attribute that names a shape, with no value for a block.
    /// </summary>
    /// <param name="shape">The shape, or an empty name for a block.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute AttributeFor(string shape)
    {
        return shape.Length == 0
            ? new TagHelperAttribute("skeleton")
            : new TagHelperAttribute("skeleton", new HtmlString(shape));
    }

    #endregion Private Methods
}
