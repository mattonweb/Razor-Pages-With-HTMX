namespace HTMX.Test.Unit.Application.Web.Pages.Components.NumberField;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.NumberField;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="NumberFieldTagHelper"/> class: the utilities each
/// value of its attribute gives, and that a value it does not have is refused.
/// </summary>
[TestClass]
public sealed class NumberFieldTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each value of the attribute gives the element its utilities.
    /// </summary>
    /// <param name="value">The attribute's value, or an empty string for none.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "[&>input]:text-center", DisplayName = "The number, centered")]
    [DataRow("", "max-w-48", DisplayName = "The group, 192px wide at most")]
    [DataRow("", "[@media(scripting:enabled)]:[&>input]:[appearance:textfield]", DisplayName = "No arrows with script")]
    public void Process_AValue_AddsItsUtilities(string value, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(value);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new NumberFieldTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the group and its buttons carry what the script finds them by, and which way each
    /// steps.
    /// </summary>
    /// <param name="value">The attribute's value, or an empty string for none.</param>
    /// <param name="name">The attribute the script reads.</param>
    /// <param name="expected">What it should say.</param>
    [TestMethod]
    [DataRow("", "data-number-field", "", DisplayName = "The group")]
    [DataRow("less", "data-step", "-1", DisplayName = "Less, a step down")]
    [DataRow("more", "data-step", "1", DisplayName = "More, a step up")]
    [DataRow("more", "data-action", "step-number", DisplayName = "A button, which only script makes work")]
    [DataRow("less", "tabindex", "-1", DisplayName = "A button, out of the order of the keyboard")]
    public void Process_AValue_AddsWhatTheScriptReads(string value, string name, string expected)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(value);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new NumberFieldTagHelper(), attribute);
        TagHelperAttribute? added = output.Attributes[name];

        // Assert (Then)
        Assert.AreEqual(
            expected,
            added?.Value?.ToString(),
            $"The part should say {name} for the script.");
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
            ComponentRuns.Process(new NumberFieldTagHelper(), Attribute("reset"));
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A number field has no reset button, so reset should be refused.");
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
            ? new TagHelperAttribute("number-field")
            : new TagHelperAttribute("number-field", new HtmlString(value));
    }

    #endregion Private Methods
}
