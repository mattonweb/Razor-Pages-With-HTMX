namespace HTMX.Test.Unit.Application.Web.Pages.Components.Mask;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Mask;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="MaskTagHelper"/> class: each shape makes its
/// element square and clips it to its polygon, and a mask that names no shape the brand has is refused.
/// </summary>
[TestClass]
public sealed class MaskTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each shape makes its element square and clips it to the shape's polygon.
    /// </summary>
    /// <param name="shape">The shape, as the view names it.</param>
    /// <param name="corners">How many corners its polygon has.</param>
    [TestMethod]
    [DataRow("hexagon", 6, DisplayName = "The hexagon, six corners")]
    [DataRow("diamond", 4, DisplayName = "The diamond, four corners")]
    [DataRow("pentagon", 5, DisplayName = "The pentagon, five corners")]
    [DataRow("star", 10, DisplayName = "The star, ten corners")]
    public void Process_AShape_ClipsTheSquareToIt(string shape, int corners)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("mask", new HtmlString(shape));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new MaskTagHelper(), attribute);
        string[] classes = [.. ComponentRuns.ClassesOf(output)];
        string? clip = classes.FirstOrDefault(
            static name => name.StartsWith("[clip-path:polygon(", StringComparison.Ordinal));

        // Assert (Then)
        Assert.AreEqual(
            (true, corners),
            (classes.Contains("aspect-square"), clip?.Split(',').Length ?? 0),
            "The shape should make its element square and clip it to a polygon with that many corners.");
    }

    /// <summary>
    /// Unit test to verify that each round shape makes its element square and clips it.
    /// </summary>
    /// <param name="shape">The shape, as the view names it.</param>
    /// <param name="clip">The utility that clips the element.</param>
    [TestMethod]
    [DataRow("circle", "[clip-path:circle(50%)]", DisplayName = "The circle")]
    [DataRow("squircle", "[clip-path:inset(0_round_40%)]", DisplayName = "The squircle")]
    public void Process_ARoundShape_ClipsTheSquareToIt(string shape, string clip)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("mask", new HtmlString(shape));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new MaskTagHelper(), attribute);
        string[] classes = [.. ComponentRuns.ClassesOf(output)];

        // Assert (Then)
        Assert.AreEqual(
            (true, true),
            (classes.Contains("aspect-square"), classes.Contains(clip)),
            "The shape should make its element square and clip it.");
    }

    /// <summary>
    /// Unit test to verify that the shapes are listed in the order the brand gives them.
    /// </summary>
    [TestMethod]
    public void Shapes_Always_AreTheBrandsSix()
    {
        // Arrange (Given)
        const string Expected = "hexagon,diamond,pentagon,star,circle,squircle";

        // Act (When)
        string shapes = string.Join(",", MaskTagHelper.Shapes);

        // Assert (Then)
        Assert.AreEqual(
            Expected,
            shapes,
            "The shapes should be the brand's six, in its order.");
    }

    /// <summary>
    /// Unit test to verify that a mask naming no shape, or one the brand does not have, is refused rather than drawn.
    /// </summary>
    /// <param name="shape">The shape named, or an empty name for none.</param>
    [TestMethod]
    [DataRow("", DisplayName = "No shape")]
    [DataRow("heart", DisplayName = "A shape the brand does not have")]
    public void Process_NoShapeOfTheBrands_ThrowsInvalidOperationException(string shape)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = shape.Length == 0
            ? new TagHelperAttribute("mask")
            : new TagHelperAttribute("mask", new HtmlString(shape));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new MaskTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A mask should name one of the brand's shapes, or be refused.");
    }

    #endregion Public Methods
}
