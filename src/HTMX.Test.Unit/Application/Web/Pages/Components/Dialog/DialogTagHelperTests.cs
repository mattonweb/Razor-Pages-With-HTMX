namespace HTMX.Test.Unit.Application.Web.Pages.Components.Dialog;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Dialog;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="DialogTagHelper"/> class: the utilities the
/// dialog, the confirm dialog and each of their parts get, that a class the view wrote is kept and the attribute taken
/// away, and that a part the dialog does not have is refused.
/// </summary>
[TestClass]
public sealed class DialogTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the dialog gives the part its attribute names that part's own utilities, and gives the
    /// dialog itself its utilities when the attribute has no value.
    /// </summary>
    /// <param name="part">
    /// The part the attribute names, or <see langword="null"/> for an attribute with no value.
    /// </param>
    /// <param name="utility">A utility that belongs to that part alone.</param>
    [TestMethod]
    [DataRow(null, "w-xl", DisplayName = "Dialog, 576px wide")]
    [DataRow(null, "max-w-[calc(100vw_-_2_*_var(--space-4))]", DisplayName = "Dialog, 16px from the window's sides")]
    [DataRow(null, "backdrop:bg-scrim", DisplayName = "Dialog, over a scrim")]
    [DataRow(null, "[&>form]:contents", DisplayName = "Dialog, its form adding no box")]
    [DataRow("confirm", "w-[min(420px,calc(100vw_-_2_*_var(--space-4)))]", DisplayName = "Confirm dialog")]
    [DataRow("confirm", "backdrop:bg-scrim", DisplayName = "Confirm dialog, over a scrim")]
    [DataRow("header", "border-b", DisplayName = "Header")]
    [DataRow("body", "overflow-y-auto", DisplayName = "Body")]
    [DataRow("confirm-body", "items-start", DisplayName = "Confirm body")]
    [DataRow("preview-body", "gap-3", DisplayName = "Preview body")]
    [DataRow("icon", "bg-danger-subtle", DisplayName = "Icon")]
    [DataRow("icon-warning", "bg-warning-subtle", DisplayName = "Warning icon")]
    [DataRow("icon-info", "bg-info-subtle", DisplayName = "Info icon")]
    [DataRow("message", "[&_ul]:list-disc", DisplayName = "Message")]
    [DataRow("footer", "border-t", DisplayName = "Footer")]
    public void Process_PartNamed_AddsThePartsUtilities(string? part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part is null
            ? new TagHelperAttribute("dialog")
            : new TagHelperAttribute("dialog", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new DialogTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a dialog with no value draws the dialog, at its own width rather than a confirm
    /// dialog's, keeps the class the view gave it, and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_DrawsTheDialogAndKeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("dialog");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mt-4");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new DialogTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool dialog = classes.Contains("w-xl");
        bool kept = classes.Contains("mt-4");
        bool confirm = classes.Contains("w-[min(420px,calc(100vw_-_2_*_var(--space-4)))]");
        bool attributeLeft = output.Attributes.ContainsName("dialog");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false, false),
            (dialog, kept, confirm, attributeLeft),
            "The dialog should have its own width and the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part the dialog does not have is refused rather than drawn as some other part.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("dialog", new HtmlString("sidebar"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new DialogTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A part the dialog does not have should be refused.");
    }

    /// <summary>
    /// Unit test to verify that each size gives the dialog its utilities.
    /// </summary>
    /// <param name="size">The size, or <see langword="null"/> for the default.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow(null, "w-xl", DisplayName = "Medium without a size")]
    [DataRow("medium", "w-xl", DisplayName = "Medium, 576px")]
    [DataRow("small", "w-[24rem]", DisplayName = "Small, 384px")]
    [DataRow("large", "w-3xl", DisplayName = "Large, 768px")]
    [DataRow("large", "max-md:h-dvh", DisplayName = "Large, a phone's full height")]
    [DataRow("large", "max-md:w-screen", DisplayName = "Large, a phone's full width")]
    [DataRow("extra-large", "w-[64rem]", DisplayName = "Extra large, 1024px")]
    [DataRow("extra-large", "max-md:max-h-none", DisplayName = "Extra large, filling a phone")]
    public void Process_ASize_AddsItsUtilities(string? size, string utility)
    {
        // Arrange (Given)
        DialogTagHelper helper = new DialogTagHelper { Size = size };
        TagHelperAttribute attribute = new TagHelperAttribute("dialog");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(helper, attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The dialog should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a size the dialog does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownSize_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        DialogTagHelper helper = new DialogTagHelper { Size = "huge" };
        TagHelperAttribute attribute = new TagHelperAttribute("dialog");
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
            "A size the dialog does not have should be refused.");
    }

    /// <summary>
    /// Unit test to verify that a confirm dialog, which has one size, refuses another.
    /// </summary>
    [TestMethod]
    public void Process_AConfirmDialogWithASize_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        DialogTagHelper helper = new DialogTagHelper { Size = "large" };
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(helper, new TagHelperAttribute("dialog", new HtmlString("confirm")));
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A confirm dialog has one size, so another should be refused.");
    }

    #endregion Public Methods
}
