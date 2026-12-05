namespace HTMX.Application.Web.Pages.Components.FormActions;

using System;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// An invented project, which the Form action bar page's sample form edits. The form keeps nothing it is sent, so it
/// always shows these values. A value the project must have is not nullable, so the framework marks its control
/// required and the field's label ends in an asterisk; the others may be left empty.
/// </summary>
public sealed record FormActionsSample
{
    /// <summary>
    /// Gets the project's name, such as Atlas.
    /// </summary>
    required public string Name { get; init; }

    /// <summary>
    /// Gets the project's code, three capital letters, such as ATL, or <see langword="null"/> when it has none.
    /// </summary>
    public string? Code { get; init; }

    /// <summary>
    /// Gets the name of the person who leads the project.
    /// </summary>
    required public string Lead { get; init; }

    /// <summary>
    /// Gets the day the project starts.
    /// </summary>
    [DataType(DataType.Date)]
    required public DateOnly Starts { get; init; }

    /// <summary>
    /// Gets the day the project ends, or <see langword="null"/> while it is not known.
    /// </summary>
    [DataType(DataType.Date)]
    public DateOnly? Ends { get; init; }

    /// <summary>
    /// Gets a few sentences that say what the project is.
    /// </summary>
    public string? Summary { get; init; }

    /// <summary>
    /// Gets what the project sets out to do.
    /// </summary>
    public string? Goals { get; init; }

    /// <summary>
    /// Gets what could go wrong.
    /// </summary>
    public string? Risks { get; init; }
}
