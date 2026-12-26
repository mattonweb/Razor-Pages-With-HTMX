namespace HTMX.Test.Unit.Application.Web.Pages.Components.Button;

using System;
using HTMX.Application.Web.Pages.Components.Button;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ButtonGroupTagHelper"/> class: that a group joins
/// the buttons inside it, and that a part it does not have is refused.
/// </summary>
[TestClass]
public sealed class ButtonGroupTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a group takes the corners from its buttons, but for the outer ones, and has neighbors
    /// share a border.
    /// </summary>
    /// <param name="utility">A utility the group should have.</param>
    [TestMethod]
    [DataRow("[&>*]:rounded-none", DisplayName = "No inner corners")]
    [DataRow("[&>*:first-child]:rounded-l-sm", DisplayName = "The first's outer corners")]
    [DataRow("[&>*:last-child]:rounded-r-sm", DisplayName = "The last's outer corners")]
    [DataRow("[&>*:not(:first-child)]:-ml-px", DisplayName = "A shared border")]
    public void Process_AGroup_JoinsItsButtons(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("button-group", HtmlString.Empty);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ButtonGroupTagHelper(), attribute);

        // Assert (Then)
        Assert.Contains(
            utility,
            ComponentRuns.ClassesOf(output),
            $"A group should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the group does not have is refused.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("button-group", new HtmlString("vertical"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new ButtonGroupTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A part the group does not have should be refused.");
    }

    #endregion Public Methods
}
