namespace HTMX.Test.Unit.Application.Web.Pages.Components.Swap;

using System;
using HTMX.Application.Web.Pages.Components.Swap;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="SwapSessions"/> class: the Swap page's sessions,
/// each starred or not.
/// </summary>
[TestClass]
public sealed class SwapSessionsTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the sessions start with the first alone starred.
    /// </summary>
    [TestMethod]
    public void All_New_StarsTheFirstAlone()
    {
        // Arrange (Given)
        SwapSessions sessions = new SwapSessions();

        // Act (When)
        SwapSession[] all = sessions.All();

        // Assert (Then)
        Assert.AreEqual(
            (4, 10001, 1),
            (all.Length, Array.Find(all, static session => session.Starred)?.Id, Array.FindAll(all, IsStarred).Length),
            "Four sessions should start, the first alone starred.");
    }

    /// <summary>
    /// Unit test to verify that a session is starred and unstarred as asked, and that asking twice leaves it as asked,
    /// rather than turning it over again.
    /// </summary>
    /// <param name="first">The state asked for first.</param>
    /// <param name="second">The state asked for second.</param>
    [TestMethod]
    [DataRow(true, true, DisplayName = "Starred twice, starred")]
    [DataRow(true, false, DisplayName = "Starred then not, not")]
    [DataRow(false, false, DisplayName = "Not twice, not")]
    public void Star_KnownSession_KeepsTheStateAsked(bool first, bool second)
    {
        // Arrange (Given)
        SwapSessions sessions = new SwapSessions();
        sessions.Star(10002, first);

        // Act (When)
        SwapSession? session = sessions.Star(10002, second);

        // Assert (Then)
        Assert.AreEqual(
            (second, second),
            (session?.Starred, sessions.All()[1].Starred),
            "The session should be as last asked, and say so.");
    }

    /// <summary>
    /// Unit test to verify that starring a session the board does not have changes nothing and says so.
    /// </summary>
    [TestMethod]
    public void Star_UnknownSession_ReturnsNull()
    {
        // Arrange (Given)
        SwapSessions sessions = new SwapSessions();

        // Act (When)
        SwapSession? session = sessions.Star(99, starred: true);

        // Assert (Then)
        Assert.AreEqual(
            (null, 1),
            (session, Array.FindAll(sessions.All(), IsStarred).Length),
            "Nothing should be starred.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Says whether a session is starred.
    /// </summary>
    /// <param name="session">The session.</param>
    /// <returns><see langword="true"/> when it is starred.</returns>
    private static bool IsStarred(SwapSession session)
    {
        return session.Starred;
    }

    #endregion Private Methods
}
