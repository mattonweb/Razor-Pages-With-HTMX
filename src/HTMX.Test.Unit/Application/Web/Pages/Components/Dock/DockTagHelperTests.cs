namespace HTMX.Test.Unit.Application.Web.Pages.Components.Dock;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Dock;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="DockTagHelper"/> class: the utilities the bar and
/// each link get, and that a part the dock does not have is refused.
/// </summary>
[TestClass]
public sealed class DockTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each part gets its utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the bar.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "auto-cols-fr", DisplayName = "The bar, its links sharing its width equally")]
    [DataRow("", "border-t", DisplayName = "The bar, under a line")]
    [DataRow("link", "min-h-14", DisplayName = "A link, 56px high at least")]
    [DataRow("link", "flex-col", DisplayName = "A link, its icon over its label")]
    [DataRow("link", "[&>span]:truncate", DisplayName = "A link, its label cut short on one line")]
    [DataRow("link", "aria-[current=page]:border-accent", DisplayName = "The current link, an accent bar")]
    [DataRow("link", "aria-[current=page]:font-semibold", DisplayName = "The current link, a semibold label")]
    [DataRow(
        "link",
        "forced-colors:aria-[current=page]:border-[color:Highlight]",
        DisplayName = "The current link in forced colors, a highlight bar")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new DockTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the dock does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("icon");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new DockTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A dock has no part named icon, so it should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the dock attribute for a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the bar.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("dock")
            : new TagHelperAttribute("dock", new HtmlString(part));
    }

    #endregion Private Methods
}
