namespace HTMX.Test.Unit.Application.Web.Pages.Components.FilterBox;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.FilterBox;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="FilterBoxTagHelper"/> class: the utilities the
/// form gets, which reach its icon and its input, that a class the view wrote is kept and the attribute taken away, and
/// that a part, which the filter box does not have, is refused.
/// </summary>
[TestClass]
public sealed class FilterBoxTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the filter box gets the utilities that draw the form, its icon and its input.
    /// </summary>
    /// <param name="utility">One of the filter box's utilities.</param>
    [TestMethod]
    [DataRow("flex-[1_1_240px]", DisplayName = "The form, growing from 240px")]
    [DataRow("max-w-[360px]", DisplayName = "The form, stopping at 360px")]
    [DataRow("min-w-0", DisplayName = "The form, narrower than its input and Apply on a narrow card")]
    [DataRow("gap-2", DisplayName = "The form, Apply 8px after the input")]
    [DataRow("[&>svg]:left-2.5", DisplayName = "The icon, 10px from the input's left")]
    [DataRow("[&>svg]:text-fg-muted", DisplayName = "The icon, muted")]
    [DataRow("[&>svg]:pointer-events-none", DisplayName = "The icon, letting a click through to the input")]
    [DataRow("[&>input]:pl-9", DisplayName = "The input, clearing the icon")]
    public void Process_NoValue_AddsTheFilterBoxsUtilities(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("filter-box");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new FilterBoxTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The filter box should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the filter box keeps the class the view gave it and leaves its attribute out of the
    /// page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_KeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("filter-box");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mr-2");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new FilterBoxTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool drawn = classes.Contains("[&>input]:pl-9");
        bool kept = classes.Contains("mr-2");
        bool attributeLeft = output.Attributes.ContainsName("filter-box");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (drawn, kept, attributeLeft),
            "The filter box should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part is refused, since the filter box has none, rather than drawn as the form.
    /// </summary>
    [TestMethod]
    public void Process_AnyPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("filter-box", new HtmlString("input"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new FilterBoxTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "The filter box has no parts, so a part should be refused.");
    }

    #endregion Public Methods
}
