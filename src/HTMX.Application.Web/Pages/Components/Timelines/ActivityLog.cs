namespace HTMX.Application.Web.Pages.Components.Timelines;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// The Timeline page's activity log: what invented people did on an invented project, newest first.
/// </summary>
public static class ActivityLog
{
    /// <summary>
    /// How many events show at first, and how many more each Show more adds.
    /// </summary>
    public const int Step = 4;

    /// <summary>
    /// Gets every event, newest first.
    /// </summary>
    public static IReadOnlyList<ActivityEvent> All { get; } =
    [
        Event(1, "check", "Pat Example", "finished the seating plan", At(4, 15, 40)),
        Event(2, "upload", "Sam Sample", "added two pictures of the harbor", At(4, 11, 5)),
        Event(3, "edit", "Alex Placeholder", "changed the start to ten o'clock", At(4, 9, 12)),
        Event(4, "users", "Pat Example", "added Casey Mockup to the team", At(3, 16, 30)),
        Event(5, "calendar", "Sam Sample", "booked the room on the north quay", At(3, 10, 20)),
        Event(6, "file", "Casey Mockup", "wrote the first plan", At(2, 14, 45)),
        Event(7, "edit", "Alex Placeholder", "renamed the project Harbor Lane", At(2, 9, 30)),
        Event(8, "user", "Pat Example", "took the lead from Sam Sample", At(1, 13, 15)),
        Event(9, "plus", "Sam Sample", "started the project", At(1, 9, 0)),
    ];

    /// <summary>
    /// Gives the newest events, by the day each happened, newest first.
    /// </summary>
    /// <param name="count">How many events to give.</param>
    /// <returns>The days, each with its events.</returns>
    public static IEnumerable<IGrouping<DateOnly, ActivityEvent>> ByDay(int count)
    {
        return All.Take(count).GroupBy(static entry => DateOnly.FromDateTime(entry.On));
    }

    /// <summary>
    /// Gives a time on one of the log's days, all in the same month.
    /// </summary>
    /// <param name="day">The day of the month.</param>
    /// <param name="hour">The hour.</param>
    /// <param name="minute">The minute.</param>
    /// <returns>The time.</returns>
    private static DateTime At(int day, int hour, int minute)
    {
        return new DateTime(2026, 12, day, hour, minute, 0, DateTimeKind.Utc);
    }

    /// <summary>
    /// Makes one event.
    /// </summary>
    /// <param name="number">Its place in the log.</param>
    /// <param name="icon">Its icon.</param>
    /// <param name="who">Who did it.</param>
    /// <param name="what">What they did.</param>
    /// <param name="on">When.</param>
    /// <returns>The event.</returns>
    private static ActivityEvent Event(int number, string icon, string who, string what, DateTime on)
    {
        return new ActivityEvent { Number = number, Icon = icon, Who = who, What = what, On = on };
    }
}
