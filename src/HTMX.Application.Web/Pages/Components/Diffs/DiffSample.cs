namespace HTMX.Application.Web.Pages.Components.Diffs;

using System.Collections.Generic;
using System.Linq;

/// <summary>
/// The Diff page's invented record, a contact with four versions, and what changed between any two of them.
/// </summary>
public static class DiffSample
{
    /// <summary>
    /// The number of the newest version, which is the current one.
    /// </summary>
    public const int Newest = 4;

    // Each field's name, in the order the diff lists them.
    private static readonly string[] Fields = ["Name", "Email", "Phone", "Role", "Site"];

    // Each version's values, oldest first, in the order of the fields; null where a field has no value.
    private static readonly string?[][] Versions =
    [
        ["Robin Sample", "robin@example.com", null, "Buyer", "North quay"],
        ["Robin Sample", "robin@example.com", "555-0100", "Buyer", "North quay"],
        ["Robin Sample", "robin.sample@example.com", "555-0100", "Head buyer", "North quay"],
        ["Robin Sample", "robin.sample@example.com", null, "Head buyer", "South quay"],
    ];

    /// <summary>
    /// Gets the name the record goes by.
    /// </summary>
    public static string RecordName => "Robin Sample";

    /// <summary>
    /// Gets every version's number, oldest first.
    /// </summary>
    public static IReadOnlyList<int> Numbers { get; } = [.. Enumerable.Range(1, Newest)];

    /// <summary>
    /// Says whether a number names one of the record's versions.
    /// </summary>
    /// <param name="number">The number.</param>
    /// <returns><see langword="true"/> when the record has a version of that number.</returns>
    public static bool IsVersion(int number)
    {
        return number is >= 1 and <= Newest;
    }

    /// <summary>
    /// Lists the fields whose values differ between two versions, and only those, in the order of the fields.
    /// </summary>
    /// <param name="from">The version whose values are before, which may be newer than the other.</param>
    /// <param name="to">The version whose values are after.</param>
    /// <returns>The changes, none when the versions have the same values.</returns>
    public static IReadOnlyList<FieldChange> Changes(int from, int to)
    {
        string?[] before = Versions[from - 1];
        string?[] after = Versions[to - 1];
        return
        [
            .. Enumerable.Range(0, Fields.Length)
                .Where(field => before[field] != after[field])
                .Select(field => new FieldChange
                {
                    Field = Fields[field],
                    Before = before[field],
                    After = after[field],
                }),
        ];
    }
}
