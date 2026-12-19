namespace HTMX.Application.Web.Pages.Components.Grid;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a grid as the brand gives it, a table of records: <c>grid</c> on the table, or <c>grid="stack"</c> on a table
/// whose rows are each read on their own, such as a reference table whose last column is a sentence, and on its parts:
/// <list type="bullet">
/// <item><description><c>scroll</c>, the element around the table, which scrolls sideways when the card is too
/// narrow;</description></item>
/// <item><description><c>select</c>, a header or cell of the selection column, first in each row, which holds a
/// checkbox, or a radio in a picker; a row whose box is checked is filled with the accent's subtle
/// color;</description></item>
/// <item><description><c>sort</c>, a sortable column's header link, whose arrow shows on the sorted column, the one
/// whose header says <c>aria-sort</c>, and under the pointer or the keyboard;</description></item>
/// <item><description><c>title</c>, the title cell: a link to the record, or its name in a <c>strong</c> where it has
/// no page, and an optional second line, or, beside a selection column, the label of its box;</description></item>
/// <item><description><c>number</c>, a header or cell in a column of numbers;</description></item>
/// <item><description><c>actions</c>, the last cell, which holds the row's menu button;</description></item>
/// <item><description><c>archived</c>, a row whose record is archived, among rows that are not.</description></item>
/// </list>
/// The header and body cells take their look from the table, so the view writes them as plain HTML, and the rows fade
/// while the card around the table waits for an answer. The row a side panel shows says <c>aria-selected="true"</c>
/// and is filled as a checked row is; neither takes the hover color. In forced colors, where the fill is lost, the
/// selected row is outlined in the theme's highlight.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Grid page, which shows each part, so that the component is one folder; the base class it shares with the other
/// components stays in TagHelpers.
/// </para>
/// <para>
/// The cells' look is written inside <c>:where()</c>, which weighs nothing, so that a part on a cell, such as
/// <c>number</c>'s alignment, wins over it; Tailwind's typography plugin keeps its styles light the same way. The
/// title link's color is a custom property, <c>--grid-title</c>, which an archived row sets for its cells.
/// </para>
/// <para>
/// A stacking grid is a grid on a card at least <c>xl</c> wide, 36rem. On a narrower card each of its rows becomes a
/// block: the cells but the last on one line, wrapping as they need, and the last cell under them across the row, so
/// that a sentence there is not squeezed into a column a word wide. Its header row is hidden from sight but kept, so
/// that a screen reader still names each cell's column; the table keeps its rows and cells for assistive technology
/// though their display changes, as browsers do today, which a browser test checks in Edge's accessibility tree.
/// </para>
/// <para>
/// The scroll box is positioned, so that a visually hidden label anywhere in the table, such as the actions column's
/// header or the name of the record a row's button acts on, which is positioned absolutely, is placed by the scroll
/// box and stays inside it: placed by the card instead, it stood past the table's right edge and made the window
/// scroll sideways on a narrow screen.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class GridTagHelper : ComponentTagHelper
{
    private const string Name = "grid";

    private const string Grid =
        "w-full border-collapse [--grid-title:var(--accent)] "
        + "[:where(&_th)]:h-10 [:where(&_th)]:border-b [:where(&_th)]:border-line [:where(&_th)]:px-4 "
        + "[:where(&_th)]:text-left [:where(&_th)]:text-sm [:where(&_th)]:font-semibold "
        + "[:where(&_th)]:whitespace-nowrap [:where(&_th)]:text-fg-muted "
        + "[:where(&_td)]:h-row [:where(&_td)]:border-b [:where(&_td)]:border-line [:where(&_td)]:px-4 "
        + "[:where(&_td)]:py-2 [:where(&_td)]:align-middle "
        + "[&_tbody_tr:last-child_td]:border-b-0 "
        + "[&_tbody_tr:hover:not([aria-selected=true],:has(input:checked))]:bg-surface-hover "
        + "[&_tbody_tr:has(input:checked)]:bg-accent-subtle [&_tbody_tr[aria-selected=true]]:bg-accent-subtle "
        + "forced-colors:[&_tbody_tr[aria-selected=true]]:outline-2 "
        + "forced-colors:[&_tbody_tr[aria-selected=true]]:-outline-offset-2 "
        + "forced-colors:[&_tbody_tr[aria-selected=true]]:outline-[Highlight] "
        + "in-busy:[&>tbody]:opacity-50 in-busy:[&>tbody]:transition-opacity in-busy:[&>tbody]:duration-200 "
        + "in-busy:[&>tbody]:ease-[ease]";

    private const string Stack =
        "@max-xl:block @max-xl:[&>thead]:sr-only @max-xl:[&>tbody]:block "
        + "@max-xl:[&_tbody_tr]:flex @max-xl:[&_tbody_tr]:flex-wrap @max-xl:[&_tbody_tr]:items-center "
        + "@max-xl:[&_tbody_tr]:gap-x-4 @max-xl:[&_tbody_tr]:gap-y-1 @max-xl:[&_tbody_tr]:px-4 "
        + "@max-xl:[&_tbody_tr]:py-3 @max-xl:[&_tbody_tr]:border-b @max-xl:[&_tbody_tr]:border-line "
        + "@max-xl:[&_tbody_tr:last-child]:border-b-0 @max-xl:[&_td]:h-auto @max-xl:[&_td]:border-0 "
        + "@max-xl:[&_td]:p-0 @max-xl:[&_td]:whitespace-normal @max-xl:[&_td:last-child]:basis-full";

    private const string StackingGrid = Grid + " " + Stack;

    private const string Scroll = "relative overflow-x-auto";

    private const string Select = "w-[1%] pr-0";

    private const string Sort =
        "inline-flex items-center gap-1 text-inherit hover:text-fg hover:no-underline [&>svg]:opacity-0 "
        + "hover:[&>svg]:opacity-100 focus-visible:[&>svg]:opacity-100 [[aria-sort]>&]:text-fg "
        + "[[aria-sort]>&>svg]:opacity-100";

    private const string Title =
        "[&>a]:block [&>a]:font-semibold [&>a]:text-(--grid-title) [&>strong]:block [&>strong]:font-semibold "
        + "[&>label]:block [&>label]:cursor-pointer [&>label]:font-semibold [&>span]:block [&>span]:text-sm "
        + "[&>span]:text-fg-muted";

    private const string Number = "text-right tabular-nums";

    private const string Actions = "w-[1%] py-0 text-right whitespace-nowrap";

    private const string Archived = "text-fg-muted [--grid-title:var(--text-muted)]";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Grid,
            "stack" =>
                StackingGrid,
            "scroll" =>
                Scroll,
            "select" =>
                Select,
            "sort" =>
                Sort,
            "title" =>
                Title,
            "number" =>
                Number,
            "actions" =>
                Actions,
            "archived" =>
                Archived,
            _ =>
                throw new InvalidOperationException(
                    "A grid's parts are scroll, select, sort, title, number, actions and archived, or none for "
                    + $"the table itself, or stack for a table whose rows stack on a narrow card, not \"{part}\"."),
        };
    }
}
