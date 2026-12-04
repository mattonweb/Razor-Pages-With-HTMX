namespace HTMX.Test.Unit.Application.Web.Pages.Components.Version;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Version;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Version badge page, whose
/// sample lists an invented record's versions, newest first, each badge's look chosen as the page is drawn.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus when HTMX loaded the page, as a boosted link or Back
    /// does, and not when the browser loaded it on its own.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_LoadedByHtmx_FocusesTheHeading(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = new IndexModel
        {
            PageContext = PageRequests.Create(Enum.Parse<HtmxRequest>(kind), "/Components/Version/Index"),
        };

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "The heading should take the focus only when HTMX loaded the page.");
    }

    /// <summary>
    /// Unit test to verify that the sample's versions run from the current one down to the first, newest first, as a
    /// record's history lists them.
    /// </summary>
    [TestMethod]
    public void Versions_RecordAtVersionFive_ListsNewestFirst()
    {
        // Arrange (Given)
        int current = IndexModel.CurrentVersion;

        // Act (When)
        string versions = string.Join(" ", IndexModel.Versions);

        // Assert (Then)
        Assert.AreEqual(
            (5, "5 4 3 2 1"),
            (current, versions),
            "The versions should run from the current one down to the first.");
    }

    /// <summary>
    /// Unit test to verify that only the current version's badge is filled, and that any other gets an empty value,
    /// which still draws the badge, rather than none.
    /// </summary>
    /// <param name="version">The version's number.</param>
    /// <param name="expected">The value of its badge's attribute.</param>
    [TestMethod]
    [DataRow(5, "current", DisplayName = "The current version, filled")]
    [DataRow(4, "", DisplayName = "The version before it, an empty value")]
    [DataRow(1, "", DisplayName = "The first version, an empty value")]
    public void LookOf_EachVersion_FillsOnlyTheCurrentOne(int version, string expected)
    {
        // Arrange (Given)
        bool listed = IndexModel.Versions.Contains(version);

        // Act (When)
        string look = IndexModel.LookOf(version);

        // Assert (Then)
        Assert.AreEqual(
            (true, expected),
            (listed, look),
            "Only the current version's badge should be filled, and every other drawn with an empty value.");
    }

    #endregion Public Methods
}
