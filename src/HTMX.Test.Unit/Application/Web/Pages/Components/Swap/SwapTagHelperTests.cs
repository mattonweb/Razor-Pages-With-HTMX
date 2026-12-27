namespace HTMX.Test.Unit.Application.Web.Pages.Components.Swap;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Swap;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="SwapTagHelper"/> class: the utilities the button
/// and its two icons get, and that a part the swap does not have is refused.
/// </summary>
[TestClass]
public sealed class SwapTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the button and each icon get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the button.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "relative", DisplayName = "The button, holding the on icon over the off icon")]
    [DataRow("off", "in-aria-pressed:opacity-0", DisplayName = "The off icon, gone while pressed")]
    [DataRow("off", "in-aria-pressed:rotate-90", DisplayName = "The off icon, turning away")]
    [DataRow("on", "absolute", DisplayName = "The on icon, over the off icon")]
    [DataRow("on", "in-aria-pressed:opacity-100", DisplayName = "The on icon, shown while pressed")]
    [DataRow("on", "-rotate-90", DisplayName = "The on icon, turning in from a quarter turn back")]
    [DataRow("on", "fill-current!", DisplayName = "The on icon, filled")]
    [DataRow("on", "text-warning", DisplayName = "The on icon, in the warning color")]
    [DataRow("on", "duration-150", DisplayName = "The on icon, turning in 0.15s")]
    [DataRow("off", "motion-reduce:transition-none", DisplayName = "The off icon, at once with reduced motion")]
    [DataRow("on", "motion-reduce:transition-none", DisplayName = "The on icon, at once with reduced motion")]
    [DataRow("words", "inline-grid", DisplayName = "The words, sharing a cell")]
    [DataRow("word-off", "in-data-[swap=on]:invisible", DisplayName = "The first word, hidden while on")]
    [DataRow("word-on", "in-data-[swap=off]:invisible", DisplayName = "The second word, hidden while off")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("swap")
            : new TagHelperAttribute("swap", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new SwapTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the words say in <c>data-swap</c> whether they are on, which shows one of them.
    /// </summary>
    /// <param name="on">Whether they are on.</param>
    /// <param name="expected">What they should say.</param>
    [TestMethod]
    [DataRow(false, "off", DisplayName = "Off")]
    [DataRow(true, "on", DisplayName = "On")]
    public void Process_TheWords_SayWhetherTheyAreOn(bool on, string expected)
    {
        // Arrange (Given)
        SwapTagHelper helper = new SwapTagHelper { On = on };

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(helper, new TagHelperAttribute("swap", new HtmlString("words")));

        // Assert (Then)
        Assert.AreEqual(
            expected,
            output.Attributes["data-swap"].Value,
            "The words should say whether they are on.");
    }

    /// <summary>
    /// Unit test to verify that a part the swap does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("swap", new HtmlString("flip"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new SwapTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A swap's parts are off and on, so flip should be refused.");
    }

    #endregion Public Methods
}
