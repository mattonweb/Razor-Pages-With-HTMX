namespace HTMX.Test.Unit.Application.Web.Pages.Components.MultiSelect;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.MultiSelect;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="MultiSelectTagHelper"/> class: the utilities each value of
/// its attribute gives, and that a value it does not have is refused.
/// </summary>
[TestClass]
public sealed class MultiSelectTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each value of the attribute gives the element its utilities.
    /// </summary>
    /// <param name="value">The attribute's value, or an empty string for none.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "border-line-input", DisplayName = "A text input's border")]
    [DataRow("", "has-[[data-combo]>input:focus]:border-accent", DisplayName = "The focus on the box")]
    [DataRow("", "has-[[aria-invalid=true]]:border-danger", DisplayName = "The invalid border on the box")]
    [DataRow("", "[&>[data-combo]]:static", DisplayName = "The suggestions as wide as the box")]
    [DataRow("tags", "contents", DisplayName = "The tags in one row with the input")]
    public void Process_AValue_AddsItsUtilities(string value, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(value);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new MultiSelectTagHelper(), attribute);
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
            ComponentRuns.Process(new MultiSelectTagHelper(), Attribute("tag"));
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A tag is a chip, so tag should be refused.");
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
            ? new TagHelperAttribute("multi-select")
            : new TagHelperAttribute("multi-select", new HtmlString(value));
    }

    #endregion Private Methods
}
