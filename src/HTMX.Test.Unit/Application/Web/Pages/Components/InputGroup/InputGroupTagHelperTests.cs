namespace HTMX.Test.Unit.Application.Web.Pages.Components.InputGroup;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.InputGroup;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="InputGroupTagHelper"/> class: the utilities each
/// value of its attribute gives, and that a value it does not have is refused.
/// </summary>
[TestClass]
public sealed class InputGroupTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each value of the attribute gives the element its utilities.
    /// </summary>
    /// <param name="value">The attribute's value, or an empty string for none.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "flex-wrap", DisplayName = "The group, wrapping when it is too narrow")]
    [DataRow("", "[&>input]:flex-1", DisplayName = "The input, taking the room left")]
    [DataRow("", "[&>input]:min-w-20", DisplayName = "The input, never narrower than 80px")]
    [DataRow("", "[&>:focus-visible]:z-1", DisplayName = "The part with the focus, over its neighbors")]
    [DataRow("", "[&>svg]:pointer-events-none", DisplayName = "An icon, letting clicks through")]
    [DataRow("text", "bg-neutral-subtle", DisplayName = "Words, on the neutral face")]
    [DataRow("text", "text-fg-muted", DisplayName = "Words, muted")]
    [DataRow("text", "px-3", DisplayName = "Words, 12px at each side")]
    public void Process_AValue_AddsItsUtilities(string value, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = value.Length == 0
            ? new TagHelperAttribute("input-group")
            : new TagHelperAttribute("input-group", new HtmlString(value));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new InputGroupTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that each size sizes the group's controls and words.
    /// </summary>
    /// <param name="size">The size.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("small", "[&>:is(input,select,span)]:h-6", DisplayName = "Small, 24px high")]
    [DataRow("medium", "[&>svg]:top-[7px]", DisplayName = "Medium, its icon in the middle")]
    [DataRow("large", "[&>:is(input,select,span)]:h-10", DisplayName = "Large, 40px high")]
    public void Process_ASize_AddsItsUtilities(string size, string utility)
    {
        // Arrange (Given)
        InputGroupTagHelper helper = new InputGroupTagHelper { Size = size };

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(helper, new TagHelperAttribute("input-group"));
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The group should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a size the group does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownSize_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        InputGroupTagHelper helper = new InputGroupTagHelper { Size = "huge" };
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(helper, new TagHelperAttribute("input-group"));
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A group has three sizes, so huge should be refused.");
    }

    /// <summary>
    /// Unit test to verify that a value the attribute does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownValue_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("input-group", new HtmlString("icon"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new InputGroupTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "An icon is not a part of its own, so icon should be refused.");
    }

    #endregion Public Methods
}
