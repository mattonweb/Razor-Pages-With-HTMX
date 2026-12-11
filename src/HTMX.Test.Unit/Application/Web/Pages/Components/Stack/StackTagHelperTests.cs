namespace HTMX.Test.Unit.Application.Web.Pages.Components.Stack;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Stack;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="StackTagHelper"/> class: the utilities the holder
/// and the two edges get, that the edges are hidden from assistive technology, and that a part the stack does not have
/// is refused.
/// </summary>
[TestClass]
public sealed class StackTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the holder and each edge get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the holder.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "my-4", DisplayName = "The holder, 16px from the cards around it")]
    [DataRow("second", "h-2", DisplayName = "The second edge, 8px high")]
    [DataRow("second", "mx-2", DisplayName = "The second edge, 8px narrower at each side")]
    [DataRow("second", "border-t-0", DisplayName = "The second edge, open at its top")]
    [DataRow("second", "rounded-b-lg", DisplayName = "The second edge, rounded at its bottom")]
    [DataRow("third", "mx-4", DisplayName = "The third edge, 16px narrower at each side")]
    [DataRow("third", "border-line", DisplayName = "The third edge, drawn by its border")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new StackTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the edges are hidden from assistive technology, and the holder is not.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the holder.</param>
    /// <param name="hidden">Whether it should be hidden.</param>
    [TestMethod]
    [DataRow("", false, DisplayName = "The holder, read")]
    [DataRow("second", true, DisplayName = "The second edge, hidden")]
    [DataRow("third", true, DisplayName = "The third edge, hidden")]
    public void Process_APart_IsHiddenOnlyWhenItIsAnEdge(string part, bool hidden)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new StackTagHelper(), attribute);
        bool said = output.Attributes.TryGetAttribute("aria-hidden", out TagHelperAttribute? value)
            && value.Value?.ToString() == "true";

        // Assert (Then)
        Assert.AreEqual(
            hidden,
            said,
            "Only the edges should be hidden from assistive technology.");
    }

    /// <summary>
    /// Unit test to verify that a part the stack does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("fourth");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new StackTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A stack's parts are second and third, so fourth should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the stack attribute for a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the holder.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("stack")
            : new TagHelperAttribute("stack", new HtmlString(part));
    }

    #endregion Private Methods
}
