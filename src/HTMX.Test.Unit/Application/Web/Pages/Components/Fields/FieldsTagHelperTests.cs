namespace HTMX.Test.Unit.Application.Web.Pages.Components.Fields;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Fields;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="FieldsTagHelper"/> class: the utilities the list
/// gets, for its own columns and for the labels and values inside it, that a class the view wrote is kept and the
/// attribute taken away with no other written, and that a part the list does not have is refused.
/// </summary>
[TestClass]
public sealed class FieldsTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the list gets its utilities, which also give the labels and values inside it their
    /// look, so that a view writes those as plain HTML.
    /// </summary>
    /// <param name="utility">One of the list's utilities.</param>
    [TestMethod]
    [DataRow("grid", DisplayName = "List, a grid")]
    [DataRow(
        "grid-cols-[repeat(auto-fill,minmax(min(260px,100%),1fr))]",
        DisplayName = "List, as many columns at least 260px wide as fit, or one as wide as the list")]
    [DataRow("gap-x-6", DisplayName = "List, its columns 24px apart")]
    [DataRow("gap-y-4", DisplayName = "List, its rows 16px apart")]
    [DataRow("m-0", DisplayName = "List, no margin of its own")]
    [DataRow("[&_dt]:text-sm", DisplayName = "Label, small")]
    [DataRow("[&_dt]:text-fg-muted", DisplayName = "Label, muted")]
    [DataRow("[&_dd]:mt-0.5", DisplayName = "Value, 2px below its label")]
    [DataRow("[&_dd]:wrap-anywhere", DisplayName = "Value, breaking anywhere rather than overflowing")]
    public void Process_NoValue_AddsTheListsUtilities(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("fields");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new FieldsTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The list should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the list keeps the class the view gave it, as a form's card body does, leaves its
    /// attribute out of the page, and is given no other attribute: the element ends with its class alone.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_KeepsTheViewsClassAndWritesNoOtherAttribute()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("fields");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "p-4");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new FieldsTagHelper(), attribute, viewClass);
        bool list = ComponentRuns.ClassesOf(output).Contains("gap-x-6");
        bool kept = ComponentRuns.ClassesOf(output).Contains("p-4");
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
        TagHelperAttribute attribute = new TagHelperAttribute("fields", new HtmlString("label"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new FieldsTagHelper(), attribute);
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
