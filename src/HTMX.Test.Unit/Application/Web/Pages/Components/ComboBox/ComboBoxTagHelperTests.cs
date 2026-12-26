namespace HTMX.Test.Unit.Application.Web.Pages.Components.ComboBox;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.ComboBox;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ComboBoxTagHelper"/> class: the utilities each value of
/// its attribute gives, and that a value it does not have is refused.
/// </summary>
[TestClass]
public sealed class ComboBoxTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each value of the attribute gives the element its utilities.
    /// </summary>
    /// <param name="value">The attribute's value, or an empty string for none.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "relative", DisplayName = "The suggestions are placed by it")]
    [DataRow("", "[&>input]:pr-9", DisplayName = "Room for the button")]
    [DataRow("suggestions", "shadow-popup", DisplayName = "The panel, over the page")]
    [DataRow("suggestions", "max-h-[280px]", DisplayName = "The panel, scrolling when long")]
    [DataRow("option", "aria-selected:bg-surface-hover", DisplayName = "The suggestion the arrow keys are on")]
    [DataRow("option", "forced-colors:aria-selected:outline-[Highlight]", DisplayName = "The same in forced colors")]
    [DataRow("note", "text-fg-muted", DisplayName = "The line under them")]
    public void Process_AValue_AddsItsUtilities(string value, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(value);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ComboBoxTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the application's script finds carries the attribute it is found by.
    /// </summary>
    /// <param name="value">The attribute's value, or an empty string for none.</param>
    /// <param name="hook">The attribute the script looks for.</param>
    [TestMethod]
    [DataRow("", "data-combo", DisplayName = "The combo box")]
    [DataRow("suggestions", "data-combo-suggestions", DisplayName = "The panel")]
    public void Process_APartTheScriptFinds_AddsItsHook(string value, string hook)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(value);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ComboBoxTagHelper(), attribute);

        // Assert (Then)
        Assert.IsTrue(
            output.Attributes.ContainsName(hook),
            $"The script should find the part by {hook}.");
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
            ComponentRuns.Process(new ComboBoxTagHelper(), Attribute("item"));
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A combo box has options, not items, so item should be refused.");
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
            ? new TagHelperAttribute("combo-box")
            : new TagHelperAttribute("combo-box", new HtmlString(value));
    }

    #endregion Private Methods
}
