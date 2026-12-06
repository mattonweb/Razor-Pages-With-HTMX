namespace HTMX.Test.Unit.Application.Web.Pages.Components.FieldRows;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.FieldRows;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="FieldRowsTagHelper"/> class: the utilities the
/// list gets, for its own rows and for what each row holds, that a class the view wrote is kept and the attribute taken
/// away with no other written, and that a part the list does not have is refused.
/// </summary>
[TestClass]
public sealed class FieldRowsTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the list gets its utilities, which also lay out each row and what it holds, so that a
    /// view writes the rows as plain HTML.
    /// </summary>
    /// <param name="utility">One of the list's utilities.</param>
    [TestMethod]
    [DataRow("grid", DisplayName = "List, a grid")]
    [DataRow("gap-2", DisplayName = "List, its rows 8px apart")]
    [DataRow("list-none", DisplayName = "List, no bullets")]
    [DataRow("m-0", DisplayName = "List, no margin of its own")]
    [DataRow("p-0", DisplayName = "List, no indent")]
    [DataRow("[&>li]:flex", DisplayName = "Row, what it holds side by side")]
    [DataRow("[&>li]:items-center", DisplayName = "Row, what it holds centered on one line")]
    [DataRow("[&>li]:gap-2", DisplayName = "Row, its control and its Remove 8px apart")]
    [DataRow("[&>li_:is(input,select)]:flex-1", DisplayName = "Row, its control filling it")]
    [DataRow("[&>li_:is(input,select)]:min-w-0", DisplayName = "Row, its control narrowing in a narrow window")]
    public void Process_NoValue_AddsTheListsUtilities(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("field-rows");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new FieldRowsTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The list should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the list keeps the class the view gave it, leaves its attribute out of the page, and is
    /// given no other attribute: the element ends with its class alone.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_KeepsTheViewsClassAndWritesNoOtherAttribute()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("field-rows");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mt-1");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new FieldRowsTagHelper(), attribute, viewClass);
        bool list = ComponentRuns.ClassesOf(output).Contains("[&>li]:flex");
        bool kept = ComponentRuns.ClassesOf(output).Contains("mt-1");
        string written = string.Join(" ", output.Attributes.Select(static each => each.Name));

        // Assert (Then)
        Assert.AreEqual(
            (true, true, "class"),
            (list, kept, written),
            "The list should be drawn, keep the view's class, and have no attribute but its class.");
    }

    /// <summary>
    /// Unit test to verify that a part the list does not have is refused rather than drawn as the list.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("field-rows", new HtmlString("row"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new FieldRowsTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A part the list does not have should be refused.");
    }

    #endregion Public Methods
}
