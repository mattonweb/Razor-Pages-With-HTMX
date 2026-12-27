namespace HTMX.Test.Unit.Application.Web.Pages.Components.Steps;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Steps;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="StepsTagHelper"/> class: the utilities the list
/// and each step's state get, that a done step says so out of sight and the current step says it is current, and that
/// a state the steps do not have is refused.
/// </summary>
[TestClass]
public sealed class StepsTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the list and each state get their utilities.
    /// </summary>
    /// <param name="part">The state, as the view names it, or an empty name for the list.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "flex", DisplayName = "The list, a row")]
    [DataRow("", "list-none", DisplayName = "The list, with no numbers of its own")]
    [DataRow("done", "flex-1", DisplayName = "A done step, sharing the row")]
    [DataRow("done", "[&>span:first-child]:bg-accent-fill", DisplayName = "A done step, its circle filled")]
    [DataRow("done", "before:border-accent-fill", DisplayName = "A done step, its line colored")]
    [DataRow("current", "font-semibold", DisplayName = "The current step, its label bold")]
    [DataRow("current", "[&>span:first-child]:text-accent", DisplayName = "The current step, its number colored")]
    [DataRow("error", "text-danger", DisplayName = "A step with an error, red")]
    [DataRow("error", "[&>span:first-child]:border-danger", DisplayName = "A step with an error, its ring red")]
    [DataRow("detail", "text-xs", DisplayName = "A detail, small")]
    [DataRow("next", "text-fg-muted", DisplayName = "A step to come, gray")]
    [DataRow("next", "before:border-line", DisplayName = "A step to come, its line gray")]
    [DataRow("next", "first:before:hidden", DisplayName = "A first step, with no line before it")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = AttributeFor(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new StepsTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that each state tells assistive technology what it is: a done step by text out of sight
    /// after its label, the current step by <c>aria-current="step"</c>, and a step to come by nothing.
    /// </summary>
    /// <param name="part">The state, as the view names it.</param>
    /// <param name="after">What should follow the step's label.</param>
    /// <param name="current">What its <c>aria-current</c> should say, or nothing.</param>
    [TestMethod]
    [DataRow("done", "<span class=\"sr-only\"> (done)</span>", "", DisplayName = "A done step")]
    [DataRow("current", "", "step", DisplayName = "The current step")]
    [DataRow("next", "", "", DisplayName = "A step to come")]
    [DataRow("error", "<span class=\"sr-only\"> (needs attention)</span>", "", DisplayName = "A step with an error")]
    public void Process_AState_SaysWhatItIs(string part, string after, string current)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = AttributeFor(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new StepsTagHelper(), attribute);
        string said = output.Attributes.TryGetAttribute("aria-current", out TagHelperAttribute? aria)
            ? aria.Value?.ToString() ?? string.Empty
            : string.Empty;

        // Assert (Then)
        Assert.AreEqual(
            (after, current),
            (output.PostContent.GetContent(), said),
            "The step should say what it is, and nothing more.");
    }

    /// <summary>
    /// Unit test to verify that a state the steps do not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownState_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = AttributeFor("skipped");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new StepsTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A step is done, current, next or error, so skipped should be refused.");
    }

    /// <summary>
    /// Unit test to verify that a layout adds its utilities, and that the usual one, named or not, does not.
    /// </summary>
    /// <param name="layout">The layout, as the view names it, or <see langword="null"/> when it names none.</param>
    /// <param name="expected">Whether the vertical layout's utility should be there.</param>
    [TestMethod]
    [DataRow(null, false, DisplayName = "No layout named")]
    [DataRow("horizontal", false, DisplayName = "The usual layout")]
    [DataRow("vertical", true, DisplayName = "The other layout")]
    public void Process_ALayout_AddsItsUtilities(string? layout, bool expected)
    {
        // Arrange (Given)
        StepsTagHelper helper = new StepsTagHelper { Layout = layout };

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(helper, new TagHelperAttribute("steps"));
        bool added = ComponentRuns.ClassesOf(output).Contains("flex-col");

        // Assert (Then)
        Assert.AreEqual(
            expected,
            added,
            "Only the vertical layout should have its utility.");
    }

    /// <summary>
    /// Unit test to verify that a layout the steps do not have is refused rather than drawn as the usual one.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownLayout_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        StepsTagHelper helper = new StepsTagHelper { Layout = "diagonal" };
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(helper, new TagHelperAttribute("steps"));
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "An unknown layout should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the attribute that names a part, with no value for the list.
    /// </summary>
    /// <param name="part">The part, or an empty name for the list.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute AttributeFor(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("steps")
            : new TagHelperAttribute("steps", new HtmlString(part));
    }

    #endregion Private Methods
}
