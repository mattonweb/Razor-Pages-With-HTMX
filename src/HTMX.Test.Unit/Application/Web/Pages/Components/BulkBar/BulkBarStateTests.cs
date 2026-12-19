namespace HTMX.Test.Unit.Application.Web.Pages.Components.BulkBar;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.BulkBar;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="BulkBarState"/> class: which of the Bulk bar
/// page's tasks are done and which archived, as an address names them, and what each action changes.
/// </summary>
[TestClass]
public sealed class BulkBarStateTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the state keeps only the tasks' own ids, each once, in the order of the tasks.
    /// </summary>
    [TestMethod]
    public void Constructor_IdsFromAnAddress_KeepsTheKnownOnesInOrder()
    {
        // Act (When)
        BulkBarState state = new BulkBarState([10004, 99, 10002, 10004], [10006, 1]);

        // Assert (Then)
        Assert.AreEqual(
            ("10002 10004", "10006"),
            (string.Join(" ", state.Done), string.Join(" ", state.Archived)),
            "Only known ids should be kept, each once, in the order of the tasks.");
    }

    /// <summary>
    /// Unit test to verify that the grid shows every task that is not archived.
    /// </summary>
    [TestMethod]
    public void Shown_TwoArchived_LeavesThemOut()
    {
        // Arrange (Given)
        BulkBarState state = new BulkBarState([], [10002, 10005]);

        // Act (When)
        string shown = string.Join(" ", state.Shown.Select(static task => task.Id));

        // Assert (Then)
        Assert.AreEqual(
            "10001 10003 10004 10006",
            shown,
            "The archived tasks should be left out of the grid.");
    }

    /// <summary>
    /// Unit test to verify that each action can change only the tasks sent that it applies to.
    /// </summary>
    /// <param name="action">The action, by its name.</param>
    /// <param name="expected">The ids it can change.</param>
    [TestMethod]
    [DataRow(nameof(BulkBarAction.Done), "10001 10003", DisplayName = "Done, the open ones shown")]
    [DataRow(nameof(BulkBarAction.Reopen), "10004", DisplayName = "Reopen, the done ones shown")]
    [DataRow(nameof(BulkBarAction.Archive), "10001 10003 10004", DisplayName = "Archive, the ones shown")]
    [DataRow(nameof(BulkBarAction.Restore), "10006", DisplayName = "Restore, the archived ones")]
    public void Changeable_TasksSent_KeepsThoseTheActionAppliesTo(string action, string expected)
    {
        // Arrange (Given)
        BulkBarState state = new BulkBarState([10004, 10006], [10006]);
        int[] sent = [10001, 10003, 10004, 10006, 77];

        // Act (When)
        string changeable = string.Join(" ", state.Changeable(Enum.Parse<BulkBarAction>(action), sent));

        // Assert (Then)
        Assert.AreEqual(
            expected,
            changeable,
            "Only the tasks sent that the action applies to should be changed.");
    }

    /// <summary>
    /// Unit test to verify that each action leaves the state it should, and that its Undo's action puts it back.
    /// </summary>
    /// <param name="action">The action, by its name.</param>
    /// <param name="undo">The action its Undo takes, by its name.</param>
    /// <param name="expected">The ids done, then archived, after the action.</param>
    [TestMethod]
    [DataRow(nameof(BulkBarAction.Done), nameof(BulkBarAction.Reopen), "10002 10003 | ", DisplayName = "Done")]
    [DataRow(nameof(BulkBarAction.Archive), nameof(BulkBarAction.Restore), "10003 | 10002", DisplayName = "Archive")]
    public void After_AnActionThenItsUndo_PutsTheStateBack(string action, string undo, string expected)
    {
        // Arrange (Given)
        BulkBarState state = new BulkBarState([10003], []);
        int[] tasks = [10002];

        // Act (When)
        BulkBarState next = state.After(Enum.Parse<BulkBarAction>(action), tasks);
        BulkBarState back = next.After(Enum.Parse<BulkBarAction>(undo), tasks);

        // Assert (Then)
        Assert.AreEqual(
            (expected, "10003 | "),
            (Describe(next), Describe(back)),
            "The action should change the state, and its Undo put it back.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Writes a state as the ids done, then the ids archived.
    /// </summary>
    /// <param name="state">The state.</param>
    /// <returns>Such as "10003 | 10002".</returns>
    private static string Describe(BulkBarState state)
    {
        return string.Join(" ", state.Done) + " | " + string.Join(" ", state.Archived);
    }

    #endregion Private Methods
}
