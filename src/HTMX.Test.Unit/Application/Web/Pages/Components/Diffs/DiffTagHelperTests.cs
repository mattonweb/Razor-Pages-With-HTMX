namespace HTMX.Test.Unit.Application.Web.Pages.Components.Diffs;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Diffs;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="DiffTagHelper"/> class: the utilities the frame
/// and each part of its table get, and that a part it does not have is refused.
/// </summary>
[TestClass]
public sealed class DiffTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the frame and each part of its table get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the frame itself.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "overflow-x-auto", DisplayName = "The frame, scrolling sideways")]
    [DataRow("", "rounded-lg", DisplayName = "The frame, its large corners")]
    [DataRow("", "border-line", DisplayName = "The frame, its border")]
    [DataRow("table", "min-w-[440px]", DisplayName = "The table, never narrower than 440px")]
    [DataRow("table", "table-fixed", DisplayName = "The table, its columns fixed")]
    [DataRow("table", "text-sm", DisplayName = "The table, small text")]
    [DataRow("caption", "sr-only", DisplayName = "The caption, for screen readers alone")]
    [DataRow("head", "text-fg-muted", DisplayName = "The column headings, muted")]
    [DataRow("field-heading", "w-[120px]", DisplayName = "The Field column, 120px wide")]
    [DataRow("field-heading", "font-semibold", DisplayName = "The Field column's heading, semibold")]
    [DataRow("heading", "font-semibold", DisplayName = "A column's heading, semibold")]
    [DataRow("body", "[&>tr:last-child>*]:border-b-0", DisplayName = "The rows, no line under the last")]
    [DataRow("field", "font-semibold", DisplayName = "A row's field, semibold")]
    [DataRow("value", "px-3", DisplayName = "A value, 12px of padding across")]
    [DataRow("value", "py-2", DisplayName = "A value, 8px of padding down")]
    [DataRow("value", "border-b", DisplayName = "A value, a line below")]
    [DataRow("value", "align-top", DisplayName = "A value, aligned to the top")]
    [DataRow("value", "wrap-anywhere", DisplayName = "A value, breaking anywhere")]
    [DataRow("before", "bg-danger-subtle", DisplayName = "The old value, on the danger color's fill")]
    [DataRow("before", "line-through", DisplayName = "The old value, struck through")]
    [DataRow("before", "decoration-danger", DisplayName = "The old value, struck in the danger color")]
    [DataRow("after", "bg-success-subtle", DisplayName = "The new value, on the success color's fill")]
    [DataRow("after", "no-underline", DisplayName = "The new value, not underlined")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("diff")
            : new TagHelperAttribute("diff", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new DiffTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that only the Field column is given a width, so that Before and After share the rest.
    /// </summary>
    [TestMethod]
    public void Process_AValueHeading_LeavesItsWidthToTheTable()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("diff", new HtmlString("heading"));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new DiffTagHelper(), attribute);
        bool sized = ComponentRuns.ClassesOf(output).Contains("w-[120px]");

        // Assert (Then)
        Assert.IsFalse(
            sized,
            "The Before and After headings should share what the Field column leaves.");
    }

    /// <summary>
    /// Unit test to verify that a part the diff does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("diff", new HtmlString("row"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new DiffTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A row needs no utilities of its own, so row should be refused.");
    }

    #endregion Public Methods
}
