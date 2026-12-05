namespace HTMX.Application.Web.Pages.Components.Relation;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// The invented people the Relation field page's sample chooses from, the same people who lead the Filter box sample's
/// projects. Their identifiers start at 10001, as every record's do. Drew Stub is archived, as on the Related-record
/// link page, so the picker leaves him out, and only the address can name him.
/// </summary>
public static class RelationSamples
{
    /// <summary>
    /// Gets Drew Stub, who is archived: a field that chose him still names him, but the picker no longer lists him, so
    /// only the address can name him as the lead.
    /// </summary>
    public static RelationSample DrewStub { get; } =
        new RelationSample { Id = 10006, Name = "Drew Stub", Group = "Group B", Archived = true };

    /// <summary>
    /// Gets every person, archived or not, in the order of their identifiers.
    /// </summary>
    public static IReadOnlyList<RelationSample> People { get; } =
    [
        new RelationSample { Id = 10001, Name = "Pat Example", Group = "Group B" },
        new RelationSample { Id = 10002, Name = "Sam Sample", Group = "Group A" },
        new RelationSample { Id = 10003, Name = "Alex Placeholder", Group = "Group C" },
        new RelationSample { Id = 10004, Name = "Casey Mockup", Group = "Group A" },
        new RelationSample { Id = 10005, Name = "Jordan Demo", Group = "Group C" },
        DrewStub,
    ];

    /// <summary>
    /// Gets the people the picker lists, those who can be chosen, sorted by name: everyone but the archived.
    /// </summary>
    public static IReadOnlyList<RelationSample> Choices { get; } =
        [
            .. People
                .Where(static person => !person.Archived)
                .OrderBy(static person => person.Name, StringComparer.Ordinal),
        ];

    /// <summary>
    /// Finds the person an identifier names.
    /// </summary>
    /// <param name="id">The identifier, as sent, if any.</param>
    /// <returns>The person, or <see langword="null"/> when the identifier is missing or names nobody.</returns>
    public static RelationSample? Find(long? id)
    {
        return People.FirstOrDefault(person => person.Id == id);
    }
}
