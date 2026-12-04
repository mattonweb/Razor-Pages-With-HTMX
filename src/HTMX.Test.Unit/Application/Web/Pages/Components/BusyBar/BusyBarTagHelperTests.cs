namespace HTMX.Test.Unit.Application.Web.Pages.Components.BusyBar;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.BusyBar;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="BusyBarTagHelper"/> class: the utilities the bar
/// gets, which draw its segment too, that a class the view wrote is kept and the attribute taken away, and that a part,
/// which the busy bar does not have, is refused.
/// </summary>
[TestClass]
public sealed class BusyBarTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the busy bar gets the utilities that draw the bar and its segment.
    /// </summary>
    /// <param name="utility">One of the busy bar's utilities.</param>
    [TestMethod]
    [DataRow("invisible", DisplayName = "The bar, hidden while idle")]
    [DataRow("h-0.5", DisplayName = "The bar, 2px high")]
    [DataRow("-mt-0.5", DisplayName = "The bar, over the toolbar's border")]
    [DataRow("busy:visible", DisplayName = "The bar, shown while it waits itself")]
    [DataRow("in-busy:visible", DisplayName = "The bar, shown while the card around it waits")]
    [DataRow("before:w-[30%]", DisplayName = "The segment, 30% of the bar")]
    [DataRow("before:animate-busy", DisplayName = "The segment, crossing the bar")]
    [DataRow("before:bg-accent", DisplayName = "The segment, in the accent color")]
    [DataRow("motion-reduce:before:[animation-duration:3s]", DisplayName = "The segment, slower with less motion")]
    [DataRow("forced-colors:before:bg-[color:Highlight]", DisplayName = "The segment, Highlight in forced colors")]
    public void Process_NoValue_AddsTheBusyBarsUtilities(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("busy-bar");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new BusyBarTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The busy bar should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the busy bar keeps the class the view gave it and leaves its attribute out of the
    /// page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_KeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("busy-bar");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mt-0");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new BusyBarTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool drawn = classes.Contains("before:animate-busy");
        bool kept = classes.Contains("mt-0");
        bool attributeLeft = output.Attributes.ContainsName("busy-bar");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (drawn, kept, attributeLeft),
            "The busy bar should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part is refused, since the busy bar has none, rather than drawn as the bar.
    /// </summary>
    [TestMethod]
    public void Process_AnyPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("busy-bar", new HtmlString("segment"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new BusyBarTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "The busy bar has no parts, so a part should be refused.");
    }

    #endregion Public Methods
}
