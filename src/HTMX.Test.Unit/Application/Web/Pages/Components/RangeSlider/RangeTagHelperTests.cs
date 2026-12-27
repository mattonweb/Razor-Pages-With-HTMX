namespace HTMX.Test.Unit.Application.Web.Pages.Components.RangeSlider;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.RangeSlider;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="RangeTagHelper"/> class: the utilities the slider
/// and each of its parts get, and that a part the range slider does not have is refused.
/// </summary>
[TestClass]
public sealed class RangeTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the slider and each part get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the slider.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "accent-accent-fill", DisplayName = "The slider, in the accent color")]
    [DataRow("", "w-full", DisplayName = "The slider, the full width of its field")]
    [DataRow("row", "justify-between", DisplayName = "The label row, its label and value at either end")]
    [DataRow("value", "tabular-nums", DisplayName = "The value, in figures of equal width")]
    [DataRow("scale", "text-xs", DisplayName = "The scale, small")]
    [DataRow("", "p-0", DisplayName = "The slider, its thumb reaching the ends")]
    [DataRow("marks", "[&>span]:w-0", DisplayName = "The marks, each centered under the thumb")]
    [DataRow("pair", "relative", DisplayName = "A pair, holding two sliders over one track")]
    [DataRow("span", "[&>line]:stroke-accent-fill", DisplayName = "The line between two thumbs")]
    [DataRow("thumb", "pointer-events-none", DisplayName = "A thumb, its slider letting the pointer through")]
    [DataRow("thumb", "[&::-webkit-slider-thumb]:pointer-events-auto", DisplayName = "A thumb, taking the pointer")]
    [DataRow("thumb", "data-[raised=true]:z-1", DisplayName = "A thumb, on top when raised")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("range")
            : new TagHelperAttribute("range", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new RangeTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the range slider does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("range", new HtmlString("knob"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new RangeTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A range slider has no part named knob, so it should be refused.");
    }

    #endregion Public Methods
}
