namespace HTMX.Application.Web.Pages.Components.Pager;

using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// One page of the Pager page's sample orders, found by its number: the page asked for, or the nearest there is.
/// </summary>
/// <remarks>
/// Reading by number means counting past every order before the page, which a database does by reading them, so the
/// record lists page by key instead. It buys a page the reader can go straight to, and a range that says where the
/// page lies.
/// </remarks>
public sealed record PagerSampleNumberedPage
{
    /// <summary>
    /// How many orders a page holds.
    /// </summary>
    public const int Size = 5;

    /// <summary>
    /// Initializes a new instance of the <see cref="PagerSampleNumberedPage"/> class.
    /// </summary>
    /// <param name="asked">The page's number, as sent, or <see langword="null"/> for the first.</param>
    public PagerSampleNumberedPage(int? asked)
    {
        int total = PagerSamples.All.Count;
        this.Last = (total + Size - 1) / Size;
        this.Number = Math.Clamp(asked ?? 1, 1, this.Last);
        int skipped = (this.Number - 1) * Size;
        this.Items = [.. PagerSamples.All.Skip(skipped).Take(Size)];
        this.From = skipped + 1;
        this.To = skipped + this.Items.Count;
    }

    /// <summary>
    /// Gets the page's number, from 1.
    /// </summary>
    public int Number { get; }

    /// <summary>
    /// Gets the last page's number.
    /// </summary>
    public int Last { get; }

    /// <summary>
    /// Gets the page's orders, in order of number.
    /// </summary>
    public IReadOnlyList<PagerSample> Items { get; }

    /// <summary>
    /// Gets the position of the page's first order in the list, from 1.
    /// </summary>
    public int From { get; }

    /// <summary>
    /// Gets the position of the page's last order.
    /// </summary>
    public int To { get; }
}
