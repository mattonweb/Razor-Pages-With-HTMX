namespace HTMX.Test.Unit.Application.Web.Pages.Components.Tooltip;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Tooltip;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="TooltipTagHelper"/> class: the utilities the
/// holder and each placement get, that the holder is marked for the script that hides a tooltip on Escape, and that a
/// part the tooltip does not have is refused.
/// </summary>
[TestClass]
public sealed class TooltipTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the holder and each placement get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the holder.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "group/tooltip", DisplayName = "The holder, the group its tooltip answers to")]
    [DataRow("", "relative", DisplayName = "The holder, which places its tooltip")]
    [DataRow("tip", "invisible", DisplayName = "A tooltip, hidden at first")]
    [DataRow("tip", "group-hover/tooltip:visible", DisplayName = "A tooltip, shown under the pointer")]
    [DataRow("tip", "group-has-[:focus-visible]/tooltip:visible", DisplayName = "A tooltip, shown for the keyboard")]
    [DataRow("tip", "group-data-[tooltip-hidden]/tooltip:invisible!", DisplayName = "A tooltip, hidden by Escape")]
    [DataRow("tip", "border-transparent", DisplayName = "A tooltip, with a border for forced colors")]
    [DataRow("tip", "bottom-full", DisplayName = "A tooltip, above its control")]
    [DataRow("tip", "before:top-full", DisplayName = "A tooltip, reaching down across the gap")]
    [DataRow("tip-left", "right-full", DisplayName = "Left of its control")]
    [DataRow("tip-left", "mr-1.5", DisplayName = "Left, 6px away")]
    [DataRow("tip-left", "before:left-full", DisplayName = "Left, reached across the gap")]
    [DataRow("tip-right", "left-full", DisplayName = "Right of its control")]
    [DataRow("tip-right", "ml-1.5", DisplayName = "Right, 6px away")]
    [DataRow("tip-right", "before:right-full", DisplayName = "Right, reached across the gap")]
    [DataRow("tip-below", "top-full", DisplayName = "A tooltip below, under its control")]
    [DataRow("tip-below", "before:bottom-full", DisplayName = "A tooltip below, reaching up across the gap")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = AttributeFor(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new TooltipTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that only the holder is marked for the script that hides a tooltip on Escape.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the holder.</param>
    /// <param name="marked">Whether it should say data-tooltip.</param>
    [TestMethod]
    [DataRow("", true, DisplayName = "The holder")]
    [DataRow("tip", false, DisplayName = "A tooltip")]
    [DataRow("tip-below", false, DisplayName = "A tooltip below")]
    public void Process_APart_MarksOnlyTheHolder(string part, bool marked)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = AttributeFor(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new TooltipTagHelper(), attribute);
        bool found = output.Attributes.ContainsName("data-tooltip");

        // Assert (Then)
        Assert.AreEqual(
            marked,
            found,
            "Only the holder should say data-tooltip.");
    }

    /// <summary>
    /// Unit test to verify that a part the tooltip does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = AttributeFor("tip-corner");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new TooltipTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A tooltip has four sides and no corners, so tip-corner should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the attribute that names a part, with no value for the holder.
    /// </summary>
    /// <param name="part">The part, or an empty name for the holder.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute AttributeFor(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("tooltip")
            : new TagHelperAttribute("tooltip", new HtmlString(part));
    }

    #endregion Private Methods
}
