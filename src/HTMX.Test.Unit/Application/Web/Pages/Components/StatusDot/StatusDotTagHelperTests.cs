namespace HTMX.Test.Unit.Application.Web.Pages.Components.StatusDot;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.StatusDot;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="StatusDotTagHelper"/> class: the utilities of each
/// tone and size, who a screen reader reads the dot to, and that a tone or size it does not have is refused.
/// </summary>
[TestClass]
public sealed class StatusDotTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each value of the attribute gives the dot its utilities.
    /// </summary>
    /// <param name="value">The attribute's value, or an empty string for none.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "rounded-[50%]", DisplayName = "A dot, round")]
    [DataRow("", "bg-neutral", DisplayName = "Neutral without a tone")]
    [DataRow("neutral", "bg-neutral", DisplayName = "Neutral")]
    [DataRow("success", "bg-success", DisplayName = "Success")]
    [DataRow("warning", "bg-warning", DisplayName = "Warning")]
    [DataRow("danger", "bg-danger", DisplayName = "Danger")]
    [DataRow("info", "bg-info", DisplayName = "Info")]
    [DataRow("", "forced-colors:bg-[color:CanvasText]", DisplayName = "The theme's text color in forced colors")]
    public void Process_AValue_AddsItsUtilities(string value, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = value.Length == 0
            ? new TagHelperAttribute("status-dot")
            : new TagHelperAttribute("status-dot", new HtmlString(value));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new StatusDotTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The dot should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that each size gives the dot its width and height.
    /// </summary>
    /// <param name="size">The size, or <see langword="null"/> for the default.</param>
    /// <param name="utility">Its utility.</param>
    [TestMethod]
    [DataRow(null, "size-2", DisplayName = "8px without a size")]
    [DataRow("medium", "size-2", DisplayName = "Medium, 8px")]
    [DataRow("small", "size-1.5", DisplayName = "Small, 6px")]
    [DataRow("large", "size-3", DisplayName = "Large, 12px")]
    public void Process_ASize_AddsItsUtility(string? size, string utility)
    {
        // Arrange (Given)
        StatusDotTagHelper helper = new StatusDotTagHelper { Size = size };

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(helper, new TagHelperAttribute("status-dot"));
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The dot should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a size the dot does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownSize_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        StatusDotTagHelper helper = new StatusDotTagHelper { Size = "huge" };
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(helper, new TagHelperAttribute("status-dot"));
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A dot has three sizes, so huge should be refused.");
    }

    /// <summary>
    /// Unit test to verify that a dot beside its words is hidden from a screen reader, and one the view named is a
    /// picture with that name.
    /// </summary>
    [TestMethod]
    public void Process_NamedOrNot_IsAPictureOrHidden()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("status-dot");
        TagHelperAttribute name = new TagHelperAttribute("aria-label", "Its name");

        // Act (When)
        TagHelperAttributeList plain = ComponentRuns.Process(new StatusDotTagHelper(), attribute).Attributes;
        TagHelperAttributeList named = ComponentRuns.Process(new StatusDotTagHelper(), attribute, name).Attributes;

        // Assert (Then)
        Assert.AreEqual(
            ("true", false),
            (plain["aria-hidden"]?.Value, plain.ContainsName("role")),
            "Without a name it should be hidden from a screen reader.");
        Assert.AreEqual(
            ("img", false),
            (named["role"]?.Value, named.ContainsName("aria-hidden")),
            "With a name it should be a picture a screen reader reads.");
    }

    /// <summary>
    /// Unit test to verify that a value the dot does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownValue_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("status-dot", new HtmlString("online"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new StatusDotTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A dot is named by its tone, not its meaning, so online should be refused.");
    }

    #endregion Public Methods
}
