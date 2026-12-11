namespace HTMX.Test.Unit.Application.Web.Pages.Components.Countdown;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Countdown;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="CountdownTagHelper"/> class: the utilities each
/// kind of countdown gets, that either is a timer, how it writes its minutes and seconds, and that a kind the countdown
/// does not have is refused.
/// </summary>
[TestClass]
public sealed class CountdownTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that each kind of countdown gets its utilities and is a timer.
    /// </summary>
    /// <param name="part">The kind, as the view names it, or an empty name for one in a line of text.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "tabular-nums", DisplayName = "Inline, in figures of equal width")]
    [DataRow("", "font-semibold", DisplayName = "Inline, semibold")]
    [DataRow("large", "text-2xl", DisplayName = "Large, at the page title's size")]
    [DataRow("large", "tabular-nums", DisplayName = "Large, in figures of equal width")]
    public void Process_AKind_AddsItsUtilitiesAsATimer(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("countdown")
            : new TagHelperAttribute("countdown", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new CountdownTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);
        string? role = output.Attributes["role"]?.Value?.ToString();

        // Assert (Then)
        Assert.AreEqual(
            (true, "timer"),
            (added, role),
            $"The countdown should have the utility {utility} and be a timer.");
    }

    /// <summary>
    /// Unit test to verify that a number of seconds is written as minutes and seconds, two digits each.
    /// </summary>
    /// <param name="seconds">The seconds left.</param>
    /// <param name="clock">How the countdown should write them.</param>
    [TestMethod]
    [DataRow(60, "01:00", DisplayName = "A minute")]
    [DataRow(59, "00:59", DisplayName = "Under a minute")]
    [DataRow(605, "10:05", DisplayName = "Over ten minutes")]
    [DataRow(0, "00:00", DisplayName = "None")]
    [DataRow(-3, "00:00", DisplayName = "Fewer than none")]
    public void ClockOf_Seconds_WritesMinutesAndSeconds(int seconds, string clock)
    {
        // Arrange (Given)
        int left = seconds;

        // Act (When)
        string written = CountdownTagHelper.ClockOf(left);

        // Assert (Then)
        Assert.AreEqual(
            clock,
            written,
            "The countdown should write minutes and seconds, two digits each.");
    }

    /// <summary>
    /// Unit test to verify that a kind the countdown does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownKind_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("countdown", new HtmlString("flip"));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new CountdownTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A countdown's only kind is large, so flip should be refused.");
    }

    #endregion Public Methods
}
