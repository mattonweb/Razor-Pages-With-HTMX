namespace HTMX.Application.Web.Pages.Components.Timelines;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// The Timeline page's invented record, a depot with three versions, and the roll-backs made to it since, each one a
/// version number in the page's address. The sample keeps nothing: the address alone holds the roll-backs, so the
/// versions are made again from it on every request.
/// </summary>
public static class TimelineSample
{
    /// <summary>
    /// The most versions the sample holds, so that its address cannot grow without end.
    /// </summary>
    public const int MostVersions = 9;

    // Why no version can be rolled back to once the sample holds the most it may.
    private const string Full = "The sample holds no more than nine versions. Open the page again to start over.";

    // When the first version was made; each version after it came a week later.
    private static readonly DateTime Start = new DateTime(2026, 3, 2, 9, 15, 0, DateTimeKind.Utc);

    private static readonly UserReference Sam = Person(10001, "Sam Sample");

    private static readonly UserReference Pat = Person(10002, "Pat Example");

    private static readonly UserReference Alex = Person(10003, "Alex Placeholder");

    private static readonly UserReference Casey = Person(10004, "Casey Mockup");

    // The versions the sample starts with, oldest first.
    private static readonly HistoryVersion[] First =
    [
        Version(1, ChangeKind.Created, Sam, ["Harbor Lane", "Pat Example", "North quay"]),
        Version(2, ChangeKind.Edited, Pat, ["Harbor Lane", "Alex Placeholder", "North quay"]),
        Version(3, ChangeKind.Edited, Alex, ["Harbor Lane depot", "Alex Placeholder", "South quay"]),
    ];

    /// <summary>
    /// Keeps the roll-backs that can be made in turn, from the start, leaving out any that names no earlier version,
    /// one that would change nothing, and any past the most versions the sample holds.
    /// </summary>
    /// <param name="back">The version each roll-back went back to, in the order they were made.</param>
    /// <returns>The roll-backs kept, in order.</returns>
    public static IReadOnlyList<int> Kept(IEnumerable<int> back)
    {
        ArgumentNullException.ThrowIfNull(back);
        List<int> kept = [];
        foreach (int to in back.Where(to => CanRollBack(kept, to)))
        {
            kept.Add(to);
        }

        return kept;
    }

    /// <summary>
    /// Says whether the sample, after its roll-backs, can go back to a version: an earlier one, holding other values
    /// than now, while the sample holds fewer than the most versions it may.
    /// </summary>
    /// <param name="kept">The roll-backs made, in order.</param>
    /// <param name="to">The version to go back to.</param>
    /// <returns><see langword="true"/> when it can.</returns>
    public static bool CanRollBack(IReadOnlyList<int> kept, int to)
    {
        ArgumentNullException.ThrowIfNull(kept);
        List<HistoryVersion> versions = OldestFirst(kept);
        if (versions.Count >= MostVersions || to < 1 || to >= versions.Count)
        {
            return false;
        }

        return !Same(versions[to - 1], versions[^1]);
    }

    /// <summary>
    /// Gives the version the sample is at, after its roll-backs.
    /// </summary>
    /// <param name="kept">The roll-backs made, in order.</param>
    /// <returns>The current version.</returns>
    public static VersionNumber Current(IReadOnlyList<int> kept)
    {
        ArgumentNullException.ThrowIfNull(kept);
        return new VersionNumber(First.Length + kept.Count);
    }

    /// <summary>
    /// Gives the sample's name as it is now, after its roll-backs, which a roll-back's dialog names it by.
    /// </summary>
    /// <param name="kept">The roll-backs made, in order.</param>
    /// <returns>The name.</returns>
    public static string NameNow(IReadOnlyList<int> kept)
    {
        ArgumentNullException.ThrowIfNull(kept);
        return OldestFirst(kept)[^1].Values[0].Value ?? string.Empty;
    }

    /// <summary>
    /// Gives the sample's versions, newest first, after its roll-backs, each saying why it can't be rolled back to
    /// once the sample holds the most versions it may.
    /// </summary>
    /// <param name="kept">The roll-backs made, in order.</param>
    /// <returns>The versions, newest first.</returns>
    public static HistoryVersion[] NewestFirst(IReadOnlyList<int> kept)
    {
        ArgumentNullException.ThrowIfNull(kept);
        List<HistoryVersion> versions = OldestFirst(kept);
        bool full = versions.Count >= MostVersions;
        versions.Reverse();
        return [.. versions.Select(version => full ? version with { RollBackUnavailable = Full } : version)];
    }

    /// <summary>
    /// Makes the sample's versions, oldest first: the three it starts with, then one for each roll-back, by Casey
    /// Mockup, with the values of the version it went back to.
    /// </summary>
    /// <param name="kept">The roll-backs made, in order.</param>
    /// <returns>The versions, oldest first.</returns>
    private static List<HistoryVersion> OldestFirst(IReadOnlyList<int> kept)
    {
        List<HistoryVersion> versions = [.. First];
        foreach (int to in kept)
        {
            HistoryVersion rolledBack = Version(versions.Count + 1, ChangeKind.RolledBack, Casey, []) with
            {
                RolledBackTo = new VersionNumber(to),
                Values = versions[to - 1].Values,
            };
            versions.Add(rolledBack);
        }

        return versions;
    }

    /// <summary>
    /// Says whether two versions hold the same values.
    /// </summary>
    /// <param name="one">One version.</param>
    /// <param name="other">The other.</param>
    /// <returns><see langword="true"/> when every value is the same.</returns>
    private static bool Same(HistoryVersion one, HistoryVersion other)
    {
        return one.Values.SequenceEqual(other.Values);
    }

    /// <summary>
    /// Makes one version of the sample, a week after the one before it.
    /// </summary>
    /// <param name="number">Its number.</param>
    /// <param name="change">What it did.</param>
    /// <param name="by">Who made it.</param>
    /// <param name="values">Its name, lead and site, in that order.</param>
    /// <returns>The version.</returns>
    private static HistoryVersion Version(int number, ChangeKind change, UserReference by, string[] values)
    {
        string[] fields = ["Name", "Lead", "Site"];
        return new HistoryVersion
        {
            Version = new VersionNumber(number),
            Change = change,
            Changed = new RecordChange { On = Start.AddDays(7 * (number - 1)), By = by },
            Values = [.. fields.Zip(values, static (field, value) => new FieldValue { Field = field, Value = value })],
        };
    }

    /// <summary>
    /// Makes an invented person, who made a version.
    /// </summary>
    /// <param name="id">Their number.</param>
    /// <param name="name">Their name.</param>
    /// <returns>The person.</returns>
    private static UserReference Person(long id, string name)
    {
        return new UserReference { Id = new UserId(id), Name = new DisplayName(name) };
    }
}
