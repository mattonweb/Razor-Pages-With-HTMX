namespace HTMX.Test.Unit.Application.Web.Pages.Components.Choices;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Choices;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ChoicesTagHelper"/> class: the utilities the row
/// and each choice get, and that a part it does not have is refused.
/// </summary>
[TestClass]
public sealed class ChoicesTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the row and each choice get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the row itself.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "flex-wrap", DisplayName = "The row, wrapping")]
    [DataRow("", "gap-2", DisplayName = "The row, its choices 8px apart")]
    [DataRow("choice", "h-7", DisplayName = "A choice, 28px high")]
    [DataRow("choice", "px-3", DisplayName = "A choice, 12px at each side")]
    [DataRow("choice", "gap-1.5", DisplayName = "A choice, its box 6px before its text")]
    [DataRow("choice", "rounded-full", DisplayName = "A choice, a pill")]
    [DataRow("choice", "border-line-input", DisplayName = "A choice, an input border")]
    [DataRow("choice", "has-checked:bg-accent-subtle", DisplayName = "A choice, the accent's fill when checked")]
    [DataRow("choice", "has-checked:border-accent", DisplayName = "A choice, the accent's border when checked")]
    [DataRow("choice", "has-checked:text-accent", DisplayName = "A choice, the accent's text when checked")]
    [DataRow("choice", "*:focus-visible:outline-none", DisplayName = "A choice, no ring round the box")]
    [DataRow("choice", "has-focus-visible:outline-2", DisplayName = "A choice, the ring round the pill")]
    [DataRow("choice", "cursor-pointer", DisplayName = "A choice, the click target")]
    [DataRow("list", "grid", DisplayName = "The stacked list, a column")]
    [DataRow("item", "grid-cols-[auto_1fr]", DisplayName = "A stacked choice, its box before its label")]
    [DataRow("item", "[&>p]:col-start-2", DisplayName = "A stacked choice, its hint under its label")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("choices")
            : new TagHelperAttribute("choices", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ChoicesTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the choices do not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("choices", new HtmlString("box"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new ChoicesTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "The box is the checkbox itself, not a part, so box should be refused.");
    }

    #endregion Public Methods
}
