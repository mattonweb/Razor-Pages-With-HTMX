namespace HTMX.Test.Unit.Application.Web.Pages.Components.Accordion;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Accordion;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="AccordionTagHelper"/> class: the utilities the
/// accordion gets, which frame its collapses and take their own frames away, that a class the view wrote is kept and
/// the attribute taken away, and that a part, which the accordion does not have, is refused.
/// </summary>
[TestClass]
public sealed class AccordionTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the accordion gets the utilities that frame its collapses and stand them together.
    /// </summary>
    /// <param name="utility">One of the accordion's utilities.</param>
    [TestMethod]
    [DataRow("rounded-lg", DisplayName = "The frame, its corners rounded")]
    [DataRow("border-line", DisplayName = "The frame, its line")]
    [DataRow("[&>details]:border-0", DisplayName = "Each collapse, without its own frame")]
    [DataRow("[&>details]:mt-0", DisplayName = "Each collapse, with no space above it")]
    [DataRow("[&>details+details]:border-t", DisplayName = "A line between each collapse and the next")]
    [DataRow("[&>details>summary]:rounded-none", DisplayName = "Each summary, square")]
    [DataRow(
        "[&>details:first-child>summary]:rounded-t-[calc(var(--radius-lg)-1px)]",
        DisplayName = "The first summary, rounded at the frame's top")]
    [DataRow(
        "[&>details:last-child:not([open])>summary]:rounded-b-[calc(var(--radius-lg)-1px)]",
        DisplayName = "The last summary, closed, rounded at the frame's bottom")]
    public void Process_NoValue_AddsTheAccordionsUtilities(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("accordion");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new AccordionTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The accordion should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the accordion keeps the class the view gave it and leaves its attribute out of the
    /// page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_KeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("accordion");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mt-4");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new AccordionTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool drawn = classes.Contains("[&>details]:border-0");
        bool kept = classes.Contains("mt-4");
        bool attributeLeft = output.Attributes.ContainsName("accordion");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (drawn, kept, attributeLeft),
            "The accordion should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part is refused, since the accordion has none, rather than drawn as the accordion.
    /// </summary>
    [TestMethod]
    public void Process_AnyPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("accordion", new HtmlString("item"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new AccordionTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "The accordion has no parts, so a part should be refused.");
    }

    #endregion Public Methods
}
