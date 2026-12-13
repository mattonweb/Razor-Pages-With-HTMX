namespace HTMX.Test.Unit.Application.Web.Pages.Components.WindowFrame;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.WindowFrame;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="WindowFrameTagHelper"/> class: the utilities each
/// part gets, that the circles are hidden from assistive technology, and that a part the window frame does not have
/// is refused.
/// </summary>
[TestClass]
public sealed class WindowFrameTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each part gets its utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the frame.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "min-w-0", DisplayName = "The frame, no wider than its place")]
    [DataRow("", "overflow-hidden", DisplayName = "The frame, clipping the bar at its corners")]
    [DataRow("", "shadow-card", DisplayName = "The frame, a card's shadow")]
    [DataRow("bar", "bg-page", DisplayName = "The bar, the page's background")]
    [DataRow("bar", "grid-cols-[3rem_minmax(0,1fr)_3rem]", DisplayName = "The bar, its outer columns as wide")]
    [DataRow("dots", "[&>*]:size-2.5", DisplayName = "The circles, 10px")]
    [DataRow("dots", "[&>*]:border-line-input", DisplayName = "The circles, rings")]
    [DataRow("title", "truncate", DisplayName = "The title, cut short on one line")]
    [DataRow("title", "text-center", DisplayName = "The title, centered")]
    [DataRow("view", "p-4", DisplayName = "The view, 16px of padding")]
    [DataRow("console", "font-mono", DisplayName = "The console, the monospace face")]
    [DataRow("console", "[&>*]:whitespace-pre-wrap", DisplayName = "The console, lines that keep spaces and wrap")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new WindowFrameTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the circles are hidden from assistive technology, and the title is not.
    /// </summary>
    /// <param name="part">The part.</param>
    /// <param name="hidden">Whether it should be hidden.</param>
    [TestMethod]
    [DataRow("dots", true, DisplayName = "The circles, hidden")]
    [DataRow("title", false, DisplayName = "The title, read")]
    public void Process_APart_IsHiddenOnlyWhenItDecorates(string part, bool hidden)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new WindowFrameTagHelper(), attribute);
        bool said = output.Attributes.TryGetAttribute("aria-hidden", out TagHelperAttribute? value)
            && value.Value?.ToString() == "true";

        // Assert (Then)
        Assert.AreEqual(
            hidden,
            said,
            "Only the circles should be hidden from assistive technology.");
    }

    /// <summary>
    /// Unit test to verify that a part the window frame does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("tab");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new WindowFrameTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A window frame has no part named tab, so it should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the window-frame attribute for a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the frame.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("window-frame")
            : new TagHelperAttribute("window-frame", new HtmlString(part));
    }

    #endregion Private Methods
}
