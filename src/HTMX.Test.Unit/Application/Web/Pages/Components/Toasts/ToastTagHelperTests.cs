namespace HTMX.Test.Unit.Application.Web.Pages.Components.Toasts;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Toasts;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ToastTagHelper"/> class: the utilities a
/// toast and each of its parts get, and that a part the toast does not have is refused.
/// </summary>
[TestClass]
public sealed class ToastTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a toast and each of its parts get their utilities.
    /// </summary>
    /// <param name="part">The part, as a view names it, or an empty name for the toast itself.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "min-h-11", DisplayName = "A toast, at least 44px high")]
    [DataRow("", "bg-inverse", DisplayName = "A toast, on the inverse surface")]
    [DataRow("", "text-on-inverse", DisplayName = "A toast, its text on the inverse")]
    [DataRow("", "rounded-lg", DisplayName = "A toast, rounded")]
    [DataRow("", "shadow-popup", DisplayName = "A toast, its shadow")]
    [DataRow("", "pl-4", DisplayName = "A toast, 16px at its left")]
    [DataRow("", "gap-3", DisplayName = "A toast, its parts 12px apart")]
    [DataRow("", "animate-toast", DisplayName = "A toast, rising in and fading away")]
    [DataRow(
        "",
        "hover:[animation-play-state:running,paused]",
        DisplayName = "A toast, waiting while the pointer is on it")]
    [DataRow(
        "",
        "focus-within:[animation-play-state:running,paused]",
        DisplayName = "A toast, waiting while the keyboard is on it")]
    [DataRow("", "pointer-events-auto", DisplayName = "A toast, taking clicks")]
    [DataRow("", "forced-colors:border", DisplayName = "A toast, a border in forced colors")]
    [DataRow("neutral", "bg-inverse", DisplayName = "A neutral toast, on the inverse surface")]
    [DataRow("success", "[&>svg]:text-success-on-inverse", DisplayName = "A success toast, its icon")]
    [DataRow("warning", "[&>svg]:text-warning-on-inverse", DisplayName = "A warning toast, its icon")]
    [DataRow("danger", "[&>svg]:text-danger-on-inverse", DisplayName = "A danger toast, its icon")]
    [DataRow("danger", "bg-inverse", DisplayName = "A danger toast, on the inverse surface all the same")]
    [DataRow("region", "fixed", DisplayName = "The region, fixed to the window")]
    [DataRow("region", "bottom-6", DisplayName = "The region, 24px above the bottom")]
    [DataRow("region", "-translate-x-1/2", DisplayName = "The region, centered")]
    [DataRow(
        "region",
        "max-w-[calc(100vw-2*var(--space-4))]",
        DisplayName = "The region, 16px from the window's sides")]
    [DataRow("region", "gap-2", DisplayName = "The region, its toasts 8px apart")]
    [DataRow("region", "pointer-events-none", DisplayName = "The region, letting clicks through")]
    [DataRow("message", "flex-1", DisplayName = "The message, taking the room")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("toast")
            : new TagHelperAttribute("toast", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ToastTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the toast does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("toast", new HtmlString("undo"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new ToastTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "Undo is a button, not a part of the toast, so undo should be refused.");
    }

    #endregion Public Methods
}
