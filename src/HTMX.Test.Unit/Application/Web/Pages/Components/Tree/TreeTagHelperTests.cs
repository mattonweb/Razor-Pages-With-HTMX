namespace HTMX.Test.Unit.Application.Web.Pages.Components.Tree;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Tree;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="TreeTagHelper"/> class: the utilities each value of
/// its attribute gives, and that a value it does not have is refused.
/// </summary>
[TestClass]
public sealed class TreeTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each value of the attribute gives the element its utilities.
    /// </summary>
    /// <param name="value">The attribute's value, or an empty string for none.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "[details>&]:ml-4", DisplayName = "A level inside a branch, further in")]
    [DataRow("branch", "[&[open]>summary>svg:first-child]:rotate-90", DisplayName = "The chevron of an open branch")]
    [DataRow("item", "pl-8", DisplayName = "A leaf, its name under a branch's")]
    [DataRow("item", "aria-[current=page]:bg-accent-subtle", DisplayName = "The current page")]
    [DataRow("item", "forced-colors:aria-[current=page]:outline-[Highlight]", DisplayName = "The current page in forced colors")]
    [DataRow("fact", "ml-auto", DisplayName = "A fact, at the right")]
    [DataRow("choice", "[&>input]:flex-none", DisplayName = "A checkbox before the row")]
    public void Process_AValue_AddsItsUtilities(string value, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(value);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new TreeTagHelper(), attribute);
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
    [DataRow("choice", "data-tree-choice", DisplayName = "A row with a checkbox")]
    public void Process_APartTheScriptFinds_AddsItsHook(string value, string hook)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(value);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new TreeTagHelper(), attribute);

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
            ComponentRuns.Process(new TreeTagHelper(), Attribute("leaf"));
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A leaf is an item, so leaf should be refused.");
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
            ? new TagHelperAttribute("tree")
            : new TagHelperAttribute("tree", new HtmlString(value));
    }

    #endregion Private Methods
}
