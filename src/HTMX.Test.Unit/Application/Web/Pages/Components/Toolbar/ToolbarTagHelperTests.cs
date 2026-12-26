namespace HTMX.Test.Unit.Application.Web.Pages.Components.Toolbar;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Toolbar;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ToolbarTagHelper"/> class: the utilities the row
/// gets, which lay out what it holds and push its navigation landmark to the right end, that a class the view wrote is
/// kept and the attribute taken away, and that a part, which the toolbar does not have, is refused.
/// </summary>
[TestClass]
public sealed class ToolbarTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the toolbar gets the utilities that draw the row and lay out what it holds.
    /// </summary>
    /// <param name="utility">One of the toolbar's utilities.</param>
    [TestMethod]
    [DataRow("flex", DisplayName = "The row, its controls side by side")]
    [DataRow("flex-wrap", DisplayName = "The row, wrapping on a narrow card")]
    [DataRow("items-center", DisplayName = "The row, its controls centered on one line")]
    [DataRow("gap-3", DisplayName = "The row, its controls 12px apart")]
    [DataRow("border-b", DisplayName = "The row, over a bottom border")]
    [DataRow("border-line", DisplayName = "The row, its border in the border's color")]
    [DataRow("py-3", DisplayName = "The row, 12px above and below")]
    [DataRow("px-4", DisplayName = "The row, 16px at the sides")]
    [DataRow("[&>nav]:ml-auto", DisplayName = "The status filter, at the right end")]
    public void Process_NoValue_AddsTheToolbarsUtilities(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("toolbar");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ToolbarTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The toolbar should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the toolbar keeps the class the view gave it and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_KeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("toolbar");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "border-t");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ToolbarTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool drawn = classes.Contains("[&>nav]:ml-auto");
        bool kept = classes.Contains("border-t");
        bool attributeLeft = output.Attributes.ContainsName("toolbar");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (drawn, kept, attributeLeft),
            "The toolbar should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part the toolbar does not have is refused rather than drawn as the row.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("toolbar", new HtmlString("end"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new ToolbarTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A part the toolbar does not have should be refused.");
    }

    /// <summary>
    /// Unit test to verify that the actions sit at the right end, 8px apart, and leave the end to a segmented control
    /// before them.
    /// </summary>
    /// <param name="utility">One of the actions' utilities.</param>
    [TestMethod]
    [DataRow("ml-auto", DisplayName = "At the right end")]
    [DataRow("gap-2", DisplayName = "8px apart")]
    [DataRow("[nav+&]:ml-0", DisplayName = "Beside a segmented control")]
    public void Process_Actions_AddsTheirUtilities(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("toolbar", new HtmlString("actions"));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ToolbarTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The actions should have the utility {utility}.");
    }

    #endregion Public Methods
}
