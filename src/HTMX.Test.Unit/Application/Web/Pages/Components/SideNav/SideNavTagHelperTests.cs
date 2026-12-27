namespace HTMX.Test.Unit.Application.Web.Pages.Components.SideNav;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.SideNav;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="SideNavTagHelper"/> class: the utilities the
/// nav and each of its parts get, and that a part the side nav does not have is refused.
/// </summary>
[TestClass]
public sealed class SideNavTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the nav and each of its parts get their utilities.
    /// </summary>
    /// <param name="part">The part, as the layout names it, or an empty name for the nav itself.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "border-r", DisplayName = "The nav, its right border")]
    [DataRow("", "py-2", DisplayName = "The nav, 8px above and below")]
    [DataRow("", "gap-0.5", DisplayName = "The nav, its links 2px apart")]
    [DataRow("link", "h-10", DisplayName = "A link, 40px high")]
    [DataRow("link", "px-[14px]", DisplayName = "A link, its icon centered in the rail")]
    [DataRow("link", "whitespace-nowrap", DisplayName = "A link, its label never wrapping")]
    [DataRow("link", "[&>svg]:text-icon", DisplayName = "A link, its icon in the icon color")]
    [DataRow("link", "aria-[current=page]:text-accent", DisplayName = "The current link, in the accent")]
    [DataRow(
        "link",
        "aria-[current=page]:[&>svg]:text-accent",
        DisplayName = "The current link, its icon in the accent")]
    [DataRow(
        "link",
        "aria-[current=page]:shadow-[inset_3px_0_0_var(--accent)]",
        DisplayName = "The current link, its bar")]
    [DataRow(
        "link",
        "forced-colors:aria-[current=page]:bg-[color:Highlight]",
        DisplayName = "The current link, the highlight in forced colors")]
    [DataRow("label", "rail:sr-only", DisplayName = "A label, off the screen in the rail")]
    [DataRow("group", "uppercase", DisplayName = "A group label, in capitals")]
    [DataRow("group", "tracking-[0.04em]", DisplayName = "A group label, spaced")]
    [DataRow("group", "rail:sr-only", DisplayName = "A group label, off the screen in the rail")]
    [DataRow("count", "ml-auto", DisplayName = "A count, at the link's right end")]
    [DataRow("count", "rail:sr-only", DisplayName = "A count, off the screen in the rail")]
    [DataRow("branch", "rail:hidden", DisplayName = "A branch, not in the rail")]
    [DataRow(
        "branch",
        "[&[open]>summary>svg:last-child]:rotate-90",
        DisplayName = "A branch, its chevron down while open")]
    [DataRow("sub-link", "h-9", DisplayName = "A branch's link, 36px high")]
    [DataRow("sub-link", "pl-[46px]", DisplayName = "A branch's link, in line with its label")]
    [DataRow("rail-link", "rail:flex", DisplayName = "A branch's link for the rail, shown there")]
    [DataRow("rail-link", "hidden", DisplayName = "A branch's link for the rail, hidden elsewhere")]
    [DataRow("foot", "mt-auto", DisplayName = "The foot, pinned to the bottom")]
    [DataRow("foot", "border-t", DisplayName = "The foot, its top border")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("side-nav")
            : new TagHelperAttribute("side-nav", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new SideNavTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the side nav does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("side-nav", new HtmlString("footer"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new SideNavTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "The side nav has no footer part, its foot being foot, so footer should be refused.");
    }

    #endregion Public Methods
}
