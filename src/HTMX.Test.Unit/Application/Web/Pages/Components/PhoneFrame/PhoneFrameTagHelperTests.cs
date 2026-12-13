namespace HTMX.Test.Unit.Application.Web.Pages.Components.PhoneFrame;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.PhoneFrame;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="PhoneFrameTagHelper"/> class: the utilities each
/// part gets, that the speaker is hidden from assistive technology, and that a part the phone frame does not have
/// is refused.
/// </summary>
[TestClass]
public sealed class PhoneFrameTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each part gets its utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the frame.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "min-w-0", DisplayName = "The frame, no wider than its place")]
    [DataRow("", "justify-items-center", DisplayName = "The frame, the body centered")]
    [DataRow("body", "max-w-72", DisplayName = "The body, 288px at most")]
    [DataRow("body", "rounded-3xl", DisplayName = "The body, 24px corners")]
    [DataRow("body", "shadow-card", DisplayName = "The body, a card's shadow")]
    [DataRow("speaker", "w-12", DisplayName = "The speaker, 48px wide")]
    [DataRow("speaker", "border-2", DisplayName = "The speaker, a line forced colors keep")]
    [DataRow("screen", "min-h-100", DisplayName = "The screen, 400px high at least")]
    [DataRow("screen", "overflow-hidden", DisplayName = "The screen, clipping at its corners")]
    [DataRow("caption", "text-center", DisplayName = "The caption, centered")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new PhoneFrameTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the speaker is hidden from assistive technology, and the screen is not.
    /// </summary>
    /// <param name="part">The part.</param>
    /// <param name="hidden">Whether it should be hidden.</param>
    [TestMethod]
    [DataRow("speaker", true, DisplayName = "The speaker, hidden")]
    [DataRow("screen", false, DisplayName = "The screen, read")]
    public void Process_APart_IsHiddenOnlyWhenItDecorates(string part, bool hidden)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new PhoneFrameTagHelper(), attribute);
        bool said = output.Attributes.TryGetAttribute("aria-hidden", out TagHelperAttribute? value)
            && value.Value?.ToString() == "true";

        // Assert (Then)
        Assert.AreEqual(
            hidden,
            said,
            "Only the speaker should be hidden from assistive technology.");
    }

    /// <summary>
    /// Unit test to verify that a part the phone frame does not have is refused rather than drawn.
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
            ComponentRuns.Process(new PhoneFrameTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A phone frame has no part named tab, so it should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the phone-frame attribute for a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the frame.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("phone-frame")
            : new TagHelperAttribute("phone-frame", new HtmlString(part));
    }

    #endregion Private Methods
}
