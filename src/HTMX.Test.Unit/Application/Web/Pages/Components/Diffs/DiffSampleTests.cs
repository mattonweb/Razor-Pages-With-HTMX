namespace HTMX.Test.Unit.Application.Web.Pages.Components.Diffs;

using System.Collections.Generic;
using System.Linq;
using HTMX.Application.Web.Pages;
using HTMX.Application.Web.Pages.Components.Diffs;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="DiffSample"/> class: the Diff page's invented
/// contact, and what changed between any two of its versions.
/// </summary>
[TestClass]
public sealed class DiffSampleTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the changes between two versions are the fields whose values differ, and only those,
    /// in the order of the fields, whichever version is the newer.
    /// </summary>
    /// <param name="from">The version whose values are before.</param>
    /// <param name="to">The version whose values are after.</param>
    /// <param name="expected">The fields that changed, a space apart.</param>
    [TestMethod]
    [DataRow(1, 2, "Phone", DisplayName = "A phone number added")]
    [DataRow(3, 4, "Phone Site", DisplayName = "A phone number taken away and a site moved")]
    [DataRow(1, 4, "Email Role Site", DisplayName = "The phone number, added and taken away again, left out")]
    [DataRow(4, 1, "Email Role Site", DisplayName = "Newest to oldest, the same fields")]
    [DataRow(2, 2, "", DisplayName = "The same version twice, nothing")]
    public void Changes_TwoVersions_ListsOnlyTheFieldsThatDiffer(int from, int to, string expected)
    {
        // Act (When)
        IReadOnlyList<FieldChange> changes = DiffSample.Changes(from, to);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            string.Join(" ", changes.Select(static change => change.Field)),
            "Only the fields whose values differ should be listed, in order.");
    }

    /// <summary>
    /// Unit test to verify that a value the record did not have is given as none, which the diff shows as Not set.
    /// </summary>
    [TestMethod]
    public void Changes_PhoneTakenAway_GivesNoValueAfter()
    {
        // Act (When)
        FieldChange phone = DiffSample.Changes(3, 4)[0];

        // Assert (Then)
        Assert.AreEqual(
            ("Phone", "555-0100", null),
            (phone.Field, phone.Before, phone.After),
            "The phone number should be there before and missing after.");
    }

    /// <summary>
    /// Unit test to verify that only the record's own version numbers name a version.
    /// </summary>
    /// <param name="number">The number.</param>
    /// <param name="expected">Whether it names a version.</param>
    [TestMethod]
    [DataRow(0, false, DisplayName = "Zero, before the first")]
    [DataRow(1, true, DisplayName = "The first")]
    [DataRow(4, true, DisplayName = "The newest")]
    [DataRow(5, false, DisplayName = "After the newest")]
    public void IsVersion_ANumber_SaysWhetherTheRecordHasIt(int number, bool expected)
    {
        // Act (When)
        bool version = DiffSample.IsVersion(number);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            version,
            $"Version {number} should be known only if the record has it.");
    }

    #endregion Public Methods
}
