namespace HTMX.Test.Unit.Application.Web.Pages.Components.Related;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Related;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="RelatedTagHelper"/> class: the utilities a
/// related-record link gets, and an archived record's, that an empty value draws a record that is not archived, that a
/// class the view wrote is kept and the attribute taken away, and that a look the link does not have is refused.
/// </summary>
[TestClass]
public sealed class RelatedTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a link gets the utilities of its look: a record's when the attribute has no value, and
    /// an archived record's when it says <c>archived</c>.
    /// </summary>
    /// <param name="look">
    /// The look the attribute names, or <see langword="null"/> for an attribute with no value.
    /// </param>
    /// <param name="utility">One of that look's utilities.</param>
    [TestMethod]
    [DataRow(null, "inline-flex", DisplayName = "A record, its icon and name side by side")]
    [DataRow(null, "items-baseline", DisplayName = "A record, its name on the baseline of the words around it")]
    [DataRow(null, "[&>svg]:self-center", DisplayName = "A record, its icon centered on its name")]
    [DataRow(null, "gap-1", DisplayName = "A record, its icon 4px before its name")]
    [DataRow(null, "no-underline", DisplayName = "A record, not underlined in a sentence")]
    [DataRow(null, "hover:underline", DisplayName = "A record, underlined under the pointer")]
    [DataRow("archived", "gap-1", DisplayName = "An archived record, its icon 4px before its name")]
    [DataRow("archived", "no-underline", DisplayName = "An archived record, not underlined in a sentence")]
    [DataRow("archived", "hover:underline", DisplayName = "An archived record, still a link under the pointer")]
    [DataRow("archived", "text-fg-muted", DisplayName = "An archived record, muted")]
    public void Process_LookNamed_AddsTheLooksUtilities(string? look, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = look is null
            ? new TagHelperAttribute("related")
            : new TagHelperAttribute("related", new HtmlString(look));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new RelatedTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The link should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that an attribute with an empty value, as a view writes for a record that is not archived
    /// when it chooses as it draws, draws a record's link, not muted.
    /// </summary>
    [TestMethod]
    public void Process_EmptyValue_DrawsARecordNotArchived()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("related", string.Empty);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new RelatedTagHelper(), attribute);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool related = classes.Contains("gap-1");
        bool muted = classes.Contains("text-fg-muted");

        // Assert (Then)
        Assert.AreEqual(
            (true, false),
            (related, muted),
            "An empty value should draw a record's link that is not muted.");
    }

    /// <summary>
    /// Unit test to verify that the link keeps the class the view gave it and leaves its attribute out of the page.
    /// </summary>
    [TestMethod]
    public void Process_NoValue_KeepsTheViewsClass()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("related");
        TagHelperAttribute viewClass = new TagHelperAttribute("class", "ml-2");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new RelatedTagHelper(), attribute, viewClass);
        string[] classes = ComponentRuns.ClassesOf(output);
        bool drawn = classes.Contains("gap-1");
        bool kept = classes.Contains("ml-2");
        bool attributeLeft = output.Attributes.ContainsName("related");

        // Assert (Then)
        Assert.AreEqual(
            (true, true, false),
            (drawn, kept, attributeLeft),
            "The link should be drawn, keep the view's class, and lose its attribute.");
    }

    /// <summary>
    /// Unit test to verify that a look the link does not have is refused rather than drawn as a record's.
    /// </summary>
    [TestMethod]
    public void Process_UnknownLook_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("related", new HtmlString("deleted"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new RelatedTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A look the link does not have should be refused.");
    }

    #endregion Public Methods
}
