namespace HTMX.Application.Web.Pages.Components.Pager;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Chooses the page numbers a pager shows, as the brand gives them: every page up to seven, and of more, seven places:
/// the first page, the last, the current one with those next to it, and a gap where pages are left out.
/// </summary>
public static class PagerNumbers
{
    // How many places a pager has, for a number or a gap each.
    private const int Places = 7;

    // How many numbers in a row show at an end the current page is near: up to four pages in from the end, the page
    // after it still shows, and with a gap and the page at the other end that fills every place.
    private const int Run = Places - 2;

    /// <summary>
    /// Chooses the numbers around a page.
    /// </summary>
    /// <param name="current">The current page, from 1.</param>
    /// <param name="last">The last page, which is how many there are.</param>
    /// <returns>The numbers in order, with <see langword="null"/> for each gap.</returns>
    public static IReadOnlyList<int?> Around(int current, int last)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(last, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(current, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(current, last);
        if (last <= Places)
        {
            return From(1, last);
        }

        if (current < Run)
        {
            return [.. From(1, Run), null, last];
        }

        if (current > last - Run + 1)
        {
            return [1, null, .. From(last - Run + 1, Run)];
        }

        return [1, null, .. From(current - 1, 3), null, last];
    }

    /// <summary>
    /// Counts from a page.
    /// </summary>
    /// <param name="first">The first page.</param>
    /// <param name="count">How many pages.</param>
    /// <returns>The pages, in order.</returns>
    private static int?[] From(int first, int count)
    {
        return [.. Enumerable.Range(first, count).Select(static page => (int?)page)];
    }
}
