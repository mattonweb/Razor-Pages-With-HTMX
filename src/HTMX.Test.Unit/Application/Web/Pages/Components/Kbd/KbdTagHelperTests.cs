namespace HTMX.Test.Unit.Application.Web.Pages.Components.Kbd;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Kbd;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="KbdTagHelper"/> class: the utilities a key and a
/// combination of keys get, and that a part the kbd does not have is refused.
/// </summary>
[TestClass]
public sealed class KbdTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a key and a combination get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for one key.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "font-mono", DisplayName = "A key, in the monospaced font")]
    [DataRow("", "border-b-2", DisplayName = "A key, its bottom border thicker")]
    [DataRow("", "min-w-5", DisplayName = "A key, at least 20px wide")]
    [DataRow("", "rounded-sm", DisplayName = "A key, its small radius")]
    [DataRow("keys", "gap-1", DisplayName = "A combination, its keys 4px apart")]
    [DataRow("keys", "font-sans", DisplayName = "A combination, its plus in the body font")]
    [DataRow("keys", "text-fg-muted", DisplayName = "A combination, its plus muted")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("kbd")
            : new TagHelperAttribute("kbd", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new KbdTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the kbd does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("kbd", new HtmlString("large"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new KbdTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A kbd's only part is keys, so large should be refused.");
    }

    #endregion Public Methods
}
