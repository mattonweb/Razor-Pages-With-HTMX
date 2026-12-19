namespace HTMX.Test.Unit.Application.Web.Pages.Components.BulkBar;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.BulkBar;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="BulkBarTagHelper"/> class: the utilities the bar
/// and its count get, the marks the application's script finds the bar by, and that a part it does not have is
/// refused.
/// </summary>
[TestClass]
public sealed class BulkBarTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the bar and its count get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the bar itself.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "hidden", DisplayName = "The bar, hidden at first")]
    [DataRow("", "in-[form:has(tbody_input:checked)]:flex", DisplayName = "The bar, shown while a box is checked")]
    [DataRow("", "sticky", DisplayName = "The bar, sticking")]
    [DataRow("", "bottom-4", DisplayName = "The bar, 16px above the bottom of the window")]
    [DataRow("", "w-fit", DisplayName = "The bar, as wide as its parts")]
    [DataRow("", "mx-auto", DisplayName = "The bar, centered")]
    [DataRow("", "max-w-[calc(100%-32px)]", DisplayName = "The bar, at most the card's width less 32px")]
    [DataRow("", "my-3", DisplayName = "The bar, 12px from what is above and below")]
    [DataRow("", "rounded-lg", DisplayName = "The bar, large corners")]
    [DataRow("", "shadow-popup", DisplayName = "The bar, a popup's shadow")]
    [DataRow("", "gap-2", DisplayName = "The bar, its parts 8px apart")]
    [DataRow("", "flex-wrap", DisplayName = "The bar, its parts wrapping")]
    [DataRow("", "pl-4", DisplayName = "The bar, 16px of padding at the left")]
    [DataRow("count", "font-semibold", DisplayName = "The count, semibold")]
    [DataRow("count", "tabular-nums", DisplayName = "The count, in figures of equal width")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("bulk-bar")
            : new TagHelperAttribute("bulk-bar", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new BulkBarTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the bar, and not its count, is marked for the script that counts the rows checked and
    /// the one that keeps the toasts from covering it.
    /// </summary>
    /// <param name="part">The part, or an empty name for the bar itself.</param>
    /// <param name="marked">Whether it should be marked.</param>
    [TestMethod]
    [DataRow("", true, DisplayName = "The bar, marked")]
    [DataRow("count", false, DisplayName = "The count, not marked")]
    public void Process_APart_MarksOnlyTheBar(string part, bool marked)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("bulk-bar")
            : new TagHelperAttribute("bulk-bar", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new BulkBarTagHelper(), attribute);

        // Assert (Then)
        Assert.AreEqual(
            (marked, marked),
            (output.Attributes.ContainsName("data-bulk-bar"), output.Attributes.ContainsName("data-bottom-bar")),
            "Only the bar should carry data-bulk-bar and data-bottom-bar.");
    }

    /// <summary>
    /// Unit test to verify that a part the bulk bar does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("bulk-bar", new HtmlString("clear"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new BulkBarTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "Clear is a ghost button, not a part, so clear should be refused.");
    }

    #endregion Public Methods
}
