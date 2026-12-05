namespace HTMX.Test.Unit.Application.Web.Pages.Components.Relation;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Relation;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="RelationTagHelper"/> class: the utilities a
/// relation field's box gets, and those it gives the button joined to its end, that a class the view wrote is kept and
/// the attribute taken away, and that a part the box does not have is refused.
/// </summary>
[TestClass]
public sealed class RelationTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the box gets the utilities that make it look like a control and join the button to its
    /// right end.
    /// </summary>
    /// <param name="utility">One of the box's utilities.</param>
    [TestMethod]
    [DataRow("min-h-control", DisplayName = "Box, at least a control's height")]
    [DataRow("border-line-input", DisplayName = "Box, an input's border")]
    [DataRow("rounded-sm", DisplayName = "Box, a small radius")]
    [DataRow("pl-3", DisplayName = "Box, 12px of padding at its left")]
    [DataRow("gap-2", DisplayName = "Box, its link, chip and button 8px apart")]
    [DataRow("[&>button]:ml-auto", DisplayName = "Button, at the box's right end")]
    [DataRow("[&>button]:h-[calc(var(--control-height)_-_2px)]", DisplayName = "Button, filling the box's height")]
    [DataRow("[&>button]:rounded-[0_var(--radius-sm)_var(--radius-sm)_0]", DisplayName = "Button, square on the left")]
    [DataRow("[&>button]:[border-width:0_0_0_1px]", DisplayName = "Button, a line at its left and no other border")]
    public void Process_NoValue_AddsTheBoxsUtilities(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("relation");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new RelationTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The box should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the box keeps the class the view gave it and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_KeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("relation");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mt-2");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new RelationTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool drawn = classes.Contains("min-h-control");
        bool kept = classes.Contains("mt-2");
        bool attributeLeft = output.Attributes.ContainsName("relation");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (drawn, kept, attributeLeft),
            "The box should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part the box does not have is refused rather than drawn as the box.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("relation", new HtmlString("button"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new RelationTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A part the box does not have should be refused.");
    }

    #endregion Public Methods
}
