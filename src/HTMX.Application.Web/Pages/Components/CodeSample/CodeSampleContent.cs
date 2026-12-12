namespace HTMX.Application.Web.Pages.Components.CodeSample;

using System.Collections.Generic;

/// <summary>
/// What a code sample shows: an id for the page, what the lines are, and the lines.
/// </summary>
public sealed record CodeSampleContent
{
    /// <summary>
    /// Gets the sample's id, unique on its page, such as <c>run</c>, from which the ids of its parts are made.
    /// </summary>
    required public string Id { get; init; }

    /// <summary>
    /// Gets what the lines are, such as "Terminal" or a file's name, which names the sample.
    /// </summary>
    required public string Title { get; init; }

    /// <summary>
    /// Gets the lines, in order.
    /// </summary>
    required public IReadOnlyList<CodeLine> Lines { get; init; }
}
