namespace HTMX.Test.Unit.Application.Web.Pages.Components.Megamenu;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Megamenu;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="MegamenuTagHelper"/> class: the utilities the bar,
/// its buttons, their panels and the links in them get, and that a part the megamenu does not have is refused.
/// </summary>
[TestClass]
public sealed class MegamenuTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each part gets its utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the bar.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "flex-wrap", DisplayName = "The bar, wrapping its buttons")]
    [DataRow("", "[anchor-name:--megamenu]", DisplayName = "The bar, the panels' anchor")]
    [DataRow("", "[anchor-scope:--megamenu]", DisplayName = "The bar, its anchor its own panels' alone")]
    [DataRow("end", "ml-auto", DisplayName = "The end, at the bar's right")]
    [DataRow("button", "h-control", DisplayName = "A button, a control's height")]
    [DataRow("button", "[&:has(+:popover-open)]:border-accent", DisplayName = "A button, its line while open")]
    [DataRow("button", "[&:has(+:popover-open)>svg]:rotate-180", DisplayName = "A button, its chevron turned")]
    [DataRow("button", "motion-reduce:[&>svg]:transition-none", DisplayName = "A button, still under reduced motion")]
    [DataRow(
        "button",
        "forced-colors:[&:has(+:popover-open)]:border-[color:Highlight]",
        DisplayName = "A button, its line in Highlight in forced colors")]
    [DataRow("panel", "[position-anchor:--megamenu]", DisplayName = "A panel, placed by the bar")]
    [DataRow("panel", "[position-area:bottom]", DisplayName = "A panel, below the bar")]
    [DataRow("panel", "w-[anchor-size(width)]", DisplayName = "A panel, as wide as the bar")]
    [DataRow("panel", "overflow-y-auto", DisplayName = "A panel, scrolling when tall")]
    [DataRow(
        "panel",
        "not-supports-[position-area:bottom]:m-auto",
        DisplayName = "A panel, in the middle where it cannot be placed")]
    [DataRow(
        "links",
        "grid-cols-[repeat(auto-fill,minmax(12rem,1fr))]",
        DisplayName = "The links, in 192px columns")]
    [DataRow("link", "hover:no-underline", DisplayName = "A link, never underlined")]
    [DataRow("link", "aria-[current=page]:bg-accent-subtle", DisplayName = "A link, the page the user is on")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new MegamenuTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the megamenu does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("item");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new MegamenuTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A megamenu has no part named item, so it should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the megamenu attribute for a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the bar.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("megamenu")
            : new TagHelperAttribute("megamenu", new HtmlString(part));
    }

    #endregion Private Methods
}
