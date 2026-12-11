namespace HTMX.Application.Web.Pages.Components.Swap;

/// <summary>
/// An invented session at an invented workshop, on the Swap page, which can be starred.
/// </summary>
public sealed record SwapSession
{
    /// <summary>
    /// Gets the session's number, which its star button sends.
    /// </summary>
    required public int Id { get; init; }

    /// <summary>
    /// Gets the session's title, such as "Data at rest".
    /// </summary>
    required public string Title { get; init; }

    /// <summary>
    /// Gets when and where the session is, such as "10:00, Room A".
    /// </summary>
    required public string Detail { get; init; }

    /// <summary>
    /// Gets a value indicating whether the session is starred.
    /// </summary>
    public bool Starred { get; init; }
}
