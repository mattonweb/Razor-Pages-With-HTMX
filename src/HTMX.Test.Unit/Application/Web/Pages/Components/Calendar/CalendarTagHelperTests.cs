namespace HTMX.Test.Unit.Application.Web.Pages.Components.Calendar;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Calendar;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="CalendarTagHelper"/> class: the utilities each part
/// gets, the attributes the application's script finds the days and today by, and that a part the calendar does not
/// have is refused.
/// </summary>
[TestClass]
public sealed class CalendarTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the holder and each part get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the holder.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "max-w-63", DisplayName = "The holder, 252px wide at most")]
    [DataRow("head", "justify-between", DisplayName = "The head, its buttons at the ends")]
    [DataRow("month", "font-semibold", DisplayName = "The month, semibold")]
    [DataRow("days", "table-fixed", DisplayName = "The days, columns of the same width")]
    [DataRow("weekday", "text-fg-muted", DisplayName = "A weekday, muted")]
    [DataRow("cell", "p-0.5", DisplayName = "A cell, its day 2px inside it")]
    [DataRow("day", "max-w-8", DisplayName = "A day, 32px at most")]
    [DataRow("day", "aspect-square", DisplayName = "A day, square")]
    [DataRow("day", "aria-[current=date]:bg-accent-fill", DisplayName = "A day chosen, the accent's fill")]
    [DataRow("day", "forced-colors:aria-[current=date]:bg-[color:Highlight]", DisplayName = "A day chosen, forced")]
    [DataRow("today", "border-accent", DisplayName = "Today, an accent border")]
    [DataRow("between", "bg-accent-subtle", DisplayName = "A day inside a range, washed")]
    [DataRow("between", "forced-colors:border-[color:Highlight]", DisplayName = "A day inside a range, forced")]
    [DataRow("unavailable", "text-fg-disabled", DisplayName = "A day that cannot be chosen, disabled")]
    [DataRow("unavailable", "forced-colors:text-[color:GrayText]", DisplayName = "A day that cannot be chosen, gray")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new CalendarTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that the table of days and today's link carry the attributes the script finds them by, and
    /// no other part does.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the holder.</param>
    /// <param name="hook">The attribute it should carry, or an empty name for none.</param>
    [TestMethod]
    [DataRow("", "", DisplayName = "The holder, none")]
    [DataRow("days", "data-calendar-days", DisplayName = "The days, data-calendar-days")]
    [DataRow("day", "", DisplayName = "A day, none")]
    [DataRow("today", "data-today", DisplayName = "Today, data-today")]
    public void Process_APart_AddsTheScriptsHookOnlyWhereNeeded(string part, string hook)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute(part);

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new CalendarTagHelper(), attribute);
        string hooks = string.Join(
            ",",
            output.Attributes
                .Select(static added => added.Name)
                .Where(static name => name.StartsWith("data-", StringComparison.Ordinal)));

        // Assert (Then)
        Assert.AreEqual(
            hook,
            hooks,
            "Only the days and today should carry the script's hook.");
    }

    /// <summary>
    /// Unit test to verify that a part the calendar does not have is refused rather than drawn.
    /// </summary>
    [TestMethod]
    public void Process_AnUnknownPart_ThrowsInvalidOperationException()
    {
        // Arrange (Given)
        TagHelperAttribute attribute = Attribute("week");
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(new CalendarTagHelper(), attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A calendar has no part named week, so it should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes the calendar attribute for a part.
    /// </summary>
    /// <param name="part">The part, or an empty name for the holder.</param>
    /// <returns>The attribute.</returns>
    private static TagHelperAttribute Attribute(string part)
    {
        return part.Length == 0
            ? new TagHelperAttribute("calendar")
            : new TagHelperAttribute("calendar", new HtmlString(part));
    }

    #endregion Private Methods
}
