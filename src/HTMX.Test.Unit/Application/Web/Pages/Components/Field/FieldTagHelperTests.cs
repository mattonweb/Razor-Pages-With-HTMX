namespace HTMX.Test.Unit.Application.Web.Pages.Components.Field;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Field;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="FieldTagHelper"/> class: the utilities a field and
/// each of its parts get, that a class the view wrote is kept and the attribute taken away, and that a part the field
/// does not have is refused.
/// </summary>
[TestClass]
public sealed class FieldTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the field gives the part its attribute names that part's utilities, and gives the field
    /// itself its utilities when the attribute has no value.
    /// </summary>
    /// <param name="part">
    /// The part the attribute names, or <see langword="null"/> for an attribute with no value.
    /// </param>
    /// <param name="utility">One of that part's utilities.</param>
    [TestMethod]
    [DataRow(null, "gap-1", DisplayName = "Field, its label, control, hint and message 4px apart")]
    [DataRow(null, "[&>:is(label,legend)]:text-sm", DisplayName = "Field, its label small")]
    [DataRow(null, "[&>:is(label,legend)]:font-semibold", DisplayName = "Field, its label semibold")]
    [DataRow(null, "[&>legend]:mb-1", DisplayName = "Field, a group's legend 4px above what it names")]
    [DataRow(
        null,
        "[&_:is(input:not([type=checkbox],[type=radio]),select,textarea)]:w-full",
        DisplayName = "Field, its control at the field's full width")]
    [DataRow(
        null,
        "has-[:is([aria-required=true],[data-val-required])]:[&>:is(label,legend)]:after:content-['_*'_/_'']",
        DisplayName = "Field, a required control's label followed by an asterisk not read")]
    [DataRow(
        null,
        "has-[:is([aria-required=true],[data-val-required])]:[&>:is(label,legend)]:after:text-danger",
        DisplayName = "Field, the asterisk red")]
    [DataRow("hint", "text-fg-muted", DisplayName = "Hint, muted")]
    [DataRow("message", "text-danger", DisplayName = "Message, red")]
    [DataRow("message", "empty:hidden", DisplayName = "Message, no space while there is none")]
    [DataRow("summary", "bg-danger-subtle", DisplayName = "Summary, a red face")]
    [DataRow("summary", "border-danger-line", DisplayName = "Summary, a red border")]
    [DataRow("summary", "mb-4", DisplayName = "Summary, 16px above the form")]
    [DataRow("summary", "[&_ul]:pl-5", DisplayName = "Summary, its list indented 20px")]
    [DataRow("summary", "[&.validation-summary-valid]:hidden", DisplayName = "Summary, no space while there is none")]
    public void Process_PartNamed_AddsThePartsUtilities(string? part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part is null
            ? new TagHelperAttribute("field")
            : new TagHelperAttribute("field", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new FieldTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a field with no value draws the field and no part, keeps the class the view gave it,
    /// and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_DrawsTheFieldAndKeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("field");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "col-span-2");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new FieldTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool field = classes.Contains("gap-1");
        bool kept = classes.Contains("col-span-2");
        bool message = classes.Contains("text-danger");
        bool attributeLeft = output.Attributes.ContainsName("field");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false, false),
            (field, kept, message, attributeLeft),
            "The field should be drawn with no part's look, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part the field does not have is refused rather than drawn as the field.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("field", new HtmlString("label"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new FieldTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A part the field does not have should be refused.");
    }

    #endregion Public Methods
}
