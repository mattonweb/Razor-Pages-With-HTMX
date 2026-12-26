namespace HTMX.Test.Unit.Application.Web.Pages.Components.Field;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Field;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ControlSizeTagHelper"/> class: the utilities each
/// value of its attribute gives, and that a value it does not have is refused.
/// </summary>
[TestClass]
public sealed class ControlSizeTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each value of the attribute gives the element its utilities.
    /// </summary>
    /// <param name="value">The attribute's value, or an empty string for none.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("small", "[&:not(textarea)]:h-6", DisplayName = "Small, 24px high")]
    [DataRow("small", "text-xs", DisplayName = "Small, its type")]
    [DataRow("small", "px-2", DisplayName = "Small, 8px at each side")]
    [DataRow("large", "[&:not(textarea)]:h-10", DisplayName = "Large, 40px high")]
    [DataRow("large", "text-base", DisplayName = "Large, its type")]
    [DataRow("large", "px-4", DisplayName = "Large, 16px at each side")]
    public void Process_AValue_AddsItsUtilities(string value, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = value.Length == 0
            ? new TagHelperAttribute("control-size")
            : new TagHelperAttribute("control-size", new HtmlString(value));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ControlSizeTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The control should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that medium, or no size, adds nothing to how a control looks without the attribute.
    /// </summary>
    [TestMethod]
    public void Process_Medium_AddsNothing()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("control-size", new HtmlString("medium"));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ControlSizeTagHelper(), attribute);

        // Assert (Then)
        Assert.IsEmpty(
            ComponentRuns.ClassesOf(output),
            "A medium control should keep the look every control has.");
    }

    /// <summary>
    /// Unit test to verify that a value the attribute does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownValue_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("control-size", new HtmlString("huge"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new ControlSizeTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A control has three sizes, so huge should be refused.");
    }

    #endregion Public Methods
}
