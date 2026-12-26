namespace HTMX.Test.Unit.Application.Web.Pages.Components.Alert;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Alert;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="AlertTagHelper"/> class: the utilities the alert
/// gets in each design and tone and each of its parts gets, that an alert with no tone is neutral, that a class the
/// view wrote is kept and the attribute taken away, and that a design, tone or part the alert does not have is refused.
/// </summary>
[TestClass]
public sealed class AlertTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the alert gives the tone or part its attribute names that tone's or part's own
    /// utilities, and gives the alert the neutral tone's when the attribute has no value.
    /// </summary>
    /// <param name="part">
    /// The tone or part the attribute names, or <see langword="null"/> for an attribute with no value.
    /// </param>
    /// <param name="utility">A utility that belongs to that tone or part alone.</param>
    [TestMethod]
    [DataRow(null, "bg-neutral-subtle", DisplayName = "Alert, neutral by default")]
    [DataRow(null, "mb-4", DisplayName = "Alert, 16px above the content")]
    [DataRow(null, "[&>svg]:mt-px", DisplayName = "Alert, its icon 1px lower than the text")]
    [DataRow("neutral", "border-neutral-line", DisplayName = "Neutral")]
    [DataRow("info", "bg-info-subtle", DisplayName = "Info")]
    [DataRow("success", "bg-success-subtle", DisplayName = "Success")]
    [DataRow("warning", "bg-warning-subtle", DisplayName = "Warning")]
    [DataRow("warning", "[&>svg]:text-warning", DisplayName = "Warning, its icon")]
    [DataRow("danger", "border-danger-line", DisplayName = "Danger")]
    [DataRow("content", "flex-[1_1_min(280px,calc(100%_-_32px))]", DisplayName = "Content")]
    [DataRow("content", "[&>ul]:list-disc", DisplayName = "Content, its list bulleted")]
    [DataRow("dismiss", "absolute", DisplayName = "Dismiss, in the corner")]
    [DataRow("actions", "gap-2", DisplayName = "Actions")]
    public void Process_PartNamed_AddsThePartsUtilities(string? part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part is null
            ? new TagHelperAttribute("alert")
            : new TagHelperAttribute("alert", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new AlertTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The tone or part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the alert's design gives its tone that design's own colors.
    /// </summary>
    /// <param name="design">The design the view chose.</param>
    /// <param name="tone">The tone.</param>
    /// <param name="utility">A utility that belongs to that design and tone.</param>
    [TestMethod]
    [DataRow("soft", "neutral", "bg-neutral-subtle", DisplayName = "Soft, neutral")]
    [DataRow("soft", "info", "bg-info-subtle", DisplayName = "Soft, info")]
    [DataRow("soft", "success", "bg-success-subtle", DisplayName = "Soft, success")]
    [DataRow("soft", "warning", "bg-warning-subtle", DisplayName = "Soft, warning")]
    [DataRow("soft", "danger", "bg-danger-subtle", DisplayName = "Soft, danger")]
    [DataRow("outline", "neutral", "border-neutral", DisplayName = "Outline, neutral")]
    [DataRow("outline", "info", "border-info", DisplayName = "Outline, info")]
    [DataRow("outline", "success", "border-success", DisplayName = "Outline, success")]
    [DataRow("outline", "warning", "border-warning", DisplayName = "Outline, warning")]
    [DataRow("outline", "danger", "border-danger", DisplayName = "Outline, danger")]
    [DataRow("solid", "neutral", "bg-neutral-fill", DisplayName = "Solid, neutral")]
    [DataRow("solid", "info", "bg-info-fill", DisplayName = "Solid, info")]
    [DataRow("solid", "success", "bg-success-fill", DisplayName = "Solid, success")]
    [DataRow("solid", "warning", "bg-warning-fill", DisplayName = "Solid, warning")]
    [DataRow("solid", "danger", "bg-danger-fill", DisplayName = "Solid, danger")]
    [DataRow("outline", "info", "[&>svg]:text-info", DisplayName = "Outline, its icon in the tone")]
    [DataRow("solid", "info", "text-on-accent", DisplayName = "Solid, its text")]
    [DataRow("solid", "warning", "text-on-warning", DisplayName = "Solid warning, its dark text")]
    [DataRow("solid", "info", "[&_:focus-visible]:outline-current", DisplayName = "Solid, its focus rings")]
    public void Process_DesignNamed_AddsTheDesignsColors(string design, string tone, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("alert", new HtmlString(tone));
        AlertTagHelper helper = new AlertTagHelper { Design = design };

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(helper, attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The {design} design in the {tone} tone should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that Dismiss carries the attribute by which the alert keeps its content clear of it.
    /// </summary>
    [TestMethod]
    public void Process_Dismiss_MarksItForTheAlert()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("alert", new HtmlString("dismiss"));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new AlertTagHelper(), attribute);

        // Assert (Then)
        Assert.IsTrue(
            output.Attributes.ContainsName("data-alert-dismiss"),
            "The alert should be able to find its Dismiss.");
    }

    /// <summary>
    /// Unit test to verify that an alert with no value draws the neutral alert and no other tone, keeps the class the
    /// view gave it, and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_DrawsTheNeutralAlertAndKeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("alert");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mt-4");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new AlertTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool neutral = classes.Contains("bg-neutral-subtle");
        bool kept = classes.Contains("mt-4");
        bool info = classes.Contains("bg-info-subtle");
        bool attributeLeft = output.Attributes.ContainsName("alert");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false, false),
            (neutral, kept, info, attributeLeft),
            "The alert should be neutral, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a design, tone or part the alert does not have is refused rather than drawn as some
    /// other.
    /// </summary>
    /// <param name="design">The design the view chose, or <see langword="null"/> for none.</param>
    /// <param name="part">The tone or part the view named.</param>
    [TestMethod]
    [DataRow(null, "sidebar", DisplayName = "No such part, soft")]
    [DataRow("outline", "sidebar", DisplayName = "No such part, outline")]
    [DataRow("solid", "sidebar", DisplayName = "No such part, solid")]
    [DataRow("dashed", "info", DisplayName = "No such design")]
    public void Process_UnknownName_ThrowsInvalidOperationException(string? design, string part)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("alert", new HtmlString(part));
        AlertTagHelper helper = new AlertTagHelper { Design = design };
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(helper, attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A design, tone or part the alert does not have should be refused.");
    }

    #endregion Public Methods
}
