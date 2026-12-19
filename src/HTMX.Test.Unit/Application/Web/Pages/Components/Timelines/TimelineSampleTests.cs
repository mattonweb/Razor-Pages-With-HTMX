namespace HTMX.Test.Unit.Application.Web.Pages.Components.Timelines;

using System;
using System.Linq;
using HTMX.Application.Web.Pages;
using HTMX.Application.Web.Pages.Components.Timelines;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="TimelineSample"/> class: the Timeline page's
/// invented depot, its versions made again from the roll-backs its address names.
/// </summary>
[TestClass]
public sealed class TimelineSampleTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the roll-backs kept are those that can be made in turn: each to an earlier version
    /// that holds other values than the one before it, and none past the most versions the sample holds.
    /// </summary>
    /// <param name="back">The roll-backs sent, a space apart, or an empty string for none.</param>
    /// <param name="expected">The roll-backs kept, a space apart.</param>
    [TestMethod]
    [DataRow("", "", DisplayName = "None")]
    [DataRow("2 1", "2 1", DisplayName = "Two, each to an earlier version")]
    [DataRow("3", "", DisplayName = "To the current version, left out")]
    [DataRow("0 9", "", DisplayName = "To no version, left out")]
    [DataRow("2 2", "2", DisplayName = "Again to the same values, left out")]
    [DataRow("1 3 1 3 1 3 1 3", "1 3 1 3 1 3", DisplayName = "Past nine versions, left out")]
    public void Kept_RollBacksSent_KeepsThoseThatCanBeMade(string back, string expected)
    {
        // Arrange (Given)
        int[] sent = [.. back.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse)];

        // Act (When)
        string kept = string.Join(" ", TimelineSample.Kept(sent));

        // Assert (Then)
        Assert.AreEqual(
            expected,
            kept,
            "Only the roll-backs that can be made in turn should be kept.");
    }

    /// <summary>
    /// Unit test to verify that the versions come newest first, a roll-back's version holding the values of the one it
    /// went back to, and that the sample is named by its values now.
    /// </summary>
    [TestMethod]
    public void NewestFirst_OneRollBack_AddsItsVersionAtTheTop()
    {
        // Arrange (Given)
        int[] kept = [1];

        // Act (When)
        HistoryVersion[] versions = TimelineSample.NewestFirst(kept);
        string numbers = string.Join(" ", versions.Select(static version => version.Version.Value));
        string name = TimelineSample.NameNow(kept);

        // Assert (Then)
        Assert.AreEqual(
            ("4 3 2 1", 1, "Harbor Lane", 4),
            (numbers, versions[0].RolledBackTo?.Value, name, TimelineSample.Current(kept).Value),
            "Version 4 should roll back to version 1, whose name the sample has again.");
    }

    /// <summary>
    /// Unit test to verify that once the sample holds the most versions it may, every version says why it can't be
    /// rolled back to, and none before that does.
    /// </summary>
    /// <param name="back">The roll-backs kept, a space apart.</param>
    /// <param name="full">Whether the sample is full.</param>
    [TestMethod]
    [DataRow("1 3 1 3 1", false, DisplayName = "Eight versions, not full")]
    [DataRow("1 3 1 3 1 3", true, DisplayName = "Nine versions, full")]
    public void NewestFirst_AtTheMostVersions_SaysWhyNoneCanBeRolledBackTo(string back, bool full)
    {
        // Arrange (Given)
        int[] kept = [.. back.Split(' ').Select(int.Parse)];

        // Act (When)
        HistoryVersion[] versions = TimelineSample.NewestFirst(kept);
        int unavailable = versions.Count(static version => version.RollBackUnavailable is not null);

        // Assert (Then)
        Assert.AreEqual(
            full ? versions.Length : 0,
            unavailable,
            "Every version should say why it can't be rolled back to once the sample is full, and none before.");
    }

    #endregion Public Methods
}
