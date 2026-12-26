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
/// avatar gets, in each size and in a group, and that a kind or a size the avatar does not have is refused.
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
    /// Unit test to verify that each size and kind gets its utilities.
    /// </summary>
    /// <param name="kind">The kind, or an empty name for a person.</param>
    /// <param name="size">The size, or <see langword="null"/> for none.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "small", "size-6", DisplayName = "Small, 24px")]
    [DataRow("", "medium", "size-8", DisplayName = "Medium, by name")]
    [DataRow("", "large", "size-12", DisplayName = "Large, 48px")]
    [DataRow("", "large", "text-lg", DisplayName = "Large, its initials larger")]
    [DataRow("group", null, "[&>li+li]:-ml-1", DisplayName = "A group, 4px over one another")]
    [DataRow("group", null, "[&>li>*]:ring-surface", DisplayName = "A group, each ringed in the surface")]
    [DataRow("more", null, "bg-neutral-subtle", DisplayName = "How many more, in neutral")]
    [DataRow("more", "small", "size-6", DisplayName = "How many more, small")]
    public void Process_ASizeOrKind_AddsItsUtilities(string kind, string? size, string utility)
    {
        // Arrange (Given)
        AvatarTagHelper avatar = new AvatarTagHelper { Size = size };
        TagHelperAttribute attribute = new TagHelperAttribute("avatar", new HtmlString(kind));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(avatar, attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The avatar should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a kind or a size the avatar does not have, or a size on a group, is refused rather than
    /// drawn.
    /// </summary>
    /// <param name="kind">The kind, or an empty name for a person.</param>
    /// <param name="size">The size, or <see langword="null"/> for none.</param>
    [TestMethod]
    [DataRow("small", null, DisplayName = "A kind it does not have")]
    [DataRow("", "huge", DisplayName = "A size it does not have")]
    [DataRow("group", "small", DisplayName = "A size on a group")]
    public void Process_AnUnknownKindOrSize_ThrowsInvalidOperationException(string kind, string? size)
    {
        // Arrange (Given)
        AvatarTagHelper avatar = new AvatarTagHelper { Size = size };
        TagHelperAttribute attribute = new TagHelperAttribute("avatar", new HtmlString(kind));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(avatar, attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "An avatar has no such kind or size, so it should be refused.");
    }

    #endregion Public Methods
}
