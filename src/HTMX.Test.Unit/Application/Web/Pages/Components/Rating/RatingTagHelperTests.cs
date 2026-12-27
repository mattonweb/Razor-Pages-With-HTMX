namespace HTMX.Test.Unit.Application.Web.Pages.Components.Rating;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Rating;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="RatingTagHelper"/> class: the utilities the row,
/// its stars and a score shown get, and that a part the rating does not have is refused.
/// </summary>
[TestClass]
public sealed class RatingTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the row and each part get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the row.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "group/rating", DisplayName = "The row, the group its stars answer to")]
    [DataRow("", "gap-1", DisplayName = "The row, its stars 4px apart")]
    [DataRow("star", "[&>svg]:size-6", DisplayName = "A star, 24px")]
    [DataRow("star", "group-has-[:checked]/rating:[&>svg]:fill-current", DisplayName = "A star, filled once chosen")]
    [DataRow("star", "[input:checked+label~&]:[&>svg]:fill-none!", DisplayName = "A star after the chosen, an outline")]
    [DataRow("star", "[input:focus-visible+&]:outline-2", DisplayName = "A star, ringed for its radio's focus")]
    [DataRow("shown", "[&_svg]:size-5", DisplayName = "A score shown, in 20px stars")]
    [DataRow("on", "[&>svg]:fill-current", DisplayName = "A star shown, filled")]
    [DataRow("off", "text-icon", DisplayName = "A star shown, an outline")]
    [DataRow("half", "[&>svg+svg]:[clip-path:inset(0_50%_0_0)]", DisplayName = "A star shown, half filled")]
    [DataRow("line", "gap-2", DisplayName = "The line around the stars and what follows")]
    [DataRow("score", "tabular-nums", DisplayName = "The score, in figures of equal width")]
    [DataRow("count", "text-fg-muted", DisplayName = "How many gave one, muted")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("rating")
            : new TagHelperAttribute("rating", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new RatingTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the rating does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("rating", new HtmlString("quarter"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new RatingTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A rating draws whole and half stars, so quarter should be refused.");
    }

    #endregion Public Methods
}
