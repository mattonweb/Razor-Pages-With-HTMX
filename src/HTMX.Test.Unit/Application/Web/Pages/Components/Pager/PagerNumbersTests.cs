namespace HTMX.Test.Unit.Application.Web.Pages.Components.Pager;

using System;
using System.Globalization;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Pager;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="PagerNumbers"/> class: which page numbers show, and
/// where pages are left out.
/// </summary>
[TestClass]
public sealed class PagerNumbersTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that up to seven pages all show, and that of more seven places do, with the first page, the
    /// last, the current one and those next to it always among them.
    /// </summary>
    /// <param name="current">The current page.</param>
    /// <param name="last">The last page.</param>
    /// <param name="expected">The numbers, with a dot for each gap.</param>
    [TestMethod]
    [DataRow(1, 1, "1", DisplayName = "One page")]
    [DataRow(4, 7, "1 2 3 4 5 6 7", DisplayName = "Seven pages")]
    [DataRow(1, 8, "1 2 3 4 5 . 8", DisplayName = "The first of eight")]
    [DataRow(4, 26, "1 2 3 4 5 . 26", DisplayName = "The last with no gap before it")]
    [DataRow(5, 26, "1 . 4 5 6 . 26", DisplayName = "The first with two gaps")]
    [DataRow(22, 26, "1 . 21 22 23 . 26", DisplayName = "The last with two gaps")]
    [DataRow(23, 26, "1 . 22 23 24 25 26", DisplayName = "The first with no gap after it")]
    [DataRow(26, 26, "1 . 22 23 24 25 26", DisplayName = "The last page")]
    public void Around_APage_ChoosesTheNumbers(int current, int last, string expected)
    {
        // Arrange (Given)
        CultureInfo culture = CultureInfo.InvariantCulture;

        // Act (When)
        string numbers = string.Join(
            ' ',
            PagerNumbers.Around(current, last).Select(number => number?.ToString(culture) ?? "."));

        // Assert (Then)
        Assert.AreEqual(
            expected,
            numbers,
            "The numbers should be those around the page, with a gap where pages are left out.");
    }

    /// <summary>
    /// Unit test to verify that a page the list does not have is refused.
    /// </summary>
    /// <param name="current">The current page.</param>
    /// <param name="last">The last page.</param>
    [TestMethod]
    [DataRow(0, 5, DisplayName = "Before the first")]
    [DataRow(6, 5, DisplayName = "Past the last")]
    [DataRow(1, 0, DisplayName = "No pages")]
    public void Around_NoSuchPage_ThrowsArgumentOutOfRangeException(int current, int last)
    {
        // Arrange (Given)
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            PagerNumbers.Around(current, last);
        }
        catch (ArgumentOutOfRangeException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A page the list does not have should be refused.");
    }

    #endregion Public Methods
}
