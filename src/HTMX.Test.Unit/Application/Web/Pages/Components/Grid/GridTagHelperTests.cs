namespace HTMX.Test.Unit.Application.Web.Pages.Components.Grid;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Grid;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="GridTagHelper"/> class: the utilities the table and
/// each of its parts get, that a class the view wrote is kept and the attribute taken away, that a row whose attribute
/// Razor left out gets nothing, and that a part the grid does not have is refused.
/// </summary>
[TestClass]
public sealed class GridTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the grid gives the part its attribute names that part's own utilities, and gives the
    /// table its utilities when the attribute has no value.
    /// </summary>
    /// <param name="part">
    /// The part the attribute names, or <see langword="null"/> for an attribute with no value.
    /// </param>
    /// <param name="utility">A utility that belongs to that part alone.</param>
    [TestMethod]
    [DataRow(null, "border-collapse", DisplayName = "Grid")]
    [DataRow(null, "[--grid-title:var(--accent)]", DisplayName = "Grid, its title links in the accent")]
    [DataRow(null, "[&_tbody_tr:has(input:checked)]:bg-accent-subtle", DisplayName = "Grid, a checked row tinted")]
    [DataRow(null, "[&_tbody_tr[aria-selected=true]]:bg-accent-subtle", DisplayName = "Grid, a selected row tinted")]
    [DataRow(
        null,
        "forced-colors:[&_tbody_tr[aria-selected=true]]:outline-[Highlight]",
        DisplayName = "Grid, a selected row outlined in forced colors")]
    [DataRow(
        null,
        "[&_tbody_tr:hover:not([aria-selected=true],:has(input:checked))]:bg-surface-hover",
        DisplayName = "Grid, a row under the pointer, unless selected or checked")]
    [DataRow(null, "in-busy:[&>tbody]:opacity-50", DisplayName = "Grid, its rows fading while busy")]
    [DataRow("stack", "border-collapse", DisplayName = "Stacking grid, a grid")]
    [DataRow("stack", "@max-xl:[&>thead]:sr-only", DisplayName = "Stacking grid, its headers kept for screen readers")]
    [DataRow(
        "stack",
        "@max-xl:[&_td:last-child]:basis-full",
        DisplayName = "Stacking grid, its last cell under the others on a narrow card")]
    [DataRow("scroll", "overflow-x-auto", DisplayName = "Scroll box")]
    [DataRow("scroll", "relative", DisplayName = "Scroll box, which places its hidden labels")]
    [DataRow("sort", "[[aria-sort]>&>svg]:opacity-100", DisplayName = "Sort header, its arrow on the sorted column")]
    [DataRow("title", "[&>a]:text-(--grid-title)", DisplayName = "Title, a link")]
    [DataRow("title", "[&>strong]:font-semibold", DisplayName = "Title, a name with no page")]
    [DataRow("title", "[&>label]:cursor-pointer", DisplayName = "Title, a selection box's label")]
    [DataRow("number", "tabular-nums", DisplayName = "Number")]
    [DataRow("actions", "py-0", DisplayName = "Actions")]
    [DataRow("archived", "[--grid-title:var(--text-muted)]", DisplayName = "Archived row")]
    [DataRow("select", "pr-0", DisplayName = "Selection column")]
    public void Process_PartNamed_AddsThePartsUtilities(string? part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part is null
            ? new TagHelperAttribute("grid")
            : new TagHelperAttribute("grid", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new GridTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a grid with no value draws the table, which does not stack, and none of its parts,
    /// keeps the class the view gave it, and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_DrawsTheTableAndKeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("grid");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mt-4");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new GridTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool table = classes.Contains("border-collapse");
        bool kept = classes.Contains("mt-4");
        bool scroll = classes.Contains("overflow-x-auto");
        bool stacks = classes.Contains("@max-xl:block");
        bool attributeLeft = output.Attributes.ContainsName("grid");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false, false, false),
            (table, kept, scroll, stacks, attributeLeft),
            "The table should have its own utilities and the view's class, not stack, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a row whose attribute Razor left out, as it does when the view's value is null, as for
    /// a row that is not archived, gets no utilities.
    /// </summary>
    [TestMethod]
    public void Process_AttributeLeftOut_AddsNothing()
    {
        // Arrange (Given)
        TagHelperContext context = new TagHelperContext(
            new TagHelperAttributeList(),
            new Dictionary<object, object>(),
            "grid");
        TagHelperOutput output = ComponentRuns.CreateOutput(new TagHelperAttributeList());

        // Act (When)
        new GridTagHelper().Process(context, output);
        int classes = ComponentRuns.ClassesOf(output).Length;

        // Assert (Then)
        Assert.AreEqual(
            0,
            classes,
            "A row whose grid attribute was left out should get no utilities.");
    }

    /// <summary>
    /// Unit test to verify that a part the grid does not have is refused rather than drawn as some other part.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("grid", new HtmlString("sidebar"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new GridTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A part the grid does not have should be refused.");
    }

    #endregion Public Methods
}
