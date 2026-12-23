namespace HTMX.Test.Unit.Application.Web.Pages.Components.FileInput;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.FileInput;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="FileInputTagHelper"/> class: the utilities the
/// file input and its button get, and that a part is refused, since it has none.
/// </summary>
[TestClass]
public sealed class FileInputTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the file input gets its utilities, and its button those of the brand's.
    /// </summary>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("pl-0", DisplayName = "No padding before the button")]
    [DataRow("file:font-semibold", DisplayName = "The button, its label semibold")]
    [DataRow("file:border-r", DisplayName = "The button, a line at its right")]
    [DataRow("disabled:file:text-fg-disabled", DisplayName = "The button, disabled")]
    public void Process_TheInput_AddsItsUtilities(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("file-input");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new FileInputTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The file input should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part, which the file input has none of, is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_APart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("file-input", new HtmlString("button"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new FileInputTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A file input has no parts, so button should be refused.");
    }

    #endregion Public Methods
}
