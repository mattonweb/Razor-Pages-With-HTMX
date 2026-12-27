namespace HTMX.Application.Web.Pages.Components.Swap;

using System;

/// <summary>
/// The Swap page's sessions: invented sessions at an invented workshop, each starred or not, and whether the
/// workshop itself is followed: one list for everyone who opens the page.
/// </summary>
public sealed class SwapSessions
{
    // The sessions, in the order the page lists them. Every read and write locks the array.
    private readonly SwapSession[] _sessions =
    [
        new SwapSession { Id = 10001, Title = "Data at rest", Detail = "10:00, Room A", Starred = true },
        new SwapSession { Id = 10002, Title = "Pages without a framework", Detail = "11:00, Room B" },
        new SwapSession { Id = 10003, Title = "Sample data that looks invented", Detail = "13:30, Room A" },
        new SwapSession { Id = 10004, Title = "Keyboards first", Detail = "15:00, Room C" },
    ];

    // Whether the workshop itself is followed, under the same lock.
    private bool _following;

    /// <summary>
    /// Gets a value indicating whether the workshop is followed.
    /// </summary>
    public bool Following
    {
        get
        {
            lock (this._sessions)
            {
                return this._following;
            }
        }
    }

    /// <summary>
    /// Follows the workshop, or stops.
    /// </summary>
    /// <param name="following">Whether it is followed.</param>
    public void Follow(bool following)
    {
        lock (this._sessions)
        {
            this._following = following;
        }
    }

    /// <summary>
    /// Reads every session, in order.
    /// </summary>
    /// <returns>The sessions.</returns>
    public SwapSession[] All()
    {
        lock (this._sessions)
        {
            return [.. this._sessions];
        }
    }

    /// <summary>
    /// Stars one session, or takes its star away. Saying the state wanted, rather than turning it over, means a press
    /// sent twice leaves it as the user saw it.
    /// </summary>
    /// <param name="id">The session's number.</param>
    /// <param name="starred">Whether the session is starred.</param>
    /// <returns>The session as it is now, or <see langword="null"/> when there is no session by that number.</returns>
    public SwapSession? Star(int id, bool starred)
    {
        lock (this._sessions)
        {
            int position = Array.FindIndex(this._sessions, session => session.Id == id);
            if (position < 0)
            {
                return null;
            }

            this._sessions[position] = Marked(this._sessions[position], starred);
            return this._sessions[position];
        }
    }

    /// <summary>
    /// Marks a session starred or not.
    /// </summary>
    /// <param name="session">The session.</param>
    /// <param name="starred">Whether it is starred.</param>
    /// <returns>The session, so marked.</returns>
    private static SwapSession Marked(SwapSession session, bool starred)
    {
        return session with { Starred = starred };
    }
}
