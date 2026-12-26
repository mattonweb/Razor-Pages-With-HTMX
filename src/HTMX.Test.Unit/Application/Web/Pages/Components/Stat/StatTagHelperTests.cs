namespace HTMX.Test.Unit.Application.Web.Pages.Components.Stat;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Stat;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="StatTagHelper"/> class: the utilities the list and
/// each of its parts get, and that a part the stat does not have is refused.
/// </summary>
[TestClass]
public sealed class StatTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the list and each part get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the list.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "@xl:grid-cols-2", DisplayName = "The list, two to a row from 576px")]
    [DataRow("", "@3xl:grid-cols-4", DisplayName = "The list, four to a row from 768px")]
    [DataRow("tile", "border-line", DisplayName = "A tile, bordered")]
    [DataRow("label", "text-fg-muted", DisplayName = "A label, muted")]
    [DataRow("figure", "text-2xl", DisplayName = "A figure, large")]
    [DataRow("figure", "tabular-nums", DisplayName = "A figure, in figures of equal width")]
    [DataRow("change", "[&>svg]:text-icon", DisplayName = "A change, its arrow in the icon color")]
    [DataRow("label", "[&>svg]:text-icon", DisplayName = "A label, its icon in the icon color")]
    [DataRow("label", "justify-between", DisplayName = "A label, its icon at the right end")]
    [DataRow("progress", "mt-3", DisplayName = "A progress bar, 12px under the words")]
    [DataRow("action", "mt-3", DisplayName = "An action, 12px under the rest")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("stat")
            : new TagHelperAttribute("stat", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new StatTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the stat does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("stat", new HtmlString("trend"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new StatTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A stat's parts are tile, label, figure and change, so trend should be refused.");
    }

    #endregion Public Methods
}
