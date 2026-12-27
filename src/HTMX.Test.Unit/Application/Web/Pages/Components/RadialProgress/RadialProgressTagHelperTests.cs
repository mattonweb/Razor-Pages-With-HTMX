namespace HTMX.Test.Unit.Application.Web.Pages.Components.RadialProgress;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.RadialProgress;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="RadialProgressTagHelper"/> class: the utilities
/// each size gets, the progressbar role and its range, the ring drawn as far as the percentage and in its tone, how a
/// percentage is worked out, and that a size or a tone it does not have, or no percentage, is refused.
/// </summary>
[TestClass]
public sealed class RadialProgressTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each kind gets its utilities.
    /// </summary>
    /// <param name="kind">The kind, as the view names it, or an empty name for one 80px across.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "size-20", DisplayName = "80px across")]
    [DataRow("", "text-base", DisplayName = "Its figure, at the base size")]
    [DataRow("", "tabular-nums", DisplayName = "Its figure, in figures of equal width")]
    [DataRow("", "isolate", DisplayName = "Its ring, kept behind its figure")]
    [DataRow("small", "size-12", DisplayName = "Small, 48px across")]
    [DataRow("small", "text-xs", DisplayName = "Small, its figure smaller")]
    [DataRow("large", "size-32", DisplayName = "Large, 128px across")]
    [DataRow("large", "text-2xl", DisplayName = "Large, its figure larger")]
    public void Process_AKind_AddsItsUtilities(string kind, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(kind);

        // Act (When)
        TagHelperOutput output = Process(attribute, 40);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The kind should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a radial progress is a progressbar from 0 to 100, at the percentage the view gave.
    /// </summary>
    [TestMethod]
    public void Process_APercentage_IsAProgressbarFrom0To100()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(string.Empty);

        // Act (When)
        TagHelperOutput output = Process(attribute, 40);
        string?[] values = [.. new[] { "role", "aria-valuemin", "aria-valuemax", "aria-valuenow" }
            .Select(name => output.Attributes[name]?.Value?.ToString())];

        // Assert (Then)
        CollectionAssert.AreEqual(
            new[] { "progressbar", "0", "100", "40" },
            values,
            "A radial progress should be a progressbar from 0 to 100 at its percentage.");
    }

    /// <summary>
    /// Unit test to verify that the ring is drawn as far as the percentage, however Razor kept the value.
    /// </summary>
    /// <param name="form">How the value is given: text, a number or HTML.</param>
    [TestMethod]
    [DataRow("text", DisplayName = "Given as text")]
    [DataRow("number", DisplayName = "Given as a number")]
    [DataRow("html", DisplayName = "Given as HTML")]
    public void Process_APercentage_DrawsTheRingToIt(string form)
    {
        // Arrange (Given)
        object value = form switch
        {
            "text" => "40",
            "number" => 40,
            _ => new HtmlString("40"),
        };

        // Act (When)
        TagHelperOutput output = Process(Attribute(string.Empty), value);
        string ring = output.PreContent.GetContent();
        bool svg = ring.StartsWith("<svg", StringComparison.Ordinal);
        bool hidden = ring.Contains("aria-hidden=\"true\"", StringComparison.Ordinal);
        bool drawn = ring.Contains("stroke-dasharray=\"40 100\"", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (true, true, true),
            (svg, hidden, drawn),
            "The ring should be an SVG hidden from assistive technology, its part done 40 of 100 long.");
    }

    /// <summary>
    /// Unit test to verify that a percentage outside 0 to 100 is kept within it, and that at 0 nothing of the part
    /// done is drawn, not even its rounded ends.
    /// </summary>
    /// <param name="given">The percentage the view gave.</param>
    /// <param name="kept">The percentage the element should say.</param>
    /// <param name="drawn">Whether the part done should be drawn.</param>
    [TestMethod]
    [DataRow(140, "100", true, DisplayName = "Above 100, full")]
    [DataRow(0, "0", false, DisplayName = "At 0, nothing done drawn")]
    [DataRow(-5, "0", false, DisplayName = "Below 0, as 0")]
    public void Process_APercentageAtOrPastAnEnd_KeepsItWithin(int given, string kept, bool drawn)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(string.Empty);

        // Act (When)
        TagHelperOutput output = Process(attribute, given);
        string? said = output.Attributes["aria-valuenow"]?.Value?.ToString();
        bool dashed = output.PreContent.GetContent().Contains("stroke-dasharray", StringComparison.Ordinal);

        // Assert (Then)
        Assert.AreEqual(
            (kept, drawn),
            (said, dashed),
            "The percentage should be kept within 0 to 100, and nothing done drawn at 0.");
    }

    /// <summary>
    /// Unit test to verify that a radial progress with no whole number in aria-valuenow is refused rather than drawn.
    /// </summary>
    /// <param name="value">The value given, or <see langword="null"/> for none.</param>
    [TestMethod]
    [DataRow(null, DisplayName = "No value")]
    [DataRow("forty", DisplayName = "Not a number")]
    public void Process_NoPercentage_ThrowsInvalidOperationException(string? value)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(string.Empty);
        TagHelperAttribute[] others = value is null ? [] : [new TagHelperAttribute("aria-valuenow", value)];
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new RadialProgressTagHelper(), attribute, others);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A radial progress with no percentage should be refused.");
    }

    /// <summary>
    /// Unit test to verify that a kind the radial progress does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownKind_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("huge");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            Process(attribute, 40);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A radial progress's size is small, large or none, so huge should be refused.");
    }

    /// <summary>
    /// Unit test to verify that the part done is drawn in its tone alone, over a track that has none.
    /// </summary>
    /// <param name="tone">The tone, as the view names it, or <see langword="null"/> for none.</param>
    /// <param name="utility">The utility that colors the part done.</param>
    [TestMethod]
    [DataRow(null, "stroke-accent", DisplayName = "No tone, the accent")]
    [DataRow("success", "stroke-success", DisplayName = "Success")]
    [DataRow("warning", "stroke-warning", DisplayName = "Warning")]
    [DataRow("danger", "stroke-danger", DisplayName = "Danger")]
    public void Process_ATone_ColorsThePartDone(string? tone, string utility)
    {
        // Arrange (Given)
        RadialProgressTagHelper helper = new RadialProgressTagHelper { Tone = tone };
        TagHelperAttribute value = new TagHelperAttribute("aria-valuenow", 40);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(helper, Attribute(string.Empty), value);
        string[] circles = output.PreContent.GetContent().Split("<circle class=\"");
        string track = circles[1].Split(' ')[0];
        string done = circles[2].Split(' ')[0];

        // Assert (Then)
        Assert.AreEqual(
            ("stroke-neutral-line", utility),
            (track, done),
            "The part done should be drawn in its tone, and the track stay neutral.");
    }

    /// <summary>
    /// Unit test to verify that a tone the radial progress does not have is refused rather than drawn, at 0 too, where
    /// nothing of the part done shows.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownTone_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(string.Empty);
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(
                new RadialProgressTagHelper { Tone = "info" },
                attribute,
                new TagHelperAttribute("aria-valuenow", 0));
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A radial progress's tone is success, warning or danger, so info should be refused.");
    }

    /// <summary>
    /// Unit test to verify that a percentage is a whole number rounded down, kept within 0 to 100.
    /// </summary>
    /// <param name="done">How many are done.</param>
    /// <param name="total">How many there are.</param>
    /// <param name="percent">The percentage it should be.</param>
    [TestMethod]
    [DataRow(2, 5, 40, DisplayName = "Two of five")]
    [DataRow(1, 3, 33, DisplayName = "One of three, rounded down")]
    [DataRow(2, 3, 66, DisplayName = "Two of three, not 100 until all")]
    [DataRow(5, 5, 100, DisplayName = "All of them")]
    [DataRow(7, 5, 100, DisplayName = "More than all, as all")]
    [DataRow(-1, 5, 0, DisplayName = "Fewer than none, as none")]
    [DataRow(3, 0, 0, DisplayName = "Of nothing, none")]
    public void PercentOf_DoneOfTotal_WorksItOut(int done, int total, int percent)
    {
        // Arrange (Given)
        int counted = done;

        // Act (When)
        int worked = RadialProgressTagHelper.PercentOf(counted, total);

        // Assert (Then)
        Assert.AreEqual(
            percent,
            worked,
            "The percentage should be a whole number, rounded down, from 0 to 100.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the radial progress attribute for a kind.
    /// </summary>
    /// <param name="kind">The kind, or an empty name for one 80px across.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string kind)
    {
        return kind.Length == 0
            ? new TagHelperAttribute("radial-progress")
            : new TagHelperAttribute("radial-progress", new HtmlString(kind));
    }

    /// <summary>
    /// Runs the tag helper on an element with a percentage in aria-valuenow.
    /// </summary>
    /// <param name="attribute">The radial progress attribute.</param>
    /// <param name="value">The percentage, as Razor might keep it.</param>
    /// <returns>The element as it will be written.</returns>
    private static TagHelperOutput Process(TagHelperAttribute attribute, object value)
    {
        return ComponentRuns.Process(
            new RadialProgressTagHelper(),
            attribute,
            new TagHelperAttribute("aria-valuenow", value));
    }

    #endregion Private Methods
}
