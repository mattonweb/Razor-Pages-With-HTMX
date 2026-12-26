namespace HTMX.Test.Unit.Application.Web.Pages.Components.Chip;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Components.Chip;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ChipTagHelper"/> class: the utilities each
/// tone, design and size gives a chip, its dot and its Remove, that a class the view wrote is kept, and that an option
/// it does not know is refused.
/// </summary>
[TestClass]
public sealed class ChipTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a success chip gets the utilities every chip shares and the success tone's own, and
    /// keeps the class the view gave it.
    /// </summary>
    [TestMethod]
    public void Process_SuccessTone_AddsTheSharedAndSuccessUtilities()
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput(new TagHelperAttribute("class", "ml-2"));

        // Act (When)
        Process("success", output);
        string[] classes = ClassesOf(output);
        bool shared = classes.Contains("rounded-full");
        bool success = classes.Contains("bg-success-subtle");
        bool kept = classes.Contains("ml-2");
        bool neutral = classes.Contains("bg-neutral-subtle");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, true, false),
            (shared, success, kept, neutral),
            "A success chip should have the shared utilities, the success fill and the view's class alone.");
    }

    /// <summary>
    /// Unit test to verify that a chip keeps its dot in forced colors, as a Windows contrast theme sets them, where the
    /// dot's fill would otherwise take the window's color: it names the theme's text color.
    /// </summary>
    [TestMethod]
    public void Process_AnyTone_KeepsItsDotInForcedColors()
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput();

        // Act (When)
        Process("neutral", output);
        bool dot = ClassesOf(output).Contains("forced-colors:before:bg-[color:CanvasText]");

        // Assert (Then)
        Assert.IsTrue(dot, "A chip's dot should take the theme's text color in forced colors.");
    }

    /// <summary>
    /// Unit test to verify that a chip's design gives its tone that design's own colors.
    /// </summary>
    /// <param name="design">The design.</param>
    /// <param name="tone">The tone.</param>
    /// <param name="utility">A utility that belongs to that design and tone.</param>
    [TestMethod]
    [DataRow("soft", "neutral", "bg-neutral-subtle", DisplayName = "Soft, neutral")]
    [DataRow("soft", "success", "bg-success-subtle", DisplayName = "Soft, success")]
    [DataRow("soft", "danger", "bg-danger-subtle", DisplayName = "Soft, danger")]
    [DataRow("soft", "warning", "bg-warning-subtle", DisplayName = "Soft, warning")]
    [DataRow("soft", "info", "bg-info-subtle", DisplayName = "Soft, info")]
    [DataRow("soft", "brand", "bg-brand-subtle", DisplayName = "Soft, brand")]
    [DataRow("outline", "neutral", "border-neutral", DisplayName = "Outline, neutral")]
    [DataRow("outline", "success", "border-success", DisplayName = "Outline, success")]
    [DataRow("outline", "danger", "border-danger", DisplayName = "Outline, danger")]
    [DataRow("outline", "warning", "border-warning", DisplayName = "Outline, warning")]
    [DataRow("outline", "info", "border-info", DisplayName = "Outline, info")]
    [DataRow("outline", "brand", "border-brand-text", DisplayName = "Outline, brand")]
    [DataRow("solid", "neutral", "bg-neutral-fill", DisplayName = "Solid, neutral")]
    [DataRow("solid", "success", "bg-success-fill", DisplayName = "Solid, success")]
    [DataRow("solid", "danger", "bg-danger-fill", DisplayName = "Solid, danger")]
    [DataRow("solid", "warning", "bg-warning-fill", DisplayName = "Solid, warning")]
    [DataRow("solid", "info", "bg-info-fill", DisplayName = "Solid, info")]
    [DataRow("solid", "brand", "bg-brand", DisplayName = "Solid, brand")]
    [DataRow("outline", "info", "bg-surface", DisplayName = "Outline, on the surface")]
    [DataRow("solid", "warning", "text-on-warning", DisplayName = "Solid warning, its dark text")]
    public void Process_DesignNamed_AddsTheDesignsColors(string design, string tone, string utility)
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput();

        // Act (When)
        Process(new ChipTagHelper { Tone = tone, Design = design }, output);

        // Assert (Then)
        Assert.Contains(
            utility,
            ClassesOf(output),
            $"The {design} design in the {tone} tone should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that each size has its own height and dot, medium when the view names none.
    /// </summary>
    /// <param name="size">The size, or <see langword="null"/> for none.</param>
    /// <param name="height">The height expected.</param>
    /// <param name="dot">The dot's size expected.</param>
    [TestMethod]
    [DataRow(null, "h-6", "before:size-2", DisplayName = "None named")]
    [DataRow("small", "h-5", "before:size-1.5", DisplayName = "Small")]
    [DataRow("medium", "h-6", "before:size-2", DisplayName = "Medium")]
    [DataRow("large", "h-7", "before:size-2", DisplayName = "Large")]
    public void Process_SizeNamed_SetsTheHeightAndTheDot(string? size, string height, string dot)
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput();

        // Act (When)
        Process(new ChipTagHelper { Tone = "info", Size = size }, output);
        string[] classes = ClassesOf(output);

        // Assert (Then)
        Assert.AreEqual(
            (true, true),
            (classes.Contains(height), classes.Contains(dot)),
            $"The chip should be {height} with a {dot} dot.");
    }

    /// <summary>
    /// Unit test to verify that a chip told to leave out its dot has nothing before its label.
    /// </summary>
    [TestMethod]
    public void Process_WithoutItsDot_DrawsNothingBeforeTheLabel()
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput();

        // Act (When)
        Process(new ChipTagHelper { Tone = "info", HasDot = false }, output);
        bool dot = ClassesOf(output).Any(static name => name.Contains("before:", StringComparison.Ordinal));

        // Assert (Then)
        Assert.IsFalse(dot, "A chip without its dot should draw nothing before its label.");
    }

    /// <summary>
    /// Unit test to verify that the link that takes a chip away is drawn as its round x, not as a chip.
    /// </summary>
    [TestMethod]
    public void Process_RemoveOnALink_DrawsTheButtonAndNotAChip()
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput();
        output.TagName = "a";

        // Act (When)
        Process(new ChipTagHelper { Tone = "remove" }, output);
        string[] classes = ClassesOf(output);

        // Assert (Then)
        Assert.AreEqual(
            (true, false),
            (classes.Contains("size-5"), classes.Contains("rounded-full")),
            "The chip's Remove should be the round x, not a chip.");
    }

    /// <summary>
    /// Unit test to verify that an option the tag helper does not know is refused rather than drawn as some other, and
    /// so is a chip that is a link or a button, or a Remove that is neither.
    /// </summary>
    /// <param name="element">The element the view wrote.</param>
    /// <param name="tone">The tone.</param>
    /// <param name="design">The design, or <see langword="null"/> for none.</param>
    /// <param name="size">The size, or <see langword="null"/> for none.</param>
    [TestMethod]
    [DataRow("span", "critical", null, null, DisplayName = "No such tone, soft")]
    [DataRow("span", "critical", "outline", null, DisplayName = "No such tone, outline")]
    [DataRow("span", "critical", "solid", null, DisplayName = "No such tone, solid")]
    [DataRow("span", "info", "dashed", null, DisplayName = "No such design")]
    [DataRow("span", "info", null, "huge", DisplayName = "No such size")]
    [DataRow("span", "remove", null, null, DisplayName = "A Remove nobody can press")]
    [DataRow("a", "info", null, null, DisplayName = "A chip that is a link")]
    [DataRow("button", "info", null, null, DisplayName = "A chip that is a button")]
    public void Process_UnknownOption_ThrowsInvalidOperationException(
        string element,
        string tone,
        string? design,
        string? size)
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput();
        output.TagName = element;
        ChipTagHelper helper = new ChipTagHelper { Tone = tone, Design = design, Size = size };
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            Process(helper, output);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "An option the tag helper does not know should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes a chip as Razor hands it to the tag helper.
    /// </summary>
    /// <param name="attributes">The attributes the view wrote.</param>
    /// <returns>The chip.</returns>
    private static TagHelperOutput CreateOutput(params TagHelperAttribute[] attributes)
    {
        return new TagHelperOutput(
            "span",
            new TagHelperAttributeList(attributes),
            static (_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));
    }

    /// <summary>
    /// Runs the tag helper on a chip with a tone, as Razor would.
    /// </summary>
    /// <param name="tone">The tone, as the view names it.</param>
    /// <param name="output">The chip.</param>
    private static void Process(string tone, TagHelperOutput output)
    {
        Process(new ChipTagHelper { Tone = tone }, output);
    }

    /// <summary>
    /// Runs the tag helper with the options a view gave it, as Razor would.
    /// </summary>
    /// <param name="helper">The tag helper.</param>
    /// <param name="output">The chip.</param>
    private static void Process(ChipTagHelper helper, TagHelperOutput output)
    {
        TagHelperContext context = new TagHelperContext(
            new TagHelperAttributeList(),
            new Dictionary<object, object>(),
            "chip");
        helper.Process(context, output);
    }

    /// <summary>
    /// Reads the classes a chip was given.
    /// </summary>
    /// <param name="output">The chip.</param>
    /// <returns>Its classes, one to an entry.</returns>
    private static string[] ClassesOf(TagHelperOutput output)
    {
        TagHelperAttributeList attributes = output.Attributes;
        string value = attributes["class"]?.Value?.ToString() ?? string.Empty;
        return value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }

    #endregion Private Methods
}
