namespace HTMX.Test.Unit.Application.Web.Pages.Components.EventCalendar;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.EventCalendar;
using HTMX.Test.Unit.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="EventCalendarTagHelper"/> class: the utilities the
/// calendar, its parts and a line's tones get, and that a part or a tone it does not have is refused.
/// </summary>
[TestClass]
public sealed class EventCalendarTagHelperTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the calendar and each of its parts get their utilities.
    /// </summary>
    /// <param name="part">The part, as the view names it, or an empty name for the calendar itself.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("", "@container", DisplayName = "The calendar, whose own width decides")]
    [DataRow("head", "flex-wrap", DisplayName = "The head, wrapping")]
    [DataRow("month", "text-lg", DisplayName = "The month, large")]
    [DataRow("note", "text-fg-muted", DisplayName = "The note, muted")]
    [DataRow("moves", "ml-auto", DisplayName = "The moves, at the right")]
    [DataRow("filters", "border-t", DisplayName = "The filters, a line above")]
    [DataRow("weekdays", "hidden", DisplayName = "The weekdays, not in the list")]
    [DataRow("weekdays", "@xl:grid", DisplayName = "The weekdays, over the month's columns")]
    [DataRow("days", "@xl:grid-cols-7", DisplayName = "The days, seven columns")]
    [DataRow("day", "@xl:min-h-30", DisplayName = "A day, a cell of the month")]
    [DataRow("empty", "hidden", DisplayName = "An empty day, not in the list")]
    [DataRow("empty", "@xl:block", DisplayName = "An empty day, in the month")]
    [DataRow("outside", "hidden", DisplayName = "Another month's day, not in the list")]
    [DataRow("outside", "bg-page", DisplayName = "Another month's day, on the page's color")]
    [DataRow("date", "@xl:text-xs", DisplayName = "A date, small in the month")]
    [DataRow("today", "text-accent", DisplayName = "Today's date, the accent")]
    [DataRow("number", "@xl:inline-flex", DisplayName = "The number, in the month")]
    [DataRow("today-number", "bg-accent-fill", DisplayName = "Today's number, on the accent")]
    [DataRow("today-number", "forced-colors:bg-[color:Highlight]", DisplayName = "Today's number, in forced colors")]
    [DataRow("name", "@xl:hidden", DisplayName = "The day's name, in the list")]
    [DataRow("lines", "list-none", DisplayName = "The lines, no bullets")]
    [DataRow("item", "min-w-0", DisplayName = "An item, as narrow as its column")]
    [DataRow("extra", "@xl:hidden", DisplayName = "An item past the last line, not in the month")]
    [DataRow("line", "min-h-control", DisplayName = "A line, as high as a control in the list")]
    [DataRow("line", "@xl:h-6", DisplayName = "A line, 24px in the month")]
    [DataRow("line", "aria-[current=true]:border-accent", DisplayName = "The open line, the accent's border")]
    [DataRow("line", "bg-neutral-subtle", DisplayName = "A line with no tone, neutral")]
    [DataRow("time", "@xl:@max-3xl:sr-only", DisplayName = "The time, read out where a month has no room")]
    [DataRow("title", "@xl:truncate", DisplayName = "The title, cut short in the month")]
    [DataRow("add", "size-6", DisplayName = "The link that adds an event, 24px")]
    [DataRow("more", "@xl:flex", DisplayName = "The link to the rest, in the month")]
    public void Process_APart_AddsItsUtilities(string part, string utility)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = part.Length == 0
            ? new TagHelperAttribute("event-calendar")
            : new TagHelperAttribute("event-calendar", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new EventCalendarTagHelper(), attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The part should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that an item inside a day does not become a container, whose width would then decide its
    /// lines' layout instead of the calendar's.
    /// </summary>
    /// <param name="part">The part, as the view names it.</param>
    [TestMethod]
    [DataRow("item", DisplayName = "An item")]
    [DataRow("extra", DisplayName = "An item past the last line")]
    [DataRow("lines", DisplayName = "The list of lines")]
    [DataRow("day", DisplayName = "A day")]
    public void Process_APartInADay_IsNotAContainer(string part)
    {
        // Arrange (Given)
        TagHelperAttribute attribute = new TagHelperAttribute("event-calendar", new HtmlString(part));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(new EventCalendarTagHelper(), attribute);
        bool container = ComponentRuns.ClassesOf(output).Contains("@container");

        // Assert (Then)
        Assert.IsFalse(
            container,
            "Only the calendar itself should be the container.");
    }

    /// <summary>
    /// Unit test to verify that each tone gives a line its color.
    /// </summary>
    /// <param name="tone">The tone, as the view names it.</param>
    /// <param name="utility">One of its utilities.</param>
    [TestMethod]
    [DataRow("info", "bg-info-subtle", DisplayName = "Info")]
    [DataRow("success", "bg-success-subtle", DisplayName = "Success")]
    [DataRow("warning", "bg-warning-subtle", DisplayName = "Warning")]
    [DataRow("danger", "bg-danger-subtle", DisplayName = "Danger")]
    [DataRow("brand", "bg-brand-subtle", DisplayName = "Brand")]
    [DataRow("neutral", "bg-neutral-subtle", DisplayName = "Neutral")]
    public void Process_AToneOnALine_AddsItsColor(string tone, string utility)
    {
        // Arrange (Given)
        EventCalendarTagHelper helper = new EventCalendarTagHelper { Tone = tone };
        TagHelperAttribute attribute = new TagHelperAttribute("event-calendar", new HtmlString("line"));

        // Act (When)
        TagHelperOutput output = ComponentRuns.Process(helper, attribute);
        bool added = ComponentRuns.ClassesOf(output).Contains(utility);

        // Assert (Then)
        Assert.IsTrue(
            added,
            $"The line should have the utility {utility}.");
    }

    /// <summary>
    /// Unit test to verify that a part or a tone there is not, and a tone on another part than a line, are refused.
    /// </summary>
    /// <param name="part">The part, as the view names it.</param>
    /// <param name="tone">The tone, or <see langword="null"/> for none.</param>
    [TestMethod]
    [DataRow("week", null, DisplayName = "A part there is not")]
    [DataRow("line", "purple", DisplayName = "A tone there is not")]
    [DataRow("day", "info", DisplayName = "A tone on a day")]
    public void Process_SomethingItDoesNotHave_ThrowsInvalidOperationException(string part, string? tone)
    {
        // Arrange (Given)
        EventCalendarTagHelper helper = new EventCalendarTagHelper { Tone = tone };
        TagHelperAttribute attribute = new TagHelperAttribute("event-calendar", new HtmlString(part));
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            ComponentRuns.Process(helper, attribute);
        }
        catch (InvalidOperationException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "It should be refused rather than drawn wrong.");
    }

    #endregion Public Methods
}
