namespace HTMX.Test.Unit.Application.Web.Pages.Components.ThemeController;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.ThemeController;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ThemeControllerTagHelper"/> class: the utilities
/// the track and its buttons get, and that a part the control does not have is refused.
/// </summary>
[TestClass]
public sealed class ThemeControllerTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the track and its buttons get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the track.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "bg-neutral-subtle", DisplayName = "The track, neutral")]
    [DataRow("", "p-0.5", DisplayName = "The track, 2px of padding")]
    [DataRow("", "gap-0.5", DisplayName = "The track, its buttons 2px apart")]
    [DataRow("option", "size-7", DisplayName = "A button, 28px square")]
    [DataRow("option", "text-fg-muted", DisplayName = "A button, its icon muted")]
    [DataRow("option", "[&_svg]:size-[18px]", DisplayName = "A button, its icon 18px")]
    [DataRow("option", "aria-pressed:bg-surface", DisplayName = "A pressed button, on the surface")]
    [DataRow("option", "aria-pressed:shadow-card", DisplayName = "A pressed button, with a card's shadow")]
    [DataRow("option", "forced-colors:aria-pressed:bg-[color:Highlight]", DisplayName = "Pressed, highlighted")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("theme-controller")
            : new TagHelperAttribute("theme-controller", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ThemeControllerTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the control does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("theme-controller", new HtmlString("toggle"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new ThemeControllerTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A theme controller's part is option, so toggle should be refused.");
    }

    #endregion Public Methods
}
