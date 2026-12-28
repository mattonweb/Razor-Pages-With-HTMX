namespace HTMX.Test.Unit.Application.Web.Pages.Components.SidePanel;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.SidePanel;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="SidePanelTagHelper"/> class: the utilities the
/// panel and each of its parts get, and that a part it does not have is refused.
/// </summary>
[TestClass]
public sealed class SidePanelTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the panel and each of its parts get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the panel itself.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "fixed", DisplayName = "The panel, fixed to the window")]
    [DataRow("", "right-0", DisplayName = "The panel, at the window's right edge")]
    [DataRow("", "h-full", DisplayName = "The panel, full height")]
    [DataRow("", "w-[420px]", DisplayName = "The panel, 420px wide")]
    [DataRow("", "max-w-full", DisplayName = "The panel, no wider than the window")]
    [DataRow("", "m-0", DisplayName = "The panel, without a dialog's margin")]
    [DataRow("", "border-l", DisplayName = "The panel, a border at its left")]
    [DataRow("", "bg-surface", DisplayName = "The panel, on the surface")]
    [DataRow("", "shadow-popup", DisplayName = "The panel, a popup's shadow")]
    [DataRow("", "z-40", DisplayName = "The panel, above the page")]
    [DataRow("", "starting:translate-x-full", DisplayName = "The panel, sliding in from the right")]
    [DataRow("", "in-[.htmx-swapping]:translate-x-full", DisplayName = "The panel, sliding out while HTMX waits")]
    [DataRow("", "motion-reduce:transition-none", DisplayName = "The panel, still with reduced motion")]
    [DataRow("modal", "backdrop:bg-scrim", DisplayName = "A modal panel, over a scrim")]
    [DataRow("modal", "open:flex", DisplayName = "A modal panel, drawn only while open")]
    [DataRow("modal", "starting:open:translate-x-full", DisplayName = "A modal panel, sliding in")]
    [DataRow("modal", "transition-discrete", DisplayName = "A modal panel, drawn until it has slid out")]
    [DataRow("header", "border-b", DisplayName = "The header, a line below")]
    [DataRow("header", "gap-3", DisplayName = "The header, 12px before the close button")]
    [DataRow("header", "p-4", DisplayName = "The header, 16px of padding")]
    [DataRow("title", "gap-2", DisplayName = "The title, its name and chip 8px apart")]
    [DataRow("title", "justify-items-start", DisplayName = "The title, its chip as wide as its text")]
    [DataRow("body", "overflow-y-auto", DisplayName = "The body, scrolling on its own")]
    [DataRow("body", "p-4", DisplayName = "The body, 16px of padding")]
    [DataRow("footer", "justify-end", DisplayName = "The footer, its actions at the right")]
    [DataRow("footer", "gap-2", DisplayName = "The footer, its actions 8px apart")]
    [DataRow("footer", "border-t", DisplayName = "The footer, a line above")]
    [DataRow("footer", "py-3", DisplayName = "The footer, 12px of padding down")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("side-panel")
            : new TagHelperAttribute("side-panel", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new SidePanelTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the side panel does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("side-panel", new HtmlString("close"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new SidePanelTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "The close button is an icon button, not a part, so close should be refused.");
    }

    /// <summary>
    /// Unit test to verify that the footer alone is marked as a bar of actions, by which the application's script keeps
    /// the toasts from covering it.
    /// </summary>
    /// <param name="part">The part.</param>
    /// <param name="marked">Whether it should be marked.</param>
    [TestMethod]
    [DataRow("footer", true, DisplayName = "The footer")]
    [DataRow("body", false, DisplayName = "The body")]
    public void Process_APart_MarksTheFooterAloneAsABottomBar(string part, bool marked)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("side-panel", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new SidePanelTagHelper(), attribute);

        // Assert (Then)
        Assert.AreEqual(
            marked,
            output.Attributes["data-bottom-bar"] is not null,
            "Only the footer holds the panel's actions.");
    }

    /// <summary>
    /// Unit test to verify that each size gives the panel its utilities.
    /// </summary>
    /// <param name="size">The size, or <see langword="null"/> for the default.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow(null, "w-[420px]", DisplayName = "420px without a size")]
    [DataRow("medium", "w-[420px]", DisplayName = "Medium, 420px")]
    [DataRow("wide", "w-xl", DisplayName = "Wide, 576px")]
    public void Process_ASize_AddsItsUtilities(string? size, string utility)
    {
        // Arrange (Given)
        SidePanelTagHelper helper = new SidePanelTagHelper { Size = size };
        TagHelperAttribute attribute = new TagHelperAttribute("side-panel", new HtmlString("modal"));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(helper, attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The panel should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a size the panel does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownSize_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        SidePanelTagHelper helper = new SidePanelTagHelper { Size = "huge" };
        TagHelperAttribute attribute = new TagHelperAttribute("side-panel", new HtmlString("modal"));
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
            "A size the panel does not have should be refused.");
    }

    #endregion Public Methods
}
