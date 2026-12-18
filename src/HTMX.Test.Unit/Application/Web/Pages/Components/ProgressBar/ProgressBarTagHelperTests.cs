namespace HTMX.Test.Unit.Application.Web.Pages.Components.ProgressBar;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.ProgressBar;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ProgressBarTagHelper"/> class: the utilities a
/// progress bar's track and the part done get, and that a part the progress bar does not have is refused.
/// </summary>
[TestClass]
public sealed class ProgressBarTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a progress bar gets its utilities.
    /// </summary>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("h-2", DisplayName = "The track, 8px high")]
    [DataRow("w-full", DisplayName = "The track, as wide as its field")]
    [DataRow("rounded-full", DisplayName = "The track, fully rounded")]
    [DataRow("appearance-none", DisplayName = "The track, free of the browser's own look")]
    [DataRow("bg-neutral-line", DisplayName = "The track, in the neutral line")]
    [DataRow("[&::-webkit-progress-value]:bg-accent", DisplayName = "The part done in Edge, in the accent")]
    [DataRow("[&::-moz-progress-bar]:bg-accent", DisplayName = "The part done in Firefox, in the accent")]
    [DataRow("forced-colors:border", DisplayName = "The track's border in forced colors")]
    [DataRow(
        "forced-colors:[&::-webkit-progress-value]:bg-[color:Highlight]",
        DisplayName = "The part done in Edge, the highlight in forced colors")]
    [DataRow(
        "forced-colors:[&::-moz-progress-bar]:bg-[color:Highlight]",
        DisplayName = "The part done in Firefox, the highlight in forced colors")]
    public void Process_TheBar_AddsItsUtilities(string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("progress-bar");

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new ProgressBarTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The progress bar should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part the progress bar does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("progress-bar", new HtmlString("small"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new ProgressBarTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A progress bar has no parts or kinds, so small should be refused.");
    }

    #endregion Public Methods
}
