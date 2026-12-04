namespace HTMX.Application.Web.Pages.Components.Pager;

using System;
using System.Collections.Generic;
using System.Linq;
using HTMX.Adapter.Customers.Contracts;

/// <summary>
/// The invented orders the Pager page's sample list shows, and how a page of them is read: by key, as the record lists
/// page, seeking past the order a cursor names rather than skipping a number of rows.
/// </summary>
public static class PagerSamples
{
    // How many orders there are: enough for 13 pages of 10, and 2 of 100, so that every page size has a Next.
    private const int Count = 128;

    // The first order's number. Every number in the application starts at 10001.
    private const long FirstNumber = 10001;

    // The invented people who place the orders, in turn.
    private static readonly string[] People =
        ["Pat Example", "Sam Sample", "Alex Placeholder", "Casey Mockup", "Drew Stub", "Jordan Demo"];

    // The day the first order was placed; each order after it was placed a day later.
    private static readonly DateOnly FirstDay = new DateOnly(2026, 7, 26);

    /// <summary>
    /// Gets every order, in order of number: Order 10001 to Order 10128.
    /// </summary>
    public static IReadOnlyList<PagerSample> All { get; } = [.. Enumerable.Range(0, Count).Select(Create)];

    /// <summary>
    /// Reads one page of the orders, in order of number, from where a cursor says it lies, with the cursors for the
    /// pages either side. A cursor that names no order, or that leaves too little to show, gives the first page.
    /// </summary>
    /// <param name="cursor">Where the page lies, or <see langword="null"/> for the first page.</param>
    /// <param name="size">How many orders a page holds.</param>
    /// <returns>The page.</returns>
    public static PagerSamplePage Read(PagerSampleCursor? cursor, int size)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(size);
        PagerSample[] read = ReadFrom(cursor, size);
        if (IsTooShort(cursor, size, read))
        {
            return Cut(ReadFrom(null, size), null, size);
        }

        return Cut(read, cursor, size);
    }

    /// <summary>
    /// Invents one order.
    /// </summary>
    /// <param name="index">Where it comes in the list, from 0.</param>
    /// <returns>The order.</returns>
    private static PagerSample Create(int index)
    {
        return new PagerSample
        {
            Number = FirstNumber + index,
            PlacedBy = People[index % People.Length],
            PlacedOn = FirstDay.AddDays(index),
        };
    }

    /// <summary>
    /// Reads the orders on the cursor's side of its order, nearest first, one more than a page holds: that one more, if
    /// it is there, shows that another page lies beyond, without counting.
    /// </summary>
    /// <param name="cursor">Where the page lies, or <see langword="null"/> for the first page.</param>
    /// <param name="size">How many orders a page holds.</param>
    /// <returns>The orders read: highest number first before the cursor, lowest first otherwise.</returns>
    private static PagerSample[] ReadFrom(PagerSampleCursor? cursor, int size)
    {
        return cursor switch
        {
            PagerSampleCursor { Position: CursorPosition.Before } before =>
                [.. All.Where(sample => sample.Number < before.Number)
                    .OrderByDescending(static sample => sample.Number)
                    .Take(size + 1)],
            PagerSampleCursor after =>
                [.. All.Where(sample => sample.Number > after.Number).Take(size + 1)],
            _ =>
                [.. All.Take(size + 1)],
        };
    }

    /// <summary>
    /// Says whether a cursor gave too little to show: it names no order, nothing lies past it, or a short page lies
    /// before it, which means the page reached the start of the list, and the first page, read forwards, should be
    /// shown whole instead.
    /// </summary>
    /// <param name="cursor">Where the page lies, or <see langword="null"/> for the first page.</param>
    /// <param name="size">How many orders a page holds.</param>
    /// <param name="read">The orders read for the page.</param>
    /// <returns><see langword="true"/> when the first page should be read instead.</returns>
    private static bool IsTooShort(PagerSampleCursor? cursor, int size, PagerSample[] read)
    {
        if (cursor is not PagerSampleCursor named)
        {
            return false;
        }

        bool known = All.Any(sample => sample.Number == named.Number);
        bool backwards = named.Position == CursorPosition.Before;
        return !known || read.Length == 0 || (backwards && read.Length < size);
    }

    /// <summary>
    /// Turns the orders read into a page in order of number, with the cursors for the pages either side. The one more
    /// read, if any, is dropped, since it only showed that another page lies beyond.
    /// </summary>
    /// <param name="read">The orders read, in the order they were read.</param>
    /// <param name="cursor">Where the page lies, or <see langword="null"/> for the first page.</param>
    /// <param name="size">How many orders a page holds.</param>
    /// <returns>The page.</returns>
    private static PagerSamplePage Cut(PagerSample[] read, PagerSampleCursor? cursor, int size)
    {
        bool backwards = cursor is PagerSampleCursor { Position: CursorPosition.Before };
        bool more = read.Length > size;
        PagerSample[] shown = [.. read.Take(size)];
        PagerSample[] items = backwards ? [.. Enumerable.Reverse(shown)] : shown;

        // Read forwards, the one more means a next page, and any cursor means a previous one. Read backwards, it is the
        // other way round.
        bool hasPrevious = backwards ? more : cursor is not null;
        bool hasNext = backwards || more;
        return new PagerSamplePage
        {
            Items = items,
            Previous = hasPrevious ? new PagerSampleCursor(items[0].Number, CursorPosition.Before) : null,
            Next = hasNext ? new PagerSampleCursor(items[items.Length - 1].Number, CursorPosition.After) : null,
        };
    }
}
