namespace HTMX.Application.Web.Pages.Components.Countdown;

/// <summary>
/// Where the Countdown page's hold on two seats stands.
/// </summary>
public enum CountdownHold
{
    /// <summary>
    /// No seats are held.
    /// </summary>
    None,

    /// <summary>
    /// The seats are held, and the hold has time left.
    /// </summary>
    Running,

    /// <summary>
    /// The hold's time has run out.
    /// </summary>
    Ended,
}
