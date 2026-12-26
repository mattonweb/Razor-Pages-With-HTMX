namespace HTMX.Test.Unit.Application.Web.Pages.Components.RadioGroup;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.RadioGroup;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="RadioGroupTagHelper"/> class: the utilities each
/// value of its attribute gives, and that a value it does not have is refused.
/// </summary>
[TestClass]
public sealed class RadioGroupTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each value of the attribute gives the element its utilities.
    /// </summary>
    /// <param name="value">The attribute's value, or an empty string for none.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "gap-2", DisplayName = "The column, its answers 8px apart")]
    [DataRow("row", "flex-wrap", DisplayName = "A row, wrapping")]
    [DataRow("row", "gap-x-4", DisplayName = "A row, its answers 16px apart")]
    [DataRow("option", "grid-cols-[auto_1fr]", DisplayName = "An answer, its radio before its label")]
    [DataRow("option", "[&>p]:col-start-2", DisplayName = "An answer, its hint under its label")]
    [DataRow("option", "has-disabled:[&>label]:text-fg-disabled", DisplayName = "An answer that cannot be chosen")]
    public void Process_AValue_AddsItsUtilities(string value, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = value.Length == 0
            ? new TagHelperAttribute("radio-group")
            : new TagHelperAttribute("radio-group", new HtmlString(value));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new RadioGroupTagHelper(), attribute);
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
        TagHelperAttribute attribute = new TagHelperAttribute("radio-group", new HtmlString("hint"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new RadioGroupTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A hint is the field's part, so hint should be refused.");
    }

    #endregion Public Methods
}
