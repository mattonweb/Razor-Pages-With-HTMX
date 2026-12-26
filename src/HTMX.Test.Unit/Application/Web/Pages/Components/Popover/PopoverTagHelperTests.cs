namespace HTMX.Test.Unit.Application.Web.Pages.Components.Popover;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Popover;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="PopoverTagHelper"/> class: the utilities the panel,
/// its parts and each side get, and that a part or a side it does not have is refused.
/// </summary>
[TestClass]
public sealed class PopoverTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the panel and each of its parts get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the panel itself.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "w-[320px]", DisplayName = "The panel, 320px wide")]
    [DataRow("", "open:flex", DisplayName = "The panel, a column once it is open")]
    [DataRow("", "shadow-popup", DisplayName = "The panel, a popup's shadow")]
    [DataRow("header", "border-b", DisplayName = "The header, a line below")]
    [DataRow("body", "overflow-y-auto", DisplayName = "The body, scrolling on its own")]
    [DataRow("footer", "justify-end", DisplayName = "The footer, its buttons at the right")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("popover-panel")
            : new TagHelperAttribute("popover-panel", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new PopoverTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the popover does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("popover-panel", new HtmlString("arrow"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new PopoverTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A popover has no arrow, so it should be refused.");
    }

    /// <summary>
    /// Unit test to verify that each side gives the popover its utilities.
    /// </summary>
    /// <param name="side">The side, or <see langword="null"/> for the default.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow(null, "[position-area:bottom_span-right]", DisplayName = "Below without a side")]
    [DataRow("below", "mt-1", DisplayName = "Below, 4px away")]
    [DataRow("above", "[position-area:top_span-right]", DisplayName = "Above")]
    [DataRow("left", "[position-area:left_span-bottom]", DisplayName = "Left")]
    [DataRow("right", "[position-area:right_span-bottom]", DisplayName = "Right")]
    [DataRow(
        "right",
        "[position-try-fallbacks:flip-inline,bottom_span-right,bottom_span-left,bottom_span-all]",
        DisplayName = "Right, or else below")]
    public void Process_ASide_AddsItsUtilities(string? side, string utility)
    {
        // Arrange (Given)
        PopoverTagHelper helper = new PopoverTagHelper { Side = side };
        TagHelperAttribute attribute = new TagHelperAttribute("popover-panel");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(helper, attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The popover should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a side the popover does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownSide_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        PopoverTagHelper helper = new PopoverTagHelper { Side = "beside" };
        TagHelperAttribute attribute = new TagHelperAttribute("popover-panel");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(helper, attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A side the popover does not have should be refused.");
    }

    #endregion Public Methods
}
