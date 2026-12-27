namespace HTMX.Test.Unit.Application.Web.Pages.Components.Breadcrumbs;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Breadcrumbs;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="BreadcrumbsTagHelper"/> class: the utilities the
/// trail gets, which reach its list and its items, that a class the view wrote is kept and the attribute taken away,
/// and that a part, which the trail does not have, is refused.
/// </summary>
[TestClass]
public sealed class BreadcrumbsTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the trail gets the utilities that draw it, its list and its items.
    /// </summary>
    /// <param name="utility">One of the trail's utilities.</param>
    [TestMethod]
    [DataRow("[&>ol]:flex-wrap", DisplayName = "The list, wrapping where it does not fit")]
    [DataRow("[&>ol]:list-none", DisplayName = "The list, with no numbers")]
    [DataRow("[&>ol]:text-sm", DisplayName = "The list, in small text")]
    [DataRow("[&_li+li]:before:content-['/'_/_'']", DisplayName = "An item after the first, a slash not read")]
    [DataRow("[&_li+li]:before:text-fg-disabled", DisplayName = "An item after the first, its slash in light text")]
    [DataRow("[&_[aria-current=page]]:text-fg", DisplayName = "The current page, in the full text color")]
    public void Process_NoValue_AddsTheTrailsUtilities(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("breadcrumbs");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new BreadcrumbsTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The trail should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the trail keeps the class the view gave it and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_KeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("breadcrumbs");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mb-2");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new BreadcrumbsTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool drawn = classes.Contains("[&>ol]:flex");
        bool kept = classes.Contains("mb-2");
        bool attributeLeft = output.Attributes.ContainsName("breadcrumbs");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (drawn, kept, attributeLeft),
            "The trail should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that the button of a folded trail gets its own utilities and not the trail's.
    /// </summary>
    [TestMethod]
    public void Process_More_DrawsTheButton()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("breadcrumbs", new HtmlString("more"));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new BreadcrumbsTagHelper(), attribute);
        string[] classes = ComponentRuns.ClassesOf(output);

        // Assert (Then)
        Assert.AreEqual(
            (true, false),
            (classes.Contains("h-6"), classes.Contains("[&>ol]:flex")),
            "The button should be 24px high, and not be drawn as a trail.");
    }

    /// <summary>
    /// Unit test to verify that a part the trail does not have is refused rather than drawn as the trail.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("breadcrumbs", new HtmlString("item"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new BreadcrumbsTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "The trail has no part named item, so it should be refused.");
    }

    #endregion Public Methods
}
