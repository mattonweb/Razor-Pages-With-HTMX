namespace HTMX.Test.Unit.Application.Web.Pages.Components.Otp;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Otp;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="OtpTagHelper"/> class: the utilities the row of
/// boxes, each box and the input get, the attributes the boxes and the input carry, and that a part the field does
/// not have is refused.
/// </summary>
[TestClass]
public sealed class OtpTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the holder and each part get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the holder.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "w-fit", DisplayName = "The row, as wide as its boxes")]
    [DataRow("", "auto-cols-[2ch]", DisplayName = "The row, each box two digits wide")]
    [DataRow("", "gap-[0.5ch]", DisplayName = "The row, its boxes half a digit apart")]
    [DataRow("", "has-focus-visible:outline-2", DisplayName = "The row, with the focus ring round it")]
    [DataRow("", "has-focus-visible:[&>span]:border-accent", DisplayName = "The row, its boxes accent when focused")]
    [DataRow("", "[&:has([aria-invalid=true])>span]:border-danger!", DisplayName = "The row, boxes danger if invalid")]
    [DataRow("box", "h-12", DisplayName = "A box, 48px high")]
    [DataRow("box", "border-line-input", DisplayName = "A box, in a form control's border")]
    [DataRow("field", "absolute!", DisplayName = "The input, over the boxes")]
    [DataRow("field", "tracking-[1.5ch]!", DisplayName = "The input, a digit to each box")]
    [DataRow("field", "ps-[0.5ch]!", DisplayName = "The input, its first digit in the middle of its box")]
    [DataRow("field", "bg-transparent!", DisplayName = "The input, the boxes showing through")]
    [DataRow("field", "outline-none!", DisplayName = "The input, the row having the ring")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new OtpTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that only the boxes are hidden from assistive technology, and only the input carries the
    /// attribute the script finds it by.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the holder.</param>
    /// <param name="hidden">Whether the part should be hidden.</param>
    /// <param name="hooked">Whether the part should carry <c>data-otp-field</c>.</param>
    [TestMethod]
    [DataRow("", false, false, DisplayName = "The row, neither")]
    [DataRow("box", true, false, DisplayName = "A box, hidden")]
    [DataRow("field", false, true, DisplayName = "The input, found by the script")]
    public void Process_APart_AddsItsAttributes(string part, bool hidden, bool hooked)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new OtpTagHelper(), attribute);
        bool said = output.Attributes.TryGetAttribute("aria-hidden", out TagHelperAttribute? value)
            && value.Value?.ToString() == "true";
        bool found = output.Attributes.ContainsName("data-otp-field");

        // Assert (Then)
        Assert.AreEqual(
            (hidden, hooked),
            (said, found),
            "Only the boxes should be hidden, and only the input carry data-otp-field.");
    }

    /// <summary>
    /// Unit test to verify that a part the field does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("digit");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new OtpTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A one-time code field's parts are box and field, so digit should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the attribute that names a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the holder.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("otp")
            : new TagHelperAttribute("otp", new HtmlString(part));
    }

    #endregion Private Methods
}
