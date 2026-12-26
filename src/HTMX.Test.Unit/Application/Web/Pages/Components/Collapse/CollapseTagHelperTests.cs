namespace HTMX.Test.Unit.Application.Web.Pages.Components.Collapse;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Collapse;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="CollapseTagHelper"/> class: the utilities the
/// collapse gets, which reach its summary and chevron, those of its body, that a class the view wrote is kept and the
/// attribute taken away, and that a part the collapse does not have is refused.
/// </summary>
[TestClass]
public sealed class CollapseTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the collapse, the element with no part named, gets the utilities that draw its frame,
    /// its summary and its chevron.
    /// </summary>
    /// <param name="utility">One of the collapse's utilities.</param>
    [TestMethod]
    [DataRow("rounded-lg", DisplayName = "The frame, its corners rounded")]
    [DataRow("border-line", DisplayName = "The frame, its line")]
    [DataRow("[:where(&)+&]:mt-2", DisplayName = "A collapse after another, 8px below it, weighing nothing")]
    [DataRow("[&>summary]:list-none", DisplayName = "The summary, with no marker")]
    [DataRow("[&>summary::-webkit-details-marker]:hidden", DisplayName = "The summary, with no older marker")]
    [DataRow("[&>summary]:font-semibold", DisplayName = "The summary, semibold")]
    [DataRow("[&>summary]:gap-2", DisplayName = "The summary, its chevron 8px before the title")]
    [DataRow("[&>summary]:px-4", DisplayName = "The summary, 16px at the sides")]
    [DataRow("[&>summary]:py-3", DisplayName = "The summary, 12px above and below")]
    [DataRow("[&>summary:hover]:bg-surface-hover", DisplayName = "The summary, filled under the pointer")]
    [DataRow("[&[open]>summary]:rounded-b-none", DisplayName = "The open summary, square at the bottom")]
    [DataRow("[&>summary>svg]:text-icon", DisplayName = "The chevron, in the icons' color")]
    [DataRow("[&>summary>svg:first-child]:duration-150", DisplayName = "The chevron, turning in 0.15s")]
    [DataRow("[&[open]>summary>svg:first-child]:rotate-90", DisplayName = "The chevron, a quarter turn when open")]
    public void Process_NoValue_AddsTheCollapsesUtilities(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("collapse");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new CollapseTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The collapse should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a chevron at the end stands at the right and is the icon that turns, that the body
    /// moves to where the title then starts, and that the summary's first icon no longer turns.
    /// </summary>
    [TestMethod]
    public void Process_ChevronAtTheEnd_TurnsTheLastIcon()
    {
        // Arrange (Given)
        CollapseTagHelper collapse = new CollapseTagHelper { Chevron = "end" };

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(collapse, new TagHelperAttribute("collapse"));
        string[] classes = ComponentRuns.ClassesOf(output);
        bool atTheEnd = classes.Contains("[&>summary>svg:last-child]:ml-auto");
        bool lastTurns = classes.Contains("[&[open]>summary>svg:last-child]:rotate-90");
        bool firstTurns = classes.Contains("[&[open]>summary>svg:first-child]:rotate-90");
        bool body = classes.Contains("[&:has(>summary>svg:only-child)>.pl-10]:pl-4");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false, true),
            (atTheEnd, lastTurns, firstTurns, body),
            "Only the last icon should turn, at the right, with the body under the title.");
    }

    /// <summary>
    /// Unit test to verify that the rest of a text is drawn with no frame, its summary a link that says one thing while
    /// closed and another once open.
    /// </summary>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("[&>summary]:text-accent", DisplayName = "The summary, drawn as a link")]
    [DataRow("[&>summary]:list-none", DisplayName = "The summary, with no marker")]
    [DataRow("[&:not([open])>summary>span:last-child]:hidden", DisplayName = "Read less, hidden while closed")]
    [DataRow("[&[open]>summary>span:first-child]:hidden", DisplayName = "Read more, hidden once open")]
    public void Process_More_DrawsTheRestOfAText(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("collapse", new HtmlString("more"));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new CollapseTagHelper(), attribute);
        string[] classes = ComponentRuns.ClassesOf(output);

        // Assert (Then)
        Assert.AreEqual(
            (true, false),
            (classes.Contains(utility), classes.Contains("border")),
            $"The rest of a text should have no frame, and the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a chevron at neither end, or one on a part, is refused.
    /// </summary>
    /// <param name="part">The part, or an empty name for the collapse itself.</param>
    /// <param name="chevron">Where the chevron is said to be.</param>
    [TestMethod]
    [DataRow("", "middle", DisplayName = "At neither end")]
    [DataRow("body", "end", DisplayName = "On the body")]
    public void Process_ChevronMisplaced_ThrowsInvalidOperationException(string part, string chevron)
    {
        // Arrange (Given)
        CollapseTagHelper collapse = new CollapseTagHelper { Chevron = chevron };
        TagHelperAttribute attribute = new TagHelperAttribute("collapse", new HtmlString(part));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(collapse, attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A chevron that is not at an end of the summary should be refused.");
    }

    /// <summary>
    /// Unit test to verify that the body starts where the title starts, past the summary's padding, the chevron and the
    /// space after it.
    /// </summary>
    /// <param name="utility">One of the body's utilities.</param>
    [TestMethod]
    [DataRow("pl-10", DisplayName = "40px at the left, under the title")]
    [DataRow("pr-4", DisplayName = "16px at the right")]
    [DataRow("pb-4", DisplayName = "16px at the bottom")]
    public void Process_Body_StartsWhereTheTitleStarts(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("collapse", new HtmlString("body"));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new CollapseTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The collapse's body should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the collapse keeps the class the view gave it and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_KeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("collapse");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mt-4");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new CollapseTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool drawn = classes.Contains("rounded-lg");
        bool kept = classes.Contains("mt-4");
        bool attributeLeft = output.Attributes.ContainsName("collapse");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (drawn, kept, attributeLeft),
            "The collapse should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part the collapse does not have is refused rather than drawn as the collapse.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("collapse", new HtmlString("summary"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new CollapseTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A collapse's one part is body, so summary should be refused.");
    }

    #endregion Public Methods
}
