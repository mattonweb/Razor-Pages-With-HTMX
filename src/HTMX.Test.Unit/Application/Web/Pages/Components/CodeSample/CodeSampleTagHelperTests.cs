namespace HTMX.Test.Unit.Application.Web.Pages.Components.CodeSample;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.CodeSample;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="CodeSampleTagHelper"/> class: the utilities each
/// part gets, the attributes the script and assistive technology read, and that a part the code sample does not have
/// is refused.
/// </summary>
[TestClass]
public sealed class CodeSampleTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each part gets its utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the frame.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "bg-page", DisplayName = "The frame, the page's background")]
    [DataRow("", "min-w-0", DisplayName = "The frame, no wider than its place")]
    [DataRow("head", "border-b", DisplayName = "The head, over a line")]
    [DataRow("head", "text-xs", DisplayName = "The head, small")]
    [DataRow("title", "mr-auto", DisplayName = "The title, taking the room Copy leaves")]
    [DataRow("code", "overflow-x-auto", DisplayName = "The lines, scrolling sideways")]
    [DataRow("code", "font-mono", DisplayName = "The lines, in monospace")]
    [DataRow("lines", "min-w-full", DisplayName = "The code, at least as wide as the frame")]
    [DataRow("line", "whitespace-pre", DisplayName = "A line, its spaces kept")]
    [DataRow("marked", "bg-accent-subtle", DisplayName = "A marked line, on the accent's soft color")]
    [DataRow("marked", "border-l-2", DisplayName = "A marked line, a border at its start")]
    [DataRow("prompt", "w-[3ch]", DisplayName = "A prompt, 3 characters wide")]
    [DataRow("prompt", "select-none", DisplayName = "A prompt, not selected")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new CodeSampleTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that each part carries the attribute the script or assistive technology reads.
    /// </summary>
    /// <param name="part">The part, or an empty name for the frame.</param>
    /// <param name="name">The attribute it should carry.</param>
    /// <param name="value">The attribute's value.</param>
    [TestMethod]
    [DataRow("", "data-code-sample", "", DisplayName = "The frame, found by the script")]
    [DataRow("line", "data-code-line", "", DisplayName = "A line, found by the script")]
    [DataRow("marked", "data-code-line", "", DisplayName = "A marked line, found by the script")]
    [DataRow("prompt", "data-prompt", "", DisplayName = "A prompt, left out by the script")]
    [DataRow("prompt", "aria-hidden", "true", DisplayName = "A prompt, hidden")]
    [DataRow("status", "role", "status", DisplayName = "The status, read out")]
    [DataRow("code", "role", "region", DisplayName = "The lines, a region")]
    [DataRow("code", "tabindex", "0", DisplayName = "The lines, taking the keyboard")]
    [DataRow("field", "data-code-sample", "", DisplayName = "A field to copy, found by the script")]
    [DataRow("value", "data-code-value", "", DisplayName = "Its control, found by the script")]
    public void Process_APart_CarriesItsAttribute(string part, string name, string value)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new CodeSampleTagHelper(), attribute);
        string? said = output.Attributes.TryGetAttribute(name, out TagHelperAttribute? found)
            ? found.Value?.ToString()
            : null;

        // Assert (Then)
        Assert.AreEqual(
            value,
            said,
            $"The part should carry {name}=\"{value}\".");
    }

    /// <summary>
    /// Unit test to verify that a part the code sample does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("copy");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new CodeSampleTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A code sample has no part named copy, so it should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the code-sample attribute for a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the frame.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("code-sample")
            : new TagHelperAttribute("code-sample", new HtmlString(part));
    }

    #endregion Private Methods
}
