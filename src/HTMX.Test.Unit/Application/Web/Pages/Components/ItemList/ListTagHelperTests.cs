namespace HTMX.Test.Unit.Application.Web.Pages.Components.ItemList;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.ItemList;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ListTagHelper"/> class: the utilities the list
/// gets, which reach its rows and the icon that leads one, those of its two parts, main and actions, that a class the
/// view wrote is kept and the attribute taken away, and that a part the list does not have is refused.
/// </summary>
[TestClass]
public sealed class ListTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the list, the element with no part named, gets the utilities that draw it and its rows.
    /// </summary>
    /// <param name="utility">One of the list's utilities.</param>
    [TestMethod]
    [DataRow("list-none", DisplayName = "The list, with no bullets or numbers")]
    [DataRow("[&>li]:flex", DisplayName = "Each row, its parts side by side")]
    [DataRow("[&>li]:min-h-row", DisplayName = "Each row, at least 44px high")]
    [DataRow("[&>li]:gap-3", DisplayName = "Each row, its parts 12px apart")]
    [DataRow("[&>li]:px-4", DisplayName = "Each row, 16px at the sides")]
    [DataRow("[&>li]:py-3", DisplayName = "Each row, 12px above and below")]
    [DataRow("[&>li]:border-b", DisplayName = "Each row, a line under it")]
    [DataRow("[&>li:last-child]:border-b-0", DisplayName = "The last row, no line under it")]
    [DataRow("[&>li>svg]:text-icon", DisplayName = "The lead icon, in the icons' color")]
    [DataRow("[&>li:has(>input:checked)]:bg-accent-subtle", DisplayName = "A checked row, tinted")]
    [DataRow("[&>li:has([aria-current=true])]:bg-accent-subtle", DisplayName = "The current row, tinted")]
    [DataRow(
        "forced-colors:[&>li:has([aria-current=true])]:outline-[Highlight]",
        DisplayName = "The current row, outlined in forced colors")]
    [DataRow("@max-xl:[&>li]:flex-wrap", DisplayName = "Each row on a narrow card, wrapping")]
    public void Process_NoValue_AddsTheListsUtilities(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("list");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ListTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The list should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that each part of a row gets the utilities that draw it.
    /// </summary>
    /// <param name="part">The part, as the view names it.</param>
    /// <param name="utility">One of the part's utilities.</param>
    [TestMethod]
    [DataRow("main", "flex-1", DisplayName = "Main, taking the rest of the row")]
    [DataRow("main", "wrap-anywhere", DisplayName = "Main, breaking anywhere rather than overflowing")]
    [DataRow("main", "[&>strong]:font-semibold", DisplayName = "Main, its title semibold")]
    [DataRow("main", "[&>a]:font-semibold", DisplayName = "Main, its title link semibold")]
    [DataRow("main", "[&>span]:text-fg-muted", DisplayName = "Main, its second line muted")]
    [DataRow("main", "[&>label]:cursor-pointer", DisplayName = "Main, its title a label")]
    [DataRow("control", "flex-none", DisplayName = "Control, no wider than itself")]
    [DataRow("actions", "shrink-0", DisplayName = "Actions, no narrower than their content")]
    [DataRow("actions", "gap-2", DisplayName = "Actions, 8px apart")]
    [DataRow("actions", "flex-wrap", DisplayName = "Actions, wrapping")]
    [DataRow("actions", "@max-xl:basis-full", DisplayName = "Actions on a narrow card, on a line of their own")]
    [DataRow("actions", "@max-xl:[li:has(>svg)>&]:pl-8", DisplayName = "Actions on a narrow card, under the title")]
    public void Process_APart_AddsThePartsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("list", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ListTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The list's {part} should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the list keeps the class the view gave it and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_KeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("list");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "border-t");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ListTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool drawn = classes.Contains("list-none");
        bool kept = classes.Contains("border-t");
        bool attributeLeft = output.Attributes.ContainsName("list");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (drawn, kept, attributeLeft),
            "The list should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part the list does not have is refused rather than drawn as the list.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("list", new HtmlString("row"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new ListTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A list's parts are main and actions, so row should be refused.");
    }

    #endregion Public Methods
}
