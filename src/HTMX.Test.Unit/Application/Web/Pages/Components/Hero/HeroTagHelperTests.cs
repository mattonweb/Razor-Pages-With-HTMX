namespace HTMX.Test.Unit.Application.Web.Pages.Components.Hero;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Hero;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="HeroTagHelper"/> class: the utilities the hero and
/// each of its parts get, on a wide card and a narrow one, that a class the view wrote is kept and the attribute taken
/// away, and that a part the hero does not have is refused.
/// </summary>
[TestClass]
public sealed class HeroTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the hero gives the part its attribute names that part's utilities, and gives the hero
    /// itself its utilities when the attribute has no value.
    /// </summary>
    /// <param name="part">
    /// The part the attribute names, or <see langword="null"/> for an attribute with no value.
    /// </param>
    /// <param name="utility">One of that part's utilities.</param>
    [TestMethod]
    [DataRow(null, "items-center", DisplayName = "Hero, the illustration centered on the text")]
    [DataRow(null, "gap-6", DisplayName = "Hero, the illustration 24px from the text")]
    [DataRow(null, "p-6", DisplayName = "Hero, 24px of padding")]
    [DataRow(null, "@max-card:flex-col", DisplayName = "Hero on a narrow card, the illustration above the text")]
    [DataRow(null, "@max-card:items-start", DisplayName = "Hero on a narrow card, aligned left")]
    [DataRow(null, "@max-card:gap-4", DisplayName = "Hero on a narrow card, 16px apart")]
    [DataRow(null, "@max-card:p-4", DisplayName = "Hero on a narrow card, 16px of padding")]
    [DataRow("art", "size-[180px]", DisplayName = "Illustration, 180px square")]
    [DataRow("art", "flex-none", DisplayName = "Illustration, never squeezed by the text")]
    [DataRow("art", "@max-card:size-[120px]", DisplayName = "Illustration on a narrow card, 120px square")]
    [DataRow("text", "min-w-0", DisplayName = "Text, free to wrap beside the illustration")]
    [DataRow("text", "gap-3", DisplayName = "Text, its heading, sentence and actions 12px apart")]
    [DataRow("text", "[&>p]:text-fg-muted", DisplayName = "Text, its sentence muted")]
    [DataRow("actions", "mt-2", DisplayName = "Actions, 8px further down")]
    [DataRow("actions", "gap-2", DisplayName = "Actions, 8px apart")]
    [DataRow("actions", "flex-wrap", DisplayName = "Actions, wrapping on a narrow card")]
    public void Process_PartNamed_AddsThePartsUtilities(string? part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part is null
            ? new TagHelperAttribute("hero")
            : new TagHelperAttribute("hero", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new HeroTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a hero with no value draws the hero and no part, keeps the class the view gave it, and
    /// leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_DrawsTheHeroAndKeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("hero");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "border-t");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new HeroTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool hero = classes.Contains("gap-6");
        bool kept = classes.Contains("border-t");
        bool art = classes.Contains("size-[180px]");
        bool attributeLeft = output.Attributes.ContainsName("hero");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false, false),
            (hero, kept, art, attributeLeft),
            "The hero should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part the hero does not have is refused rather than drawn as some other part.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("hero", new HtmlString("image"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new HeroTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A part the hero does not have should be refused.");
    }

    #endregion Public Methods
}
