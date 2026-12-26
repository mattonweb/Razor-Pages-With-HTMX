namespace HTMX.Test.Unit.Application.Web.Pages.Components.Menu;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Menu;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="MenuTagHelper"/> class: the utilities the menu and
/// each of its items get, that a class the view wrote is kept and the attribute taken away, and that a part the menu
/// does not have is refused.
/// </summary>
[TestClass]
public sealed class MenuTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the menu gives the part its attribute names that part's own utilities, and gives the
    /// menu itself its utilities when the attribute has no value.
    /// </summary>
    /// <param name="part">
    /// The part the attribute names, or <see langword="null"/> for an attribute with no value.
    /// </param>
    /// <param name="utility">A utility that belongs to that part alone.</param>
    [TestMethod]
    [DataRow(null, "min-w-[180px]", DisplayName = "Menu, at least 180px wide")]
    [DataRow(null, "[position-area:bottom_span-left]", DisplayName = "Menu, below its button, right edges in line")]
    [DataRow(
        null,
        "[position-try-fallbacks:flip-block,flip-inline,flip-block_flip-inline]",
        DisplayName = "Menu, on another side of its button when there is no room")]
    [DataRow(
        null,
        "not-supports-[position-area:bottom]:m-auto",
        DisplayName = "Menu, in the middle of the window when it cannot be placed")]
    [DataRow(null, "[&>hr]:border-t", DisplayName = "Menu, its group line")]
    [DataRow("item", "text-fg", DisplayName = "Item")]
    [DataRow("item", "[&>svg]:text-icon", DisplayName = "Item, its icon")]
    [DataRow("item", "hover:bg-surface-hover", DisplayName = "Item, under the pointer")]
    [DataRow("item", "disabled:text-fg-disabled", DisplayName = "Item, disabled")]
    [DataRow("choice", "has-disabled:text-fg-disabled", DisplayName = "Choice, disabled with its input")]
    [DataRow("choice", "h-control", DisplayName = "Choice, as high as an item")]
    [DataRow("header", "border-b", DisplayName = "Header, a line below")]
    [DataRow("title", "text-xs", DisplayName = "Title, small")]
    [DataRow("title", "text-fg-muted", DisplayName = "Title, muted")]
    [DataRow("hint", "ml-auto", DisplayName = "Hint, at the right")]
    [DataRow("hint", "htmx:inline-flex", DisplayName = "Hint, shown where script runs")]
    [DataRow("danger", "text-danger", DisplayName = "Danger item")]
    [DataRow("danger", "[&>svg]:text-danger", DisplayName = "Danger item, its icon")]
    public void Process_PartNamed_AddsThePartsUtilities(string? part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part is null
            ? new TagHelperAttribute("menu")
            : new TagHelperAttribute("menu", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new MenuTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that an item and a danger item each keep to their own color, so that an ordinary action
    /// is never drawn in the danger color.
    /// </summary>
    /// <param name="part">The item the attribute names.</param>
    /// <param name="color">The color the item should not have.</param>
    [TestMethod]
    [DataRow("item", "text-danger", DisplayName = "Item, not in the danger color")]
    [DataRow("danger", "text-fg", DisplayName = "Danger item, not in the text color")]
    public void Process_ItemNamed_LeavesOutTheOtherItemsColor(string part, string color)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("menu", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new MenuTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(color);

        // Assert (Then)
        Assert.IsFalse(
            added,
            $"The item should not have the utility {color}.");
    }

    /// <summary>
    /// Unit test to verify that a menu with no value draws the menu itself and no item, keeps the class the view gave
    /// it, and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_DrawsTheMenuAndKeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("menu");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mt-4");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new MenuTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool menu = classes.Contains("min-w-[180px]");
        bool kept = classes.Contains("mt-4");
        bool item = classes.Contains("h-control");
        bool attributeLeft = output.Attributes.ContainsName("menu");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false, false),
            (menu, kept, item, attributeLeft),
            "The menu should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part the menu does not have is refused rather than drawn as some other part.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("menu", new HtmlString("sidebar"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new MenuTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A part the menu does not have should be refused.");
    }

    #endregion Public Methods
}
