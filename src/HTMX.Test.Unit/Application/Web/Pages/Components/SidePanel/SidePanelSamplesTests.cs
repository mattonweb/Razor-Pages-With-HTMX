namespace HTMX.Test.Unit.Application.Web.Pages.Components.SidePanel;

using System.Linq;
using HTMX.Application.Web.Pages.Components.SidePanel;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="SidePanelSamples"/> and
/// <see cref="SidePanelSample"/> classes: the Side panel page's invented suppliers, found by id, and the tone of each
/// one's status.
/// </summary>
[TestClass]
public sealed class SidePanelSamplesTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the suppliers are in order of name.
    /// </summary>
    [TestMethod]
    public void All_Always_ListsTheSuppliersByName()
    {
        // Act (When)
        string names = string.Join(", ", SidePanelSamples.All.Select(static sample => sample.Name));

        // Assert (Then)
        Assert.AreEqual(
            "Example Freight, Mockup Metals, Placeholder Parts, Sample Supplies, Test Timber",
            names,
            "The suppliers should be in order of name.");
    }

    /// <summary>
    /// Unit test to verify that a supplier is found by its id, and that an id no supplier has finds none.
    /// </summary>
    /// <param name="id">The id.</param>
    /// <param name="expected">The supplier's name, or an empty string for none.</param>
    [TestMethod]
    [DataRow(10003, "Placeholder Parts", DisplayName = "A supplier's id")]
    [DataRow(10006, "", DisplayName = "An id no supplier has")]
    public void Find_AnId_FindsItsSupplier(int id, string expected)
    {
        // Act (When)
        SidePanelSample? found = SidePanelSamples.Find(id);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            found?.Name ?? string.Empty,
            "The supplier with that id, and only that one, should be found.");
    }

    /// <summary>
    /// Unit test to verify that each status gives its chip the tone the brand gives it.
    /// </summary>
    /// <param name="id">The id of a supplier with the status.</param>
    /// <param name="expected">The status and its tone.</param>
    [TestMethod]
    [DataRow(10001, "Active success", DisplayName = "Active, success")]
    [DataRow(10003, "Pending warning", DisplayName = "Pending, warning")]
    [DataRow(10004, "Archived neutral", DisplayName = "Archived, neutral")]
    public void Tone_EachStatus_GivesItsTone(int id, string expected)
    {
        // Arrange (Given)
        SidePanelSample sample = SidePanelSamples.All.First(supplier => supplier.Id == id);

        // Act (When)
        string tone = sample.Tone;

        // Assert (Then)
        Assert.AreEqual(
            expected,
            $"{sample.Status} {tone}",
            "The status's chip should take its tone.");
    }

    #endregion Public Methods
}
