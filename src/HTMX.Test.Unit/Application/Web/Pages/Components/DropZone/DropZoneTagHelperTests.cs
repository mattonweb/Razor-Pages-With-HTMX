namespace HTMX.Test.Unit.Application.Web.Pages.Components.DropZone;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.DropZone;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="DropZoneTagHelper"/> class: the utilities each
/// value of its attribute gives, and that a value it does not have is refused.
/// </summary>
[TestClass]
public sealed class DropZoneTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each value of the attribute gives the element its utilities.
    /// </summary>
    /// <param name="value">The attribute's value, or an empty string for none.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "border-line-input", DisplayName = "The area, a solid border")]
    [DataRow("", "in-data-dropping:bg-accent-subtle", DisplayName = "Files over the area, washed")]
    [DataRow("", "has-focus-visible:outline-2", DisplayName = "The keyboard on it, a ring round it")]
    [DataRow("", "[@media(scripting:enabled)]:[&>input]:opacity-0", DisplayName = "The input, out of sight")]
    [DataRow("files", "[&>li]:px-0!", DisplayName = "The files, in line with the area")]
    [DataRow("picture", "size-10", DisplayName = "A picture, 40px")]
    public void Process_AValue_AddsItsUtilities(string value, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(value);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new DropZoneTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a value the attribute does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownValue_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new DropZoneTagHelper(), Attribute("button"));
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "The whole area is the button, so button should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the component's attribute, as the view writes it.
    /// </summary>
    /// <param name="value">Its value, or an empty string for none.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string value)
    {
        return value.Length == 0
            ? new TagHelperAttribute("drop-zone")
            : new TagHelperAttribute("drop-zone", new HtmlString(value));
    }

    #endregion Private Methods
}
