namespace HTMX.Test.Integration;

/// <summary>
/// What a form showed while the save that Enter in one of its fields sent was held back, after Enter was pressed there
/// again, and how many saves the browser sent in all.
/// </summary>
internal sealed record HeldForm
{
    /// <summary>
    /// Gets how many times the browser posted the form, the held save included, by the time a second save that waited
    /// behind it would have gone.
    /// </summary>
    required public int Posts { get; init; }

    /// <summary>
    /// Gets how many submit buttons the form holds, a hidden one included.
    /// </summary>
    required public int SubmitButtons { get; init; }

    /// <summary>
    /// Gets how many of the form's submit buttons were disabled while the save was held.
    /// </summary>
    required public int Disabled { get; init; }

    /// <summary>
    /// Gets the ids of the elements in the form that said aria-busy while the save was held, joined by a bar.
    /// </summary>
    required public string Busy { get; init; }
}
