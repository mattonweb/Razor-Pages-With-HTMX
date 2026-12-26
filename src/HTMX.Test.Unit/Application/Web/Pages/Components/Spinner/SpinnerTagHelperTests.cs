namespace HTMX.Test.Unit.Application.Web.Pages.Components.Spinner;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Spinner;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="SpinnerTagHelper"/> class: the utilities of each
/// size, who a screen reader reads the spinner to, and that a size it does not have is refused.
/// </summary>
[TestClass]
public sealed class SpinnerTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each value of the attribute gives the spinner its utilities.
    /// </summary>
    /// <param name="value">The attribute's value, or an empty string for none.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "size-4", DisplayName = "16px without a size")]
    [DataRow("medium", "size-4", DisplayName = "Medium, 16px")]
    [DataRow("small", "size-3", DisplayName = "Small, 12px")]
    [DataRow("large", "size-8", DisplayName = "Large, 32px")]
    [DataRow("large", "border-3", DisplayName = "Large, a 3px ring")]
    [DataRow("", "animate-spin", DisplayName = "Turning")]
    [DataRow("", "border-t-accent", DisplayName = "Its arc in the accent")]
    [DataRow("", "motion-reduce:[animation-duration:2s]", DisplayName = "Slower with less motion")]
    [DataRow("", "forced-colors:border-t-[color:Highlight]", DisplayName = "Its arc the highlight in forced colors")]
    public void Process_AValue_AddsItsUtilities(string value, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = value.Length == 0
            ? new TagHelperAttribute("spinner")
            : new TagHelperAttribute("spinner", new HtmlString(value));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new SpinnerTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The spinner should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a spinner beside its words is hidden from a screen reader, and one the view named is a
    /// picture with that name.
    /// </summary>
    [TestMethod]
    public void Process_NamedOrNot_IsAPictureOrHidden()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("spinner");
        TagHelperAttribute name = new TagHelperAttribute("aria-label", "Its name");

        // Act (When)
        TagHelperAttributeList plain = ComponentRuns.Process(new SpinnerTagHelper(), attribute).Attributes;
        TagHelperAttributeList named = ComponentRuns.Process(new SpinnerTagHelper(), attribute, name).Attributes;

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
    /// Unit test to verify that a value the spinner does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownValue_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("spinner", new HtmlString("huge"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new SpinnerTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A spinner has three sizes, so huge should be refused.");
    }

    #endregion Public Methods
}
