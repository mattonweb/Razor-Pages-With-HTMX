namespace HTMX.Test.Unit.Application.Web.Pages.Components.OptionCards;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.OptionCards;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="OptionCardsTagHelper"/> class: the utilities each
/// value of its attribute gives, and that a value it does not have is refused.
/// </summary>
[TestClass]
public sealed class OptionCardsTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each value of the attribute gives the element its utilities.
    /// </summary>
    /// <param name="value">The attribute's value, or an empty string for none.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "gap-3", DisplayName = "The cards, 12px apart")]
    [DataRow("card", "rounded-lg", DisplayName = "A card, rounded")]
    [DataRow("card", "has-checked:bg-accent-subtle", DisplayName = "A card, the accent's fill when chosen")]
    [DataRow("card", "has-checked:border-accent", DisplayName = "A card, the accent's border when chosen")]
    [DataRow(
        "card",
        "forced-colors:has-checked:border-[color:Highlight]",
        DisplayName = "A chosen card in forced colors")]
    [DataRow("card", "[&>label]:after:inset-0", DisplayName = "A card, all of it the click target")]
    [DataRow("card", "has-focus-visible:outline-2", DisplayName = "A card, the ring round it")]
    [DataRow("card", "*:focus-visible:outline-none", DisplayName = "A card, no ring round its control")]
    [DataRow("card", "has-disabled:bg-neutral-subtle", DisplayName = "A card that cannot be chosen")]
    public void Process_AValue_AddsItsUtilities(string value, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = value.Length == 0
            ? new TagHelperAttribute("option-cards")
            : new TagHelperAttribute("option-cards", new HtmlString(value));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new OptionCardsTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a value the attribute does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownValue_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("option-cards", new HtmlString("icon"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new OptionCardsTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "An icon is not a part of its own, so icon should be refused.");
    }

    #endregion Public Methods
}
