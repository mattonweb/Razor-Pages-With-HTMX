namespace HTMX.Application.Web.Pages.Components.EventCalendar;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// The Event calendar page's sample: what is on at an invented village hall, by the day of the week, so that every
/// month has a program however far the sample is turned.
/// </summary>
public static class EventCalendarSamples
{
    // The open day is the second Saturday: the one from the 8th to the 14th.
    private const int SecondWeekStarts = 8;
    private const int SecondWeekEnds = 14;

    private static readonly EventCalendarSample Yoga = Class("Yoga for beginners", 9, 10);

    private static readonly EventCalendarSample Choir = Class("Choir practice", 19, 21);

    private static readonly EventCalendarSample Painting = Class("Painting with sample paints", 14, 16);

    private static readonly EventCalendarSample Party = Hire("Birthday party, hall hired", 15, 18);

    private static readonly EventCalendarSample Cleaning = Upkeep("Floor polished, hall closed", 8, 12);

    private static readonly EventCalendarSample Play = Show("The Understudies in Placeholder", 19, 22);

    private static readonly EventCalendarSample[] OpenDay =
    [
        Class("Try-out yoga", 9, 10),
        Class("Try-out painting", 10, 12),
        Show("Puppets for under-fives", 12, 13),
        Hire("Tea and mock cakes", 14, 16),
        Show("Songs from the choir", 17, 18),
    ];

    /// <summary>
    /// Gives what is on at the hall on a day, earliest first.
    /// </summary>
    /// <param name="day">The day.</param>
    /// <returns>The events, or none.</returns>
    public static IReadOnlyList<EventCalendarSample> On(DateOnly day)
    {
        bool isSecondWeek = day.Day >= SecondWeekStarts && day.Day <= SecondWeekEnds;
        return day.DayOfWeek switch
        {
            DayOfWeek.Monday =>
                [Yoga],
            DayOfWeek.Tuesday when isSecondWeek =>
                [Cleaning],
            DayOfWeek.Wednesday =>
                [Yoga, Painting, Choir],
            DayOfWeek.Friday when !isSecondWeek =>
                [Play],
            DayOfWeek.Saturday when isSecondWeek =>
                OpenDay,
            DayOfWeek.Saturday =>
                [Party],
            _ =>
                [],
        };
    }

    /// <summary>
    /// Lays out a month of the hall's program.
    /// </summary>
    /// <param name="month">Any day of the month.</param>
    /// <param name="firstDay">The day the week starts on.</param>
    /// <param name="today">Today.</param>
    /// <returns>The month's days, whole weeks of them.</returns>
    public static IReadOnlyList<EventCalendarSampleDay> Month(DateOnly month, DayOfWeek firstDay, DateOnly today)
    {
        return
        [
            .. EventCalendarMonth.Days(month, firstDay).Select(day => new EventCalendarSampleDay
            {
                Date = day,
                IsToday = day == today,
                IsInMonth = day.Month == month.Month,
                Events = On(day),
            }),
        ];
    }

    /// <summary>
    /// Makes a class.
    /// </summary>
    /// <param name="title">What it is.</param>
    /// <param name="from">The hour it starts.</param>
    /// <param name="to">The hour it ends.</param>
    /// <returns>The event.</returns>
    private static EventCalendarSample Class(string title, int from, int to)
    {
        return Make(title, ("class", "info", "users"), from, to);
    }

    /// <summary>
    /// Makes a show.
    /// </summary>
    /// <param name="title">What it is.</param>
    /// <param name="from">The hour it starts.</param>
    /// <param name="to">The hour it ends.</param>
    /// <returns>The event.</returns>
    private static EventCalendarSample Show(string title, int from, int to)
    {
        return Make(title, ("show", "brand", "star"), from, to);
    }

    /// <summary>
    /// Makes a hire of the hall.
    /// </summary>
    /// <param name="title">What it is.</param>
    /// <param name="from">The hour it starts.</param>
    /// <param name="to">The hour it ends.</param>
    /// <returns>The event.</returns>
    private static EventCalendarSample Hire(string title, int from, int to)
    {
        return Make(title, ("hire", "success", "home"), from, to);
    }

    /// <summary>
    /// Makes a piece of upkeep, while the hall is closed.
    /// </summary>
    /// <param name="title">What it is.</param>
    /// <param name="from">The hour it starts.</param>
    /// <param name="to">The hour it ends.</param>
    /// <returns>The event.</returns>
    private static EventCalendarSample Upkeep(string title, int from, int to)
    {
        return Make(title, ("closure", "warning", "alert"), from, to);
    }

    /// <summary>
    /// Makes an event of a kind.
    /// </summary>
    /// <param name="title">What it is.</param>
    /// <param name="kind">Its kind in words, and the tone and the icon that show it.</param>
    /// <param name="from">The hour it starts.</param>
    /// <param name="to">The hour it ends.</param>
    /// <returns>The event.</returns>
    private static EventCalendarSample Make(
        string title,
        (string Name, string Tone, string Icon) kind,
        int from,
        int to)
    {
        return new EventCalendarSample
        {
            Title = title,
            Kind = kind.Name,
            Tone = kind.Tone,
            Icon = kind.Icon,
            StartsAt = new TimeOnly(from, 0),
            EndsAt = new TimeOnly(to, 0),
        };
    }
}
