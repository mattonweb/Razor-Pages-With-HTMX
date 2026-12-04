namespace HTMX.Test.Unit.Application.Web.Pages.Components.Pager;

using System;
using HTMX.Adapter.Customers.Contracts;
using HTMX.Application.Web.Pages;
using HTMX.Application.Web.Pages.Components.Pager;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="PagerSamples"/> class: the Pager page's invented
/// orders, and how a page of them is read by key, with where Previous and Next go.
/// </summary>
[TestClass]
public sealed class PagerSamplesTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a page is read from where its cursor says it lies, in order of number, with Previous
    /// before its first order and Next after its last, and neither where there is nowhere to go.
    /// </summary>
    /// <param name="position">Which side of its order the cursor lies on, or <see langword="null"/> for no
    /// cursor.</param>
    /// <param name="number">The number of the cursor's order.</param>
    /// <param name="size">How many orders a page holds.</param>
    /// <param name="expected">The page's first and last numbers, and where Previous and Next go.</param>
    [TestMethod]
    [DataRow(null, 0L, 10, "10001-10010, previous none, next after 10010", DisplayName = "No cursor, the first page")]
    [DataRow(
        "after",
        10010L,
        10,
        "10011-10020, previous before 10011, next after 10020",
        DisplayName = "After an order, the page after it")]
    [DataRow(
        "before",
        10021L,
        10,
        "10011-10020, previous before 10011, next after 10020",
        DisplayName = "Before an order, the page before it")]
    [DataRow(
        "before",
        10011L,
        10,
        "10001-10010, previous none, next after 10010",
        DisplayName = "Before the second page, the first, with no Previous")]
    [DataRow(
        "after",
        10120L,
        10,
        "10121-10128, previous before 10121, next none",
        DisplayName = "The last page, short, with no Next")]
    [DataRow(
        "after",
        10025L,
        25,
        "10026-10050, previous before 10026, next after 10050",
        DisplayName = "After an order, 25 rows")]
    [DataRow(
        "before",
        10101L,
        100,
        "10001-10100, previous none, next after 10100",
        DisplayName = "Before an order, 100 rows that reach the start")]
    public void Read_CursorGiven_ReadsThePageBesideIt(string? position, long number, int size, string expected)
    {
        // Arrange (Given)
        PagerSampleCursor? cursor = CreateCursor(position, number);

        // Act (When)
        PagerSamplePage page = PagerSamples.Read(cursor, size);

        // Assert (Then)
        Assert.AreEqual(
            expected,
            Describe(page),
            "The page should hold the orders beside the cursor, and Previous and Next only where they can go.");
    }

    /// <summary>
    /// Unit test to verify that a cursor that names no order, or that leaves too little to show, gives the first page,
    /// read forwards and whole.
    /// </summary>
    /// <param name="position">Which side of its order the cursor lies on.</param>
    /// <param name="number">The number of the cursor's order.</param>
    [TestMethod]
    [DataRow("after", 10128L, DisplayName = "After the last order, nothing past it")]
    [DataRow("before", 10005L, DisplayName = "Before the fifth order, a short page")]
    [DataRow("after", 99999L, DisplayName = "After an order there is not")]
    [DataRow("before", 10000L, DisplayName = "Before an order there is not")]
    public void Read_CursorLeavesTooLittle_ReadsTheFirstPage(string position, long number)
    {
        // Arrange (Given)
        PagerSampleCursor? cursor = CreateCursor(position, number);

        // Act (When)
        PagerSamplePage page = PagerSamples.Read(cursor, ListQuery.DefaultPageSize);

        // Assert (Then)
        Assert.AreEqual(
            "10001-10010, previous none, next after 10010",
            Describe(page),
            "The first page should be shown instead.");
    }

    /// <summary>
    /// Unit test to verify that a page that would hold no orders is refused.
    /// </summary>
    [TestMethod]
    public void Read_SizeZero_ThrowsArgumentOutOfRangeException()
    {
        // Arrange (Given)
        bool exceptionThrown = false;

        // Act (When)
        try
        {
            PagerSamples.Read(null, 0);
        }
        catch (ArgumentOutOfRangeException)
        {
            exceptionThrown = true;
        }

        // Assert (Then)
        Assert.IsTrue(
            exceptionThrown,
            "A page of no orders should be refused.");
    }

    #endregion Public Methods

    #region Private Methods

    /// <summary>
    /// Makes a cursor from a test's row.
    /// </summary>
    /// <param name="position">Which side of its order the cursor lies on, or <see langword="null"/> for no
    /// cursor.</param>
    /// <param name="number">The number of the cursor's order.</param>
    /// <returns>The cursor, or <see langword="null"/> for the first page.</returns>
    private static PagerSampleCursor? CreateCursor(string? position, long number)
    {
        if (position is null)
        {
            return null;
        }

        return new PagerSampleCursor(number, Enum.Parse<CursorPosition>(position, ignoreCase: true));
    }

    /// <summary>
    /// Describes a page by its first and last numbers and where Previous and Next go.
    /// </summary>
    /// <param name="page">The page.</param>
    /// <returns>The description, such as "10011-10020, previous before 10011, next after 10020".</returns>
    private static string Describe(PagerSamplePage page)
    {
        PagerSample first = page.Items[0];
        PagerSample last = page.Items[page.Items.Count - 1];
        return $"{first.Number}-{last.Number}, previous {Describe(page.Previous)}, next {Describe(page.Next)}";
    }

    /// <summary>
    /// Describes where a cursor goes.
    /// </summary>
    /// <param name="cursor">The cursor, if any.</param>
    /// <returns>Its side and number, such as "after 10020", or "none".</returns>
    private static string Describe(PagerSampleCursor? cursor)
    {
        if (cursor is not PagerSampleCursor named)
        {
            return "none";
        }

        return $"{ListQuery.Name(named.Position)} {named.Number}";
    }

    #endregion Private Methods
}
