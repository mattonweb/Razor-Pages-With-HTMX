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
/// gets in each tone and each of its parts gets, that an alert with no tone is neutral, that a class the view wrote is
/// kept and the attribute taken away, and that a tone or part the alert does not have is refused.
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
    [DataRow("content", "flex-[1_1_280px]", DisplayName = "Content")]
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
    /// Unit test to verify that a tone or part the alert does not have is refused rather than drawn as some other.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("alert", new HtmlString("sidebar"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new AlertTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A tone or part the alert does not have should be refused.");
    }

    #endregion Public Methods
}
