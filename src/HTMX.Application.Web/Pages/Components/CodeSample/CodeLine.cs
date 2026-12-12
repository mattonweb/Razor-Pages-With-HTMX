namespace HTMX.Application.Web.Pages.Components.CodeSample;

/// <summary>
/// A line of a code sample: its prompt, its text as typed, and whether it is marked.
/// </summary>
public sealed record CodeLine
{
    /// <summary>
    /// Gets the line's text as typed, its spaces kept.
    /// </summary>
    required public string Text { get; init; }

    /// <summary>
    /// Gets what stands before the line: <c>$</c> before a command, the line's number in a file, or an empty string
    /// for nothing, as before what a command prints.
    /// </summary>
    public string Prompt { get; init; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether the line is marked, for the text around the sample to point at.
    /// </summary>
    public bool Marked { get; init; }
}
