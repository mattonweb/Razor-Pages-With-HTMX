namespace HTMX.Test.Unit.Application.Web.Pages.Components.DateField;

using System;
using System.Globalization;
using HTMX.Application.Web.Pages.Components.DateField;
using Microsoft.Extensions.Time.Testing;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Date field page, whose
/// two forms choose a day and a range of days, typed or pressed in a calendar.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Private Fields

    // The clock's time: December 12, 2026.
    private static readonly DateTimeOffset Now = new DateTimeOffset(2026, 12, 12, 9, 0, 0, TimeSpan.Zero);

    #endregion Private Fields

    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus only when HTMX loaded the page.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_AnyRequest_FocusesTheHeadingOnlyForHtmx(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet(visit: null, leave: null);

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that a day pressed in the calendar fills the input, says so, and has the answer replace the
    /// form, which closes the calendar and gives the keyboard to its button; and that a day past fills nothing.
    /// </summary>
    /// <param name="pick">The day pressed.</param>
    /// <param name="from">The day the input should hold, or <see langword="null"/>.</param>
    /// <param name="done">Whether the calendar should close.</param>
    [TestMethod]
    [DataRow("2026-12-12", "2026-12-12", true, DisplayName = "Today")]
    [DataRow("2027-11-30", "2027-11-30", true, DisplayName = "The last day there is")]
    [DataRow("2026-12-11", null, false, DisplayName = "Yesterday")]
    [DataRow("2027-12-01", null, false, DisplayName = "Past the last month")]
    public void OnGet_ADayPressed_FillsTheInputAndCloses(string pick, string? from, bool done)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Boosted);

        // Act (When)
        page.OnGet(new DateFieldInput { Pick = Day(pick) }, leave: null);
        string swap = page.Response.Headers["HX-Reswap"].ToString();

        // Assert (Then)
        Assert.AreEqual(
            (Day(from), done, done, done ? "outerHTML" : string.Empty),
            (page.Visit?.From, page.Visit?.Answer is not null, page.Visit?.OpenFocused, swap),
            "A day that can be chosen should fill the input and close the calendar.");
    }

    /// <summary>
    /// Unit test to verify that days pressed in the calendar start a range, end it, or start another.
    /// </summary>
    /// <param name="from">The first day before the press, or <see langword="null"/>.</param>
    /// <param name="to">The last day before the press, or <see langword="null"/>.</param>
    /// <param name="pick">The day pressed.</param>
    /// <param name="first">The first day after it.</param>
    /// <param name="last">The last day after it, or <see langword="null"/>.</param>
    [TestMethod]
    [DataRow(null, null, "2026-12-15", "2026-12-15", null, DisplayName = "The first press starts")]
    [DataRow("2026-12-15", null, "2026-12-18", "2026-12-15", "2026-12-18", DisplayName = "A later day ends")]
    [DataRow("2026-12-15", null, "2026-12-15", "2026-12-15", "2026-12-15", DisplayName = "The same day ends")]
    [DataRow("2026-12-15", null, "2026-12-14", "2026-12-14", null, DisplayName = "An earlier day starts again")]
    [DataRow("2026-12-15", "2026-12-18", "2026-12-20", "2026-12-20", null, DisplayName = "A third press starts again")]
    [DataRow("2020-02-29", null, "2026-12-20", "2026-12-20", null, DisplayName = "A first day past is dropped")]
    [DataRow("2026-12-15", null, "2026-12-01", "2026-12-15", null, DisplayName = "A day past changes nothing")]
    public void OnGet_ADayPressedInARange_StartsOrEndsIt(
        string? from, string? to, string pick, string first, string? last)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Boosted);
        DateFieldInput sent = new DateFieldInput { From = Day(from), To = Day(to), Pick = Day(pick) };

        // Act (When)
        page.OnGet(visit: null, sent);

        // Assert (Then)
        Assert.AreEqual(
            (Day(first), Day(last), last is not null),
            (page.TimeOff?.From, page.TimeOff?.To, page.TimeOff?.IsDone),
            "The press should start the range or end it, and only its end close the calendar.");
    }

    /// <summary>
    /// Unit test to verify that days typed are checked when the form is sent by its own button.
    /// </summary>
    /// <param name="from">The first day, or <see langword="null"/>.</param>
    /// <param name="to">The last day, or <see langword="null"/>.</param>
    /// <param name="refusal">Why they are refused, or <see langword="null"/>.</param>
    /// <param name="answer">What they come to, or <see langword="null"/>.</param>
    [TestMethod]
    [DataRow(null, "2026-12-18", "Choose the first day and the last.", null, DisplayName = "One missing")]
    [DataRow("2026-12-18", "2026-12-15", "The last day is before the first.", null, DisplayName = "Backwards")]
    [DataRow("2026-12-01", "2026-12-15", "Choose days from today to eleven months ahead.", null, DisplayName = "Past")]
    [DataRow("2026-12-15", "2026-12-15", null, "1 day off, Tuesday 15 December 2026.", DisplayName = "One day")]
    [DataRow("2026-12-15", "2026-12-18", null, "4 days off, until Friday 18 December 2026.", DisplayName = "Four days")]
    public void OnGet_ARangeChecked_CountsItsDaysOrSaysWhyNot(string? from, string? to, string? refusal, string? answer)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Boosted);
        DateFieldInput sent = new DateFieldInput { From = Day(from), To = Day(to), Check = true };

        // Act (When)
        page.OnGet(visit: null, sent);

        // Assert (Then)
        Assert.AreEqual(
            (refusal, answer),
            (page.TimeOff?.Refusal, page.TimeOff?.Answer),
            "The page should count the days, or say why it cannot.");
    }

    /// <summary>
    /// Unit test to verify that a visit typed is checked when the form is sent by its own button.
    /// </summary>
    /// <param name="from">The day, or <see langword="null"/>.</param>
    /// <param name="refusal">Why it is refused, or <see langword="null"/>.</param>
    [TestMethod]
    [DataRow(null, "Choose a day.", DisplayName = "None")]
    [DataRow("2026-12-01", "Choose a day from today to eleven months ahead.", DisplayName = "Past")]
    [DataRow("2026-12-15", null, DisplayName = "One that can be chosen")]
    public void OnGet_AVisitChecked_SaysWhetherItCanBe(string? from, string? refusal)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(HtmxRequest.Boosted);

        // Act (When)
        page.OnGet(new DateFieldInput { From = Day(from), Check = true }, leave: null);

        // Assert (Then)
        Assert.AreEqual(
            refusal,
            page.Visit?.Refusal,
            "The page should say why a day cannot be chosen, and nothing of one that can.");
    }

    /// <summary>
    /// Unit test to verify that the calendar shows the month asked for, the nearest there is, with its ends marked, and
    /// that only without HTMX does the button that opens it take the keyboard, since the page then loads with it
    /// closed.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="month">The month asked for.</param>
    /// <param name="shown">The month shown.</param>
    /// <param name="previous">Whether there is an earlier one.</param>
    /// <param name="next">Whether there is a later one.</param>
    /// <param name="focused">Whether the button should take the keyboard.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.Boosted), "2027-01-01", "2027-01-01", true, true, false, DisplayName = "Between")]
    [DataRow(nameof(HtmxRequest.Boosted), "2020-01-01", "2026-12-01", false, true, false, DisplayName = "Too early")]
    [DataRow(nameof(HtmxRequest.Boosted), "2030-01-01", "2027-11-01", true, false, false, DisplayName = "Too late")]
    [DataRow(nameof(HtmxRequest.None), "2027-01-01", "2027-01-01", true, true, true, DisplayName = "Without HTMX")]
    public void OnGet_AMonthPressed_ShowsIt(
        string kind, string month, string shown, bool previous, bool next, bool focused)
    {
        // Arrange (Given)
        IndexModel page = CreatePage(Enum.Parse<HtmxRequest>(kind));

        // Act (When)
        page.OnGet(new DateFieldInput { Month = Day(month) }, leave: null);
        DateFieldMonth? calendar = page.Visit?.Calendar;

        // Assert (Then)
        Assert.AreEqual(
            (Day(shown), previous, next, focused),
            (calendar?.First, calendar?.HasPrevious, calendar?.HasNext, page.Visit?.OpenFocused),
            "The calendar should show the nearest month there is.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Reads a day from a test's data.
    /// </summary>
    /// <param name="day">The day, such as 2026-12-15, or <see langword="null"/>.</param>
    /// <returns>The day, or <see langword="null"/>.</returns>
    private static DateOnly? Day(string? day)
    {
        return day is null ? null : DateOnly.ParseExact(day, "yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Creates the page as the framework would for one request, on December 12, 2026.
    /// </summary>
    /// <param name="kind">What sent the request.</param>
    /// <returns>The page, ready for its handler to run.</returns>
    private static IndexModel CreatePage(HtmxRequest kind)
    {
        FakeTimeProvider clock = new FakeTimeProvider(Now);
        clock.SetLocalTimeZone(TimeZoneInfo.Utc);
        return new IndexModel(clock) { PageContext = PageRequests.Create(kind, "/Components/DateField/Index") };
    }

    #endregion Private Methods
}
