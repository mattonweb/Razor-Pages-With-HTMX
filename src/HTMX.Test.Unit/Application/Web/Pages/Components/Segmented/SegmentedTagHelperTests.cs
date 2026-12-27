namespace HTMX.Test.Unit.Application.Web.Pages.Components.Segmented;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Segmented;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="SegmentedTagHelper"/> class: the utilities the
/// track, each segment and its count get, that a class the view wrote is kept and the attribute taken away, and that a
/// part the segmented control does not have is refused.
/// </summary>
[TestClass]
public sealed class SegmentedTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the segmented control gives the part its attribute names that part's own utilities,
    /// and gives the track its utilities when the attribute has no value.
    /// </summary>
    /// <param name="part">
    /// The part the attribute names, or <see langword="null"/> for an attribute with no value.
    /// </param>
    /// <param name="utility">A utility that belongs to that part alone.</param>
    [TestMethod]
    [DataRow(null, "bg-neutral-subtle", DisplayName = "Track, on a muted fill")]
    [DataRow(null, "flex-wrap", DisplayName = "Track, wrapping on a narrow space")]
    [DataRow("segment", "h-7", DisplayName = "Segment, 28px high")]
    [DataRow("segment", "grow", DisplayName = "Segment, sharing its line")]
    [DataRow("segment", "[&>svg]:size-[18px]", DisplayName = "Segment, its icon 18px")]
    [DataRow("segment", "aria-[current=page]:bg-surface", DisplayName = "Segment, current")]
    [DataRow(
        "segment",
        "forced-colors:aria-[current=page]:bg-[color:Highlight]",
        DisplayName = "Segment, current in forced colors")]
    [DataRow(
        "segment",
        "forced-colors:aria-[current=page]:forced-color-adjust-none",
        DisplayName = "Segment, current in forced colors with no plate")]
    [DataRow("count", "tabular-nums", DisplayName = "Count, in figures of equal width")]
    public void Process_PartNamed_AddsThePartsUtilities(string? part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part is null
            ? new TagHelperAttribute("segmented")
            : new TagHelperAttribute("segmented", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new SegmentedTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a segmented control with no value draws the track and no segment, keeps the class the
    /// view gave it, and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_DrawsTheTrackAndKeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("segmented");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mt-4");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new SegmentedTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool track = classes.Contains("bg-neutral-subtle");
        bool kept = classes.Contains("mt-4");
        bool segment = classes.Contains("h-7");
        bool attributeLeft = output.Attributes.ContainsName("segmented");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false, false),
            (track, kept, segment, attributeLeft),
            "The track should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part the segmented control does not have is refused rather than drawn as some other
    /// part.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("segmented", new HtmlString("sidebar"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new SegmentedTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A part the segmented control does not have should be refused.");
    }

    #endregion Public Methods
}
