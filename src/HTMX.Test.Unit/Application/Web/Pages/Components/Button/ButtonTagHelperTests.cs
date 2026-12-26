namespace HTMX.Test.Unit.Application.Web.Pages.Components.Button;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HTMX.Application.Web.Pages.Components.Button;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ButtonTagHelper"/> class: the utilities each
/// look, design and size gives an element, that a class the view wrote is kept, and that an option it does not know is
/// refused.
/// </summary>
[TestClass]
public sealed class ButtonTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a primary button gets the utilities every button shares and the primary look's own,
    /// and keeps the class the view gave it.
    /// </summary>
    [TestMethod]
    public void Process_PrimaryLook_AddsTheSharedAndPrimaryUtilities()
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput(new TagHelperAttribute("class", "ml-auto"));

        // Act (When)
        Process("primary", output);
        string[] classes = ClassesOf(output);
        bool shared = classes.Contains("inline-flex");
        bool primary = classes.Contains("bg-accent-fill");
        bool kept = classes.Contains("ml-auto");
        bool secondary = classes.Contains("bg-surface");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, true, false),
            (shared, primary, kept, secondary),
            "A primary button should have the shared utilities, the primary fill and the view's class alone.");
    }

    /// <summary>
    /// Unit test to verify that an icon button is square, as wide as it is high, with no padding.
    /// </summary>
    [TestMethod]
    public void Process_IconLook_IsSquare()
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput();

        // Act (When)
        Process("icon", output);
        string[] classes = ClassesOf(output);

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (classes.Contains("w-control"), classes.Contains("px-0"), classes.Contains("px-3")),
            "An icon button should be as wide as a control is high, with no padding.");
    }

    /// <summary>
    /// Unit test to verify that the icon look for an inverse surface, such as a toast, is square and takes that
    /// surface's text color rather than the icon color.
    /// </summary>
    [TestMethod]
    public void Process_IconInverseLook_IsSquareInTheInverseText()
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput();

        // Act (When)
        Process("icon-inverse", output);
        string[] classes = ClassesOf(output);
        bool square = classes.Contains("w-control");
        bool inverse = classes.Contains("text-on-inverse");
        bool icon = classes.Contains("text-icon");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (square, inverse, icon),
            "An icon button on an inverse surface should be square, in the surface's text color.");
    }

    /// <summary>
    /// Unit test to verify that a button keeps its states in forced colors, as a Windows contrast theme sets them, by
    /// naming the theme's own colors: its gray when it is disabled, and when it is busy its label hidden in the
    /// button's face under a ring whose top is the highlight.
    /// </summary>
    [TestMethod]
    public void Process_AnyLook_KeepsItsStatesInForcedColors()
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput();

        // Act (When)
        Process("secondary", output);
        string[] classes = ClassesOf(output);
        bool disabled = classes.Contains("forced-colors:disabled:text-[color:GrayText]");
        bool hidden = classes.Contains("forced-colors:busy:text-[color:ButtonFace]");
        bool spinner = classes.Contains("forced-colors:busy:after:border-t-[color:Highlight]");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, true),
            (disabled, hidden, spinner),
            "A button should be the theme's gray when disabled, and hide its label under a highlighted ring when busy.");
    }

    /// <summary>
    /// Unit test to verify that a quieter design takes the place of the look's solid fill, and that naming the solid
    /// design draws what naming none does.
    /// </summary>
    /// <param name="look">The look.</param>
    /// <param name="design">The design.</param>
    /// <param name="face">The face expected.</param>
    [TestMethod]
    [DataRow("primary", "solid", "bg-accent-fill", DisplayName = "Solid primary")]
    [DataRow("primary", "soft", "bg-accent-subtle", DisplayName = "Soft primary")]
    [DataRow("danger", "solid", "bg-danger-fill", DisplayName = "Solid danger")]
    [DataRow("danger", "soft", "bg-danger-subtle", DisplayName = "Soft danger")]
    [DataRow("danger", "outline", "bg-surface", DisplayName = "Outline danger")]
    public void Process_DesignNamed_DrawsThatFaceAlone(string look, string design, string face)
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput();

        // Act (When)
        Process(new ButtonTagHelper { Look = look, Design = design }, output);
        string faces = string.Join(
            ' ',
            ClassesOf(output).Where(static name => name.StartsWith("bg-", StringComparison.Ordinal)));

        // Assert (Then)
        Assert.AreEqual(
            face,
            faces,
            $"A {design} {look} button should have that design's face alone.");
    }

    /// <summary>
    /// Unit test to verify that each size has its own height and padding, or its own width when the button holds an
    /// icon alone.
    /// </summary>
    /// <param name="look">The look.</param>
    /// <param name="size">The size, or <see langword="null"/> for none.</param>
    /// <param name="height">The height expected.</param>
    /// <param name="width">The padding or the width expected.</param>
    [TestMethod]
    [DataRow("secondary", null, "h-control", "px-3", DisplayName = "None named")]
    [DataRow("secondary", "small", "h-6", "px-2", DisplayName = "Small")]
    [DataRow("secondary", "medium", "h-control", "px-3", DisplayName = "Medium")]
    [DataRow("secondary", "large", "h-10", "px-4", DisplayName = "Large")]
    [DataRow("icon", "small", "h-6", "w-6", DisplayName = "Small icon")]
    [DataRow("icon", "large", "h-10", "w-10", DisplayName = "Large icon")]
    [DataRow("icon-inverse", "small", "h-6", "w-6", DisplayName = "Small icon on an inverse surface")]
    public void Process_SizeNamed_SetsTheHeightAndWidth(string look, string? size, string height, string width)
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput();

        // Act (When)
        Process(new ButtonTagHelper { Look = look, Size = size }, output);
        string[] classes = ClassesOf(output);

        // Assert (Then)
        Assert.AreEqual(
            (true, true),
            (classes.Contains(height), classes.Contains(width)),
            $"The button should have {height} and {width}.");
    }

    /// <summary>
    /// Unit test to verify that an option the tag helper does not know is refused rather than drawn as some other, and
    /// so is a design its look does not have.
    /// </summary>
    /// <param name="look">The look.</param>
    /// <param name="design">The design, or <see langword="null"/> for none.</param>
    /// <param name="size">The size, or <see langword="null"/> for none.</param>
    [TestMethod]
    [DataRow("tertiary", null, null, DisplayName = "No such look")]
    [DataRow("secondary", "soft", null, DisplayName = "A soft secondary button")]
    [DataRow("primary", "outline", null, DisplayName = "An outline primary button")]
    [DataRow("danger", "dashed", null, DisplayName = "No such design")]
    [DataRow("secondary", null, "huge", DisplayName = "No such size")]
    public void Process_UnknownOption_ThrowsInvalidOperationException(string look, string? design, string? size)
    {
        // Arrange (Given)
        TagHelperOutput output = CreateOutput();
        ButtonTagHelper helper = new ButtonTagHelper { Look = look, Design = design, Size = size };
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
    /// Makes a button as Razor hands it to the tag helper.
    /// </summary>
    /// <param name="attributes">The attributes the view wrote.</param>
    /// <returns>The button.</returns>
    private static TagHelperOutput CreateOutput(params TagHelperAttribute[] attributes)
    {
        return new TagHelperOutput(
            "button",
            new TagHelperAttributeList(attributes),
            static (_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));
    }

    /// <summary>
    /// Runs the tag helper on a button with a look, as Razor would.
    /// </summary>
    /// <param name="look">The look, as the view names it.</param>
    /// <param name="output">The button.</param>
    private static void Process(string look, TagHelperOutput output)
    {
        Process(new ButtonTagHelper { Look = look }, output);
    }

    /// <summary>
    /// Runs the tag helper with the options a view gave it, as Razor would.
    /// </summary>
    /// <param name="helper">The tag helper.</param>
    /// <param name="output">The button.</param>
    private static void Process(ButtonTagHelper helper, TagHelperOutput output)
    {
        TagHelperContext context = new TagHelperContext(
            new TagHelperAttributeList(),
            new Dictionary<object, object>(),
            "button");
        helper.Process(context, output);
    }

    /// <summary>
    /// Reads the classes a button was given.
    /// </summary>
    /// <param name="output">The button.</param>
    /// <returns>Its classes, one to an entry.</returns>
    private static string[] ClassesOf(TagHelperOutput output)
    {
        TagHelperAttributeList attributes = output.Attributes;
        string value = attributes["class"]?.Value?.ToString() ?? string.Empty;
        return value.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }

    #endregion Private Methods
}
