namespace HTMX.Test.Unit.Application.Web.Pages.Components.Card;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Card;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="CardTagHelper"/> class: the utilities the card and
/// each of its parts get, its size, tones and designs, that a class the view wrote is kept and the attribute taken
/// away, and that a part, a size, a tone or a design the card does not have is refused.
/// </summary>
[TestClass]
public sealed class CardTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the card gives the part its attribute names that part's own utilities, and gives the
    /// card itself its utilities when the attribute has no value.
    /// </summary>
    /// <param name="part">
    /// The part the attribute names, or <see langword="null"/> for an attribute with no value.
    /// </param>
    /// <param name="utility">A utility that belongs to that part alone.</param>
    [TestMethod]
    [DataRow(null, "shadow-card", DisplayName = "Card")]
    [DataRow(null, "@container", DisplayName = "Card, a size container")]
    [DataRow(null, "[&+&]:mt-4", DisplayName = "Card, 16px below a card above it")]
    [DataRow("header", "border-b", DisplayName = "Header")]
    [DataRow("header", "[&>:is(h2,h4)]:text-base", DisplayName = "Header, its title")]
    [DataRow("header", "[&>:is(h2,h4)]:leading-tight", DisplayName = "Header, its title on a heading's leading")]
    [DataRow(null, "bg-surface", DisplayName = "Card, on the surface")]
    [DataRow("body", "p-4", DisplayName = "Body")]
    [DataRow("tabs-header", "items-end", DisplayName = "Header with tabs, which stand on its line")]
    [DataRow("tabs-header", "[&>nav]:border-b-0", DisplayName = "Header with tabs, one line under both")]
    [DataRow("footer", "border-t", DisplayName = "Footer, under a line")]
    [DataRow("footer", "flex-wrap", DisplayName = "Footer, wrapping")]
    [DataRow("picture", "object-cover", DisplayName = "Picture, cropped")]
    [DataRow("picture", "h-48", DisplayName = "Picture, 192px high")]
    [DataRow("beside", "@xl:grid-cols-[2fr_3fr]", DisplayName = "Picture beside, two fifths of a wide card")]
    [DataRow("beside", "@xl:[&>img]:min-h-full", DisplayName = "Picture beside, as high as the card")]
    public void Process_PartNamed_AddsThePartsUtilities(string? part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part is null
            ? new TagHelperAttribute("card")
            : new TagHelperAttribute("card", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new CardTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a card with no value draws the card itself, keeps the class the view gave it, and
    /// leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_DrawsTheCardAndKeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("card");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mt-4");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new CardTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool card = classes.Contains("shadow-card");
        bool kept = classes.Contains("mt-4");
        bool header = classes.Contains("border-b");
        bool attributeLeft = output.Attributes.ContainsName("card");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false, false),
            (card, kept, header, attributeLeft),
            "The card should have its own utilities and the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a card's size, tone and design add their utilities to the card's own.
    /// </summary>
    /// <param name="size">The size, or <see langword="null"/> for none.</param>
    /// <param name="tone">The tone, or <see langword="null"/> for none.</param>
    /// <param name="design">The design, or <see langword="null"/> for none.</param>
    /// <param name="utility">A utility the card should have.</param>
    [TestMethod]
    [DataRow("dense", null, null, "[&>.p-4]:p-3", DisplayName = "Dense, less padding in the body")]
    [DataRow("dense", null, null, "[&>header>:is(h2,h4)]:text-sm", DisplayName = "Dense, a smaller title")]
    [DataRow("medium", null, null, "bg-surface", DisplayName = "Medium, the default")]
    [DataRow(null, "neutral", null, "bg-surface-hover", DisplayName = "Neutral, soft")]
    [DataRow(null, "info", null, "bg-info-subtle", DisplayName = "Info, soft")]
    [DataRow(null, "success", null, "bg-success-subtle", DisplayName = "Success, soft")]
    [DataRow(null, "warning", "soft", "bg-warning-subtle", DisplayName = "Warning, soft by name")]
    [DataRow(null, "danger", null, "bg-danger-subtle", DisplayName = "Danger, soft")]
    [DataRow(null, "danger", null, "[--border:var(--danger-line)]", DisplayName = "Danger, soft, its lines")]
    [DataRow(null, "neutral", "outline", "[--border:var(--neutral)]", DisplayName = "Neutral, outline")]
    [DataRow(null, "info", "outline", "[--border:var(--info)]", DisplayName = "Info, outline")]
    [DataRow(null, "success", "outline", "[--border:var(--success)]", DisplayName = "Success, outline")]
    [DataRow(null, "warning", "outline", "[--border:var(--warning)]", DisplayName = "Warning, outline")]
    [DataRow(null, "danger", "outline", "bg-surface", DisplayName = "Danger, outline, on the surface")]
    public void Process_SizeToneOrDesign_AddsItsUtilities(string? size, string? tone, string? design, string utility)
    {
        // Arrange (Given)
        CardTagHelper card = new CardTagHelper { Size = size, Tone = tone, Design = design };

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(card, new TagHelperAttribute("card"));
        string[] classes = ComponentRuns.ClassesOf(output);

        // Assert (Then)
        Assert.AreEqual(
            (true, true),
            (classes.Contains(utility), classes.Contains("shadow-card")),
            $"The card should keep its own utilities and have {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a size, a tone or a design the card does not have is refused, as is a design with no
    /// tone to show, and any of them on a part.
    /// </summary>
    /// <param name="part">The part, or <see langword="null"/> for the card itself.</param>
    /// <param name="size">The size, or <see langword="null"/> for none.</param>
    /// <param name="tone">The tone, or <see langword="null"/> for none.</param>
    /// <param name="design">The design, or <see langword="null"/> for none.</param>
    [TestMethod]
    [DataRow(null, "roomy", null, null, DisplayName = "A size it does not have")]
    [DataRow(null, null, "purple", null, DisplayName = "A tone it does not have")]
    [DataRow(null, null, "info", "dashed", DisplayName = "A design it does not have")]
    [DataRow(null, null, null, "outline", DisplayName = "A design with no tone")]
    [DataRow("body", "dense", null, null, DisplayName = "A size on a part")]
    public void Process_UnknownLook_ThrowsInvalidOperationException(
        string? part,
        string? size,
        string? tone,
        string? design)
    {
        // Arrange (Given)
        CardTagHelper card = new CardTagHelper { Size = size, Tone = tone, Design = design };
        TagHelperAttribute attribute = part is null
            ? new TagHelperAttribute("card")
            : new TagHelperAttribute("card", new HtmlString(part));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(card, attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A look the card does not have should be refused.");
    }

    /// <summary>
    /// Unit test to verify that a part the card does not have is refused rather than drawn as some other part.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("card", new HtmlString("sidebar"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new CardTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A part the card does not have should be refused.");
    }

    #endregion Public Methods
}
