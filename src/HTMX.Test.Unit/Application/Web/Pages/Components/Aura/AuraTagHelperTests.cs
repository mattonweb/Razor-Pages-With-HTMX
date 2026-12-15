namespace HTMX.Test.Unit.Application.Web.Pages.Components.Aura;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Aura;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="AuraTagHelper"/> class: the utilities an aura
/// around a card and one around a button get, that its light turns only when the user asks for it, and that a variant
/// the aura does not have is refused.
/// </summary>
[TestClass]
public sealed class AuraTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each variant gets its utilities.
    /// </summary>
    /// <param name="variant">The variant, as the view names it, or an empty name for an aura around a card.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "grid", DisplayName = "Around a card, the card filling the holder")]
    [DataRow("", "rounded-[calc(var(--radius-lg)+2px)]", DisplayName = "Around a card, 2px rounder than the card")]
    [DataRow("", "p-0.5", DisplayName = "Around a card, a 2px ring")]
    [DataRow(
        "",
        "[background-image:conic-gradient(from_var(--aura-angle),transparent_225deg,var(--accent))]",
        DisplayName = "Around a card, a light in the accent color")]
    [DataRow("", "forced-colors:[background-image:none]", DisplayName = "Around a card, no ring in forced colors")]
    [DataRow("control", "inline-grid", DisplayName = "Around a button, in the line of text")]
    [DataRow("control", "rounded-[calc(var(--radius-sm)+2px)]", DisplayName = "Around a button, 2px rounder")]
    [DataRow("control", "p-0.5", DisplayName = "Around a button, a 2px ring")]
    public void Process_AVariant_AddsItsUtilities(string variant, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(variant);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new AuraTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The variant should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the light turns only under the pointer or with the keyboard in the aura, and then only
    /// when the user has not asked for reduced motion, for both variants.
    /// </summary>
    /// <param name="variant">The variant, or an empty name for an aura around a card.</param>
    [TestMethod]
    [DataRow("", DisplayName = "Around a card")]
    [DataRow("control", DisplayName = "Around a button")]
    public void Process_AVariant_TurnsOnlyWhenTheUserIsThere(string variant)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(variant);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new AuraTagHelper(), attribute);
        string turns = string.Join(
            ",",
            ComponentRuns.ClassesOf(output).Where(static name => name.EndsWith("animate-aura", StringComparison.Ordinal)));

        // Assert (Then)
        Assert.AreEqual(
            "motion-safe:hover:animate-aura,motion-safe:[&:has(:focus-visible)]:animate-aura",
            turns,
            "The light should turn only under the pointer or the keyboard, and never under reduced motion.");
    }

    /// <summary>
    /// Unit test to verify that a variant the aura does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownVariant_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("glow");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new AuraTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "An aura has no variant named glow, so it should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the aura attribute for a variant.
    /// </summary>
    /// <param name="variant">The variant, or an empty name for an aura around a card.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string variant)
    {
        return variant.Length == 0
            ? new TagHelperAttribute("aura")
            : new TagHelperAttribute("aura", new HtmlString(variant));
    }

    #endregion Private Methods
}
