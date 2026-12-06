namespace HTMX.Test.Unit.Application.Web.Pages.Components.FormActions;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.FormActions;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="FormActionsTagHelper"/> class: the utilities the
/// form action bar and its end group get, that a class the view wrote is kept and the attribute taken away, that the
/// bar alone is marked as a bar at the bottom of the window, and that a part the bar does not have is refused.
/// </summary>
[TestClass]
public sealed class FormActionsTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the bar gives the part its attribute names that part's utilities, and gives the bar
    /// itself its utilities when the attribute has no value.
    /// </summary>
    /// <param name="part">
    /// The part the attribute names, or <see langword="null"/> for an attribute with no value.
    /// </param>
    /// <param name="utility">One of that part's utilities.</param>
    [TestMethod]
    [DataRow(null, "sticky", DisplayName = "Bar, sticking while the form scrolls")]
    [DataRow(null, "bottom-4", DisplayName = "Bar, 16px above the bottom of the window")]
    [DataRow(null, "mt-4", DisplayName = "Bar, 16px below the fields")]
    [DataRow(null, "flex-wrap", DisplayName = "Bar, its buttons wrapping")]
    [DataRow(null, "gap-2", DisplayName = "Bar, its buttons 8px apart")]
    [DataRow(null, "shadow-popup", DisplayName = "Bar, raised")]
    [DataRow(null, "[&_*]:scroll-my-0", DisplayName = "Bar, its own elements asking for no room")]
    [DataRow(null, "max-md:static", DisplayName = "Bar, after the fields in a window narrower than md")]
    [DataRow("end", "ml-auto", DisplayName = "End group, at the right end")]
    [DataRow("end", "flex-wrap", DisplayName = "End group, its buttons wrapping")]
    public void Process_PartNamed_AddsThePartsUtilities(string? part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part is null
            ? new TagHelperAttribute("form-actions")
            : new TagHelperAttribute("form-actions", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new FormActionsTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a bar with no value draws the bar and not its end group, keeps the class the view gave
    /// it, and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_DrawsTheBarAndKeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("form-actions");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "col-span-full");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new FormActionsTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool bar = classes.Contains("sticky");
        bool kept = classes.Contains("col-span-full");
        bool end = classes.Contains("ml-auto");
        bool attributeLeft = output.Attributes.ContainsName("form-actions");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false, false),
            (bar, kept, end, attributeLeft),
            "The bar should be drawn with no end group's look, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that the bar itself is marked as a bar at the bottom of the window, by which the
    /// application's script keeps the toasts from covering it, with no value, and that its end group is not.
    /// </summary>
    /// <param name="part">
    /// The part the attribute names, or <see langword="null"/> for an attribute with no value.
    /// </param>
    /// <param name="marked">Whether the part should be marked.</param>
    [TestMethod]
    [DataRow(null, true, DisplayName = "Bar")]
    [DataRow("", true, DisplayName = "Bar, its attribute empty")]
    [DataRow("end", false, DisplayName = "End group")]
    public void Process_PartNamed_MarksTheBarAloneAsABottomBar(string? part, bool marked)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part is null
            ? new TagHelperAttribute("form-actions")
            : new TagHelperAttribute("form-actions", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new FormActionsTagHelper(), attribute);
        TagHelperAttribute? bottomBar = output.Attributes["data-bottom-bar"];
        bool valueless = bottomBar?.ValueStyle == HtmlAttributeValueStyle.Minimized;

        // Assert (Then)
        Assert.AreEqual(
            (marked, marked),
            (bottomBar is not null, valueless),
            "The bar alone should be marked data-bottom-bar, with no value.");
    }

    /// <summary>
    /// Unit test to verify that a part the bar does not have is refused rather than drawn as the bar.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("form-actions", new HtmlString("start"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new FormActionsTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A part the bar does not have should be refused.");
    }

    #endregion Public Methods
}
