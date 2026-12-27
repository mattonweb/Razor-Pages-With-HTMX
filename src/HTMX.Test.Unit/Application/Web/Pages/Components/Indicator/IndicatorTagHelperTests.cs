namespace HTMX.Test.Unit.Application.Web.Pages.Components.Indicator;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Indicator;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndicatorTagHelper"/> class: the utilities the
/// holder, the badge, the word and the dot get, those of each corner and tone, that all but the holder are hidden from
/// assistive technology, and that a part, a corner or a tone the indicator does not have is refused.
/// </summary>
[TestClass]
public sealed class IndicatorTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the holder and each part get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the holder.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "relative", DisplayName = "The holder, for the badge to sit on")]
    [DataRow("", "[--mark-inset:2px]", DisplayName = "The holder, a mark 2px inside its corner")]
    [DataRow("round", "[--mark-inset:14.6%]", DisplayName = "A round holder, a mark on its circle's edge")]
    [DataRow("badge", "absolute", DisplayName = "The badge, over the holder")]
    [DataRow("badge", "-translate-y-1/2", DisplayName = "The badge, centered on the corner")]
    [DataRow("badge", "min-w-5", DisplayName = "The badge, at least 20px wide")]
    [DataRow("badge", "bg-accent-fill", DisplayName = "The badge, in the accent color")]
    [DataRow("badge", "border-surface", DisplayName = "The badge, parted by the surface's color")]
    [DataRow("dot", "size-2.5", DisplayName = "The dot, 10px")]
    [DataRow("badge", "top-(--mark-inset)", DisplayName = "The badge, at the top")]
    [DataRow("badge", "right-(--mark-inset)", DisplayName = "The badge, at the right")]
    [DataRow("word", "px-2", DisplayName = "The word, with room at its sides")]
    [DataRow("word", "bg-accent-fill", DisplayName = "The word, in the accent color")]
    [DataRow("dot", "bg-danger", DisplayName = "The dot, in the danger color")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new IndicatorTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that each corner pins the mark there, centered on it, and to no other corner.
    /// </summary>
    /// <param name="corner">The corner, as the view names it.</param>
    /// <param name="sides">The sides the mark is placed from.</param>
    /// <param name="shift">The utilities that center it there, in order.</param>
    [TestMethod]
    [DataRow(null, "top,right", "translate-x-1/2 -translate-y-1/2", DisplayName = "No corner, the top right")]
    [DataRow("top-right", "top,right", "translate-x-1/2 -translate-y-1/2", DisplayName = "The top right")]
    [DataRow("top-left", "top,left", "-translate-x-1/2 -translate-y-1/2", DisplayName = "The top left")]
    [DataRow("bottom-right", "bottom,right", "translate-x-1/2 translate-y-1/2", DisplayName = "The bottom right")]
    [DataRow("bottom-left", "bottom,left", "-translate-x-1/2 translate-y-1/2", DisplayName = "The bottom left")]
    public void Process_ACorner_PinsTheMarkThere(string? corner, string sides, string shift)
    {
        // Arrange (Given)
        IndicatorTagHelper helper = new IndicatorTagHelper { Corner = corner };

        // Act (When)
        string[] classes = ComponentRuns.ClassesOf(ComponentRuns.Process(helper, Attribute("dot")));
        string placed = string.Join(
            ",",
            classes.Where(static name => name.EndsWith("-(--mark-inset)", StringComparison.Ordinal))
                .Select(static name => name.Split('-')[0]));
        string shifted = string.Join(
            " ",
            classes.Where(static name => name.Contains("translate-", StringComparison.Ordinal)));

        // Assert (Then)
        Assert.AreEqual(
            (sides, shift),
            (placed, shifted),
            "The mark should be placed at its corner alone, centered just inside it.");
    }

    /// <summary>
    /// Unit test to verify that each tone gives a badge and a word its strong fill, with the text that goes on it, and
    /// a dot its text color.
    /// </summary>
    /// <param name="part">The part, as the view names it.</param>
    /// <param name="tone">The tone, as the view names it.</param>
    /// <param name="utilities">The utilities of the tone, in order.</param>
    [TestMethod]
    [DataRow("badge", "accent", "bg-accent-fill text-on-accent", DisplayName = "A badge, accent")]
    [DataRow("badge", "danger", "bg-danger-fill text-on-accent", DisplayName = "A badge, danger")]
    [DataRow("badge", "success", "bg-success-fill text-on-accent", DisplayName = "A badge, success")]
    [DataRow("badge", "warning", "bg-warning-fill text-on-warning", DisplayName = "A badge, warning, its text dark")]
    [DataRow("badge", "info", "bg-info-fill text-on-accent", DisplayName = "A badge, info")]
    [DataRow("word", "neutral", "bg-neutral-fill text-on-accent", DisplayName = "A word, neutral")]
    [DataRow("dot", "accent", "bg-accent", DisplayName = "A dot, accent")]
    [DataRow("dot", "danger", "bg-danger", DisplayName = "A dot, danger")]
    [DataRow("dot", "success", "bg-success", DisplayName = "A dot, success")]
    [DataRow("dot", "warning", "bg-warning", DisplayName = "A dot, warning")]
    [DataRow("dot", "info", "bg-info", DisplayName = "A dot, info")]
    [DataRow("dot", "neutral", "bg-neutral", DisplayName = "A dot, neutral")]
    public void Process_ATone_ColorsTheMark(string part, string tone, string utilities)
    {
        // Arrange (Given)
        IndicatorTagHelper helper = new IndicatorTagHelper { Tone = tone };

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(helper, Attribute(part));
        string colors = string.Join(
            " ",
            ComponentRuns.ClassesOf(output)
                .Where(static name => name.StartsWith("bg-", StringComparison.Ordinal)
                    || name.StartsWith("text-on-", StringComparison.Ordinal)));

        // Assert (Then)
        Assert.AreEqual(
            utilities,
            colors,
            "The mark should have the colors of its tone alone.");
    }

    /// <summary>
    /// Unit test to verify that the badge, the word and the dot are hidden from assistive technology, and the holder is
    /// not.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the holder.</param>
    /// <param name="hidden">Whether it should be hidden.</param>
    [TestMethod]
    [DataRow("", false, DisplayName = "The holder, read")]
    [DataRow("round", false, DisplayName = "A round holder, read")]
    [DataRow("badge", true, DisplayName = "The badge, hidden")]
    [DataRow("word", true, DisplayName = "The word, hidden")]
    [DataRow("dot", true, DisplayName = "The dot, hidden")]
    public void Process_APart_IsHiddenOnlyWhenItIsTheMark(string part, bool hidden)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new IndicatorTagHelper(), attribute);
        bool said = output.Attributes.TryGetAttribute("aria-hidden", out TagHelperAttribute? value)
            && value.Value?.ToString() == "true";

        // Assert (Then)
        Assert.AreEqual(
            hidden,
            said,
            "All but the holder should be hidden from assistive technology.");
    }

    /// <summary>
    /// Unit test to verify that a part the indicator does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("ring");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new IndicatorTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "An indicator's parts are badge, word and dot, so ring should be refused.");
    }

    /// <summary>
    /// Unit test to verify that a corner or a tone the indicator does not have is refused rather than drawn, and so is
    /// either on the holder, which has none.
    /// </summary>
    /// <param name="part">The part, or an empty name for the holder.</param>
    /// <param name="corner">The corner the view names, or <see langword="null"/> for none.</param>
    /// <param name="tone">The tone the view names, or <see langword="null"/> for none.</param>
    [TestMethod]
    [DataRow("badge", "middle", null, DisplayName = "A corner it does not have")]
    [DataRow("badge", null, "brand", DisplayName = "A badge's tone it does not have")]
    [DataRow("dot", null, "brand", DisplayName = "A dot's tone it does not have")]
    [DataRow("", "top-left", null, DisplayName = "A corner on the holder")]
    [DataRow("", null, "danger", DisplayName = "A tone on the holder")]
    [DataRow("round", null, "danger", DisplayName = "A tone on a round holder")]
    public void Process_AnOptionItDoesNotHave_ThrowsInvalidOperationException(string part, string? corner, string? tone)
    {
        // Arrange (Given)
        IndicatorTagHelper helper = new IndicatorTagHelper { Corner = corner, Tone = tone };
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(helper, Attribute(part));
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "An indicator should refuse a corner or a tone it does not have, and either on its holder.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the indicator attribute for a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the holder.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("indicator")
            : new TagHelperAttribute("indicator", new HtmlString(part));
    }

    #endregion Private Methods
}
