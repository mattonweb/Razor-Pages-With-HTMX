namespace HTMX.Test.Unit.Application.Web.Pages.Components.PasswordField;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.PasswordField;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="PasswordFieldTagHelper"/> class: the utilities each
/// value of its attribute gives, and that a value it does not have is refused.
/// </summary>
[TestClass]
public sealed class PasswordFieldTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each value of the attribute gives the element its utilities.
    /// </summary>
    /// <param name="value">The attribute's value, or an empty string for none.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "[&>input::-ms-reveal]:hidden", DisplayName = "The group, without the button Edge draws")]
    [DataRow("show", "aria-pressed:[&>svg:last-child]:block", DisplayName = "The button, its other icon while on")]
    [DataRow("meter", "data-[level=weak]:[&>:first-child]:bg-danger", DisplayName = "Weak, one bar")]
    [DataRow("meter", "data-[level=fair]:[&>:not(:last-child)]:bg-warning", DisplayName = "Fair, two bars")]
    [DataRow("meter", "data-[level=strong]:[&>span]:bg-success", DisplayName = "Strong, all three")]
    [DataRow("meter", "forced-colors:data-[level=strong]:[&>span]:bg-[color:Highlight]", DisplayName = "Strong, forced")]
    [DataRow("rules", "text-fg-muted", DisplayName = "The rules, muted")]
    public void Process_AValue_AddsItsUtilities(string value, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(value);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new PasswordFieldTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the group and its button carry what the script finds them by, the button off at first.
    /// </summary>
    /// <param name="value">The attribute's value, or an empty string for none.</param>
    /// <param name="name">The attribute the script reads.</param>
    /// <param name="expected">What it should say.</param>
    [TestMethod]
    [DataRow("", "data-password-field", "", DisplayName = "The group")]
    [DataRow("show", "data-action", "show-password", DisplayName = "The button, which only script makes work")]
    [DataRow("show", "aria-pressed", "false", DisplayName = "The button, off at first")]
    public void Process_AValue_AddsWhatTheScriptReads(string value, string name, string expected)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(value);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new PasswordFieldTagHelper(), attribute);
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
            ComponentRuns.Process(new PasswordFieldTagHelper(), Attribute("hide"));
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "One button shows and hides, so hide should be refused.");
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
            ? new TagHelperAttribute("password-field")
            : new TagHelperAttribute("password-field", new HtmlString(value));
    }

    #endregion Private Methods
}
