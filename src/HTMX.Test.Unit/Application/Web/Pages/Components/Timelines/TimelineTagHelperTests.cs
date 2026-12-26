namespace HTMX.Test.Unit.Application.Web.Pages.Components.Timelines;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Timelines;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="TimelineTagHelper"/> class: the utilities the list
/// and each part of an entry get, and that a part it does not have is refused.
/// </summary>
[TestClass]
public sealed class TimelineTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the list and each part of an entry get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the list itself.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "list-none", DisplayName = "The list, its numbers not shown")]
    [DataRow("entry", "pl-8", DisplayName = "An entry, indented 32px")]
    [DataRow("entry", "before:w-0.5", DisplayName = "An entry, its part of a 2px line")]
    [DataRow("entry", "before:left-[11px]", DisplayName = "An entry, the line 11px from the left")]
    [DataRow("entry", "only:before:hidden", DisplayName = "An entry alone, no line")]
    [DataRow("entry", "after:size-3.5", DisplayName = "An entry, a 14px dot")]
    [DataRow("entry", "after:border-line-input", DisplayName = "An entry, its dot ringed")]
    [DataRow("entry", "after:bg-surface", DisplayName = "An entry, its dot empty")]
    [DataRow("current", "pl-8", DisplayName = "The current entry, indented as any")]
    [DataRow("current", "after:bg-brand", DisplayName = "The current entry, its dot filled with the brand")]
    [DataRow(
        "entry",
        "forced-colors:before:bg-[color:CanvasText]",
        DisplayName = "An entry, its line in the theme's text color in forced colors")]
    [DataRow(
        "current",
        "forced-colors:after:bg-[color:Highlight]",
        DisplayName = "The current entry, its dot the highlight in forced colors")]
    [DataRow("details", "group", DisplayName = "The details, which the chevron follows")]
    [DataRow("summary", "hover:bg-surface-hover", DisplayName = "The summary, under the pointer")]
    [DataRow("summary", "flex-wrap", DisplayName = "The summary, wrapping")]
    [DataRow(
        "summary",
        "group-open:[&>svg:first-child]:rotate-90",
        DisplayName = "The summary, its chevron turned while open")]
    [DataRow("when", "ml-auto", DisplayName = "Who and when, at the right end")]
    [DataRow("when", "text-fg-muted", DisplayName = "Who and when, muted")]
    [DataRow("body", "gap-3", DisplayName = "The body, 12px between the diff and the actions")]
    [DataRow("actions", "gap-2", DisplayName = "The actions, 8px apart")]
    [DataRow("note", "text-fg-muted", DisplayName = "A note, muted")]
    [DataRow("event", "pl-9", DisplayName = "An event, indented 36px")]
    [DataRow("event", "first:before:top-3", DisplayName = "An event, the line from the first circle's center")]
    [DataRow("icon", "size-6", DisplayName = "An event's circle, 24px")]
    [DataRow("icon", "border-line-input", DisplayName = "An event's circle, ringed")]
    [DataRow("what", "flex-wrap", DisplayName = "What happened, wrapping")]
    [DataRow("day", "text-fg-muted", DisplayName = "A day, muted")]
    [DataRow("day", "not-first:mt-4", DisplayName = "A day, 16px below the one before")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("timeline")
            : new TagHelperAttribute("timeline", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new TimelineTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that only the current entry's dot is filled with the brand.
    /// </summary>
    [TestMethod]
    public void Process_AnEntry_LeavesItsDotEmpty()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("timeline", new HtmlString("entry"));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new TimelineTagHelper(), attribute);
        bool filled = ComponentRuns.ClassesOf(output).Contains("after:bg-brand");

        // Assert (Then)
        Assert.IsFalse(
            filled,
            "An entry that is not the current version should not have its dot filled.");
    }

    /// <summary>
    /// Unit test to verify that a part the timeline does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("timeline", new HtmlString("dot"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new TimelineTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "The dot is drawn by the entry itself, not a part, so dot should be refused.");
    }

    #endregion Public Methods
}
