namespace HTMX.Test.Unit.Application.Web.Pages.Components.TiltCard;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.TiltCard;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="TiltCardTagHelper"/> class: the utilities the
/// link, its zones and the card get, and that a part the tilt card does not have is refused.
/// </summary>
[TestClass]
public sealed class TiltCardTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each part gets its utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the link.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "grid-cols-3", DisplayName = "The link, three columns of zones")]
    [DataRow("", "[perspective:800px]", DisplayName = "The link, an 800px perspective")]
    [DataRow("", "hover:no-underline", DisplayName = "The link, never underlined")]
    [DataRow("", "[&>:not(:first-child)]:z-1", DisplayName = "The zones, above the card")]
    [DataRow("", "[&>:nth-child(10)]:[grid-area:3/3]", DisplayName = "The last zone, in the bottom right cell")]
    [DataRow("", "tilt:[&:has(>:nth-child(2):hover)]:[--tilt-x:8deg]", DisplayName = "The top left zone, top away")]
    [DataRow("", "tilt:[&:has(>:nth-child(2):hover)]:[--tilt-y:-8deg]", DisplayName = "The top left zone, left away")]
    [DataRow("", "tilt:[&:has(>:nth-child(10):hover)]:[--tilt-y:8deg]", DisplayName = "The bottom right, right away")]
    [DataRow("card", "row-end-4", DisplayName = "The card, filling every cell")]
    [DataRow("card", "duration-200", DisplayName = "The card, leaning over 0.2s")]
    [DataRow(
        "card",
        "[transform:rotateX(var(--tilt-x,0deg))_rotateY(var(--tilt-y,0deg))]",
        DisplayName = "The card, turned by the zone's angles")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new TiltCardTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the middle zone tilts the card neither way, so the card lies flat over it.
    /// </summary>
    [TestMethod]
    public void Process_TheLink_LeavesTheMiddleZoneFlat()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(string.Empty);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new TiltCardTagHelper(), attribute);
        bool tilted = ComponentRuns.ClassesOf(output)
            .Any(static name => name.Contains("nth-child(6):hover", StringComparison.Ordinal));

        // Assert (Then)
        Assert.IsFalse(
            tilted,
            "The middle zone should tilt the card neither way.");
    }

    /// <summary>
    /// Unit test to verify that a part the tilt card does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("zone");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new TiltCardTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A tilt card has no part named zone, so it should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the tilt-card attribute for a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the link.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("tilt-card")
            : new TagHelperAttribute("tilt-card", new HtmlString(part));
    }

    #endregion Private Methods
}
