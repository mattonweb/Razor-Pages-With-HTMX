namespace HTMX.Test.Unit.Application.Web.Pages.Components.Avatar;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Avatar;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="AvatarTagHelper"/> class: the utilities an
/// avatar gets, and that a part the avatar does not have is refused.
/// </summary>
[TestClass]
public sealed class AvatarTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that an avatar gets its utilities.
    /// </summary>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("size-8", DisplayName = "A circle 32px across")]
    [DataRow("rounded-full", DisplayName = "Round")]
    [DataRow("bg-brand-subtle", DisplayName = "In the brand's subtle color")]
    [DataRow("text-brand-text", DisplayName = "Its initials in the brand's text color")]
    [DataRow("text-xs", DisplayName = "Its initials small")]
    [DataRow("font-semibold", DisplayName = "Its initials semibold")]
    [DataRow("uppercase", DisplayName = "Its initials in capitals")]
    [DataRow("forced-colors:border", DisplayName = "A border in forced colors")]
    public void Process_TheAvatar_AddsItsUtilities(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("avatar");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new AvatarTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The avatar should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the avatar does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("avatar", new HtmlString("small"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new AvatarTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "An avatar has no parts or kinds, so small should be refused.");
    }

    #endregion Public Methods
}
