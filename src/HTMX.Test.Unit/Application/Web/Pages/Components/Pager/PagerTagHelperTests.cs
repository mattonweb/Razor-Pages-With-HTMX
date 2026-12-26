namespace HTMX.Test.Unit.Application.Web.Pages.Components.Pager;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Pager;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="PagerTagHelper"/> class: the utilities the pager,
/// at the foot of its card or at its head, and each of its parts get, that a class the view wrote is kept and the
/// attribute taken away, and that a part the pager does not have is refused.
/// </summary>
[TestClass]
public sealed class PagerTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the pager gives the part its attribute names that part's own utilities, and gives the
    /// pager at the foot of its card its utilities when the attribute has no value.
    /// </summary>
    /// <param name="part">
    /// The part the attribute names, or <see langword="null"/> for an attribute with no value.
    /// </param>
    /// <param name="utility">A utility that belongs to that part alone.</param>
    [TestMethod]
    [DataRow(null, "border-t", DisplayName = "Pager, at the foot, its line above it")]
    [DataRow(null, "grid-cols-[1fr_auto_1fr]", DisplayName = "Pager, in three columns")]
    [DataRow(
        null,
        "@max-xl:[grid-template-areas:'summary_size'_'pages_pages']",
        DisplayName = "Pager, on two lines on a narrow card")]
    [DataRow("head", "border-b", DisplayName = "Pager, at the head, its line below it")]
    [DataRow("summary", "[grid-area:summary]", DisplayName = "Range, at the left")]
    [DataRow("summary", "text-fg-muted", DisplayName = "Range, muted")]
    [DataRow("pages", "[grid-area:pages]", DisplayName = "Previous and Next, in the middle")]
    [DataRow("pages", "@max-xl:justify-self-center", DisplayName = "Previous and Next, centered on a narrow card")]
    [DataRow("pages", "@max-xl:mt-3", DisplayName = "Previous and Next, 12px below the first line")]
    [DataRow("compact", "justify-between", DisplayName = "Compact, the range and the arrows at the ends of one line")]
    [DataRow("numbers", "@max-xl:order-last", DisplayName = "Numbers, on a line of their own on a narrow card")]
    [DataRow("number", "aria-[current=page]:bg-accent-subtle", DisplayName = "Number, the current one filled")]
    [DataRow("number", "min-w-8", DisplayName = "Number, 32px wide")]
    [DataRow("gap", "min-w-8", DisplayName = "Gap, as wide as a number")]
    [DataRow("label", "@max-xl:sr-only", DisplayName = "Label, out of sight on a narrow card")]
    [DataRow("size", "justify-self-end", DisplayName = "Rows per page, at the right")]
    [DataRow("size", "[&>select]:tabular-nums", DisplayName = "Rows per page, in figures of equal width")]
    public void Process_PartNamed_AddsThePartsUtilities(string? part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part is null
            ? new TagHelperAttribute("pager")
            : new TagHelperAttribute("pager", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new PagerTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a pager with no value is drawn at the foot of its card, not at its head, keeps the
    /// class the view gave it, and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_DrawsThePagerAtTheFootAndKeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("pager");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "mt-4");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new PagerTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool foot = classes.Contains("border-t");
        bool kept = classes.Contains("mt-4");
        bool head = classes.Contains("border-b");
        bool attributeLeft = output.Attributes.ContainsName("pager");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false, false),
            (foot, kept, head, attributeLeft),
            "The pager should be drawn at the foot, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a part the pager does not have is refused rather than drawn as some other part.
    /// </summary>
    [TestMethod]
    public void Process_UnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("pager", new HtmlString("sidebar"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new PagerTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A part the pager does not have should be refused.");
    }

    #endregion Public Methods
}
