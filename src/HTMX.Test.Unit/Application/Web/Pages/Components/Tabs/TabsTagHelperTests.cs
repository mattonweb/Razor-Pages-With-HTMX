namespace HTMX.Test.Unit.Application.Web.Pages.Components.Tabs;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Tabs;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="TabsTagHelper"/> class: the utilities the tabs'
/// row, each tab and its count get, that a class the view wrote is kept and the attribute taken away, and that a part
/// the tabs do not have is refused.
/// </summary>
[TestClass]
public sealed class TabsTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the tabs give the part their attribute names that part's own utilities, and give the
    /// row its utilities when the attribute has no value.
    /// </summary>
    /// <param name="part">
    /// The part the attribute names, or <see langword="null"/> for an attribute with no value.
    /// </param>
    /// <param name="utility">A utility that belongs to that part alone.</param>
    [TestMethod]
    [DataRow(null, "flex-wrap", DisplayName = "Tabs, a row that wraps")]
    [DataRow(null, "mb-4", DisplayName = "Tabs, 16px above the section")]
    [DataRow("tab", "-mb-px", DisplayName = "Tab, its bar over the row's line")]
    [DataRow("tab", "aria-[current=page]:text-accent", DisplayName = "Tab, current")]
    [DataRow("tab", "aria-[current=page]:border-accent", DisplayName = "Tab, current, its bar")]
    [DataRow("tab", "not-aria-[current=page]:not-aria-disabled:hover:text-fg", DisplayName = "Tab, under the pointer")]
    [DataRow(
        "tab",
        "forced-colors:aria-[current=page]:border-[color:Highlight]",
        DisplayName = "Tab, current in forced colors")]
    [DataRow(
        "tab",
        "forced-colors:not-aria-[current=page]:border-b-0",
        DisplayName = "Tab, not current in forced colors")]
    [DataRow("tab", "[&>svg]:size-[18px]", DisplayName = "Tab, its icon 18px")]
    [DataRow("tab", "aria-disabled:text-fg-disabled", DisplayName = "Tab, unavailable")]
    [DataRow("beside", "@xl:flex", DisplayName = "Beside, the tabs and their section in a row")]
    [DataRow("count", "tabular-nums", DisplayName = "Count, in figures of equal width")]
    [DataRow("count", "forced-colors:border", DisplayName = "Count, in forced colors")]
    public void Process_PartNamed_AddsThePartsUtilities(string? part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part is null
            ? new TagHelperAttribute("tabs")
            : new TagHelperAttribute("tabs", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new TabsTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that tabs with no value draw the row and no tab, keep the class the view gave them, and
    /// leave their attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_DrawsTheRowAndKeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("tabs");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mt-4");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new TabsTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool row = classes.Contains("flex-wrap");
        bool kept = classes.Contains("mt-4");
        bool tab = classes.Contains("-mb-px");
        bool attributeLeft = output.Attributes.ContainsName("tabs");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false, false),
            (row, kept, tab, attributeLeft),
            "The row should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part the tabs do not have is refused rather than drawn as some other part.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("tabs", new HtmlString("sidebar"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new TabsTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A part the tabs do not have should be refused.");
    }

    /// <summary>
    /// Unit test to verify that a layout adds its utilities, and that the usual one, named or not, does not.
    /// </summary>
    /// <param name="layout">The layout, as the view names it, or <see langword="null"/> when it names none.</param>
    /// <param name="expected">Whether the vertical layout's utility should be there.</param>
    [TestMethod]
    [DataRow(null, false, DisplayName = "No layout named")]
    [DataRow("horizontal", false, DisplayName = "The usual layout")]
    [DataRow("vertical", true, DisplayName = "The other layout")]
    public void Process_ALayout_AddsItsUtilities(string? layout, bool expected)
    {
        // Arrange (Given)
        TabsTagHelper helper = new TabsTagHelper { Layout = layout };

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(helper, new TagHelperAttribute("tabs"));
        bool added = ComponentRuns.ClassesOf(output).Contains("@xl:flex-col");

        // Assert (Then)
        Assert.AreEqual(
            expected,
            added,
            "Only the vertical layout should have its utility.");
    }

    /// <summary>
    /// Unit test to verify that a layout the tabs do not have is refused rather than drawn as the usual one.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownLayout_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TabsTagHelper helper = new TabsTagHelper { Layout = "diagonal" };
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(helper, new TagHelperAttribute("tabs"));
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "An unknown layout should be refused.");
    }

    #endregion Public Methods
}
