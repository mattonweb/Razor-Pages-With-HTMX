namespace HTMX.Application.Web.Pages.Components.Pager;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a pager as the brand gives it, in three columns: <c>pager</c> on the pager itself, at the foot of a list's
/// card, or <c>pager="head"</c> on one at the head of the card, between its header and a list that grows as its last
/// row comes into view, or <c>pager="compact"</c> on one line at any width, for a small card; <c>pager="summary"</c>
/// on the range shown, at the left; <c>pager="pages"</c> on Previous and Next, in the middle; and <c>pager="size"</c>
/// on the Rows per page form, at the right. On a card narrower than 576px the range and Rows per page share the first
/// line and Previous and Next take the second, centered. A list that counts its pages has <c>pager="numbers"</c>
/// between Previous and Next, a list of links, each <c>pager="number"</c>, with <c>pager="gap"</c> where pages are
/// left out, and <c>pager="label"</c> on the words Previous and Next, which leave their arrows alone on a narrow
/// card.
/// </summary>
/// <remarks>
/// A list that grows has Load more in place of Previous and Next and no Rows per page. Its view writes Load more into
/// the pager with no part, so it takes the first free place: the middle, or on a narrow card the right of the first
/// line. A list that stops short of every record says so in <c>pager="pages"</c> instead.
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. The view hides the
/// Rows per page form's Apply button with <c>htmx:hidden</c>, as the filter box's.
/// </para>
/// <para>
/// It sits beside the Pager page, which shows a list paged by key, so that the component is one folder; the base class
/// it shares with the other components stays in TagHelpers.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class PagerTagHelper : ComponentTagHelper
{
    private const string Name = "pager";

    // The pager's columns, the same at the foot of a card and at its head. On a narrow card the middle part's own
    // margin sets it 12px below the first line, rather than a gap between the rows, so that a pager with nothing in
    // the middle, as a list that grows has, ends with its first line.
    private const string Columns =
        "grid grid-cols-[1fr_auto_1fr] items-center gap-x-3 border-line px-4 py-3 text-sm "
        + "[grid-template-areas:'summary_pages_size'] @max-xl:grid-cols-[1fr_auto] "
        + "@max-xl:[grid-template-areas:'summary_size'_'pages_pages']";

    // At the foot, the pager's border is above it, between it and the list; at the head, below it.
    private const string Foot = "border-t " + Columns;

    private const string Head = "border-b " + Columns;

    private const string Summary = "text-fg-muted [grid-area:summary]";

    private const string Pages = "flex gap-2 [grid-area:pages] @max-xl:mt-3 @max-xl:justify-self-center "
        + "@max-xl:has-[>ul]:flex-wrap @max-xl:has-[>ul]:justify-center";

    // The numbers, between Previous and Next, or on a narrow card on a line of their own under them.
    private const string Numbers = "m-0 flex list-none flex-wrap items-center gap-1 p-0 @max-xl:order-last "
        + "@max-xl:basis-full @max-xl:justify-center @max-xl:gap-0";

    // A page's number, and the current one's, filled and in forced colors the theme's highlight.
    private const string Number =
        "inline-flex h-control min-w-8 items-center justify-center rounded-sm px-1 text-fg tabular-nums "
        + "hover:bg-surface-hover hover:no-underline aria-[current=page]:bg-accent-subtle "
        + "aria-[current=page]:font-semibold aria-[current=page]:text-accent @max-xl:min-w-6 @max-xl:px-0 "
        + "forced-colors:aria-[current=page]:bg-[color:Highlight] "
        + "forced-colors:aria-[current=page]:text-[color:HighlightText] "
        + "forced-colors:aria-[current=page]:forced-color-adjust-none";

    // As wide as a number, so that the numbers stay where they are from page to page.
    private const string Gap = "min-w-8 text-center text-fg-muted @max-xl:min-w-6";

    // The word on a Previous or a Next beside numbers, out of sight on a narrow card, where the arrow stands alone.
    private const string Label = "@max-xl:sr-only";

    // One line at any width: the range at the left and the two arrows at the right.
    private const string Compact =
        "flex items-center justify-between gap-3 border-t border-line px-4 py-2 text-sm [&>nav]:mt-0";

    private const string Size =
        "flex items-center gap-2 justify-self-end text-fg-muted [grid-area:size] [&>select]:tabular-nums";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Foot,
            "head" =>
                Head,
            "compact" =>
                Compact,
            "numbers" =>
                Numbers,
            "number" =>
                Number,
            "gap" =>
                Gap,
            "label" =>
                Label,
            "summary" =>
                Summary,
            "pages" =>
                Pages,
            "size" =>
                Size,
            _ =>
                throw new InvalidOperationException(
                    "A pager's parts are summary, pages, numbers, number, gap, label and size, or head for a pager at "
                    + "the head of its card, compact for one on one line, or none for one at the foot, not "
                    + $"\"{part}\"."),
        };
    }
}
