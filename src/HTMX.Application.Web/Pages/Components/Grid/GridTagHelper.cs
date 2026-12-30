namespace HTMX.Application.Web.Pages.Components.Grid;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a grid as the brand gives it, a table of records: <c>grid</c> on the table, or <c>grid="stack"</c> on a table
/// whose rows are each read on their own, such as a reference table whose last column is a sentence. A table may have a
/// <c>grid-size</c> of <c>dense</c>, <c>medium</c> or <c>roomy</c>, the <c>grid-design</c> <c>striped</c>, and a
/// <c>grid-sticky</c> that says what stays in place as its frame scrolls: its <c>header</c>, its first <c>column</c>
/// or <c>both</c>. Its parts are:
/// <list type="bullet">
/// <item><description><c>scroll</c>, the element around the table, which scrolls sideways when the card is too
/// narrow;</description></item>
/// <item><description><c>frame</c>, the element around a table that keeps its header, which has a height of its own and
/// scrolls both ways;</description></item>
/// <item><description><c>select</c>, a header or cell of the selection column, first in each row, which holds a
/// checkbox, or a radio in a picker; a row whose box is checked is filled with the accent's subtle
/// color;</description></item>
/// <item><description><c>sort</c>, a sortable column's header link, or its button in a dialog, whose arrow shows on the sorted column, the one
/// whose header says <c>aria-sort</c>, and under the pointer or the keyboard;</description></item>
/// <item><description><c>title</c>, the title cell: a link to the record, or its name in a <c>strong</c> where it has
/// no page, and an optional second line, or, beside a selection column, the label of its box;</description></item>
/// <item><description><c>number</c>, a header or cell in a column of numbers;</description></item>
/// <item><description><c>actions</c>, the last cell, which holds the row's menu button;</description></item>
/// <item><description><c>archived</c>, a row whose record is archived, among rows that are not.</description></item>
/// </list>
/// The header, body and totals cells take their look from the table, so the view writes them as plain HTML, the totals
/// in a <c>tfoot</c>, and the rows fade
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
/// <para>
/// A cell that stays in place keeps the browser's own separate borders, with no space between them, since a collapsed
/// border belongs to the table and would scroll away from the cell. Its fill is its row's, inherited, so that it hides
/// what scrolls under it whatever state the row is in. The table is a stacking context of its own, so the cells that
/// stay above the others never rise above the rest of the page.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class GridTagHelper : ComponentTagHelper
{
    private const string Name = "grid";
    private const string SizeAttributeName = "grid-size";
    private const string DesignAttributeName = "grid-design";
    private const string StickyAttributeName = "grid-sticky";

    // What every table shares. How its borders meet comes before it, and the height of its rows after it.
    private const string Shared =
        " [--grid-title:var(--accent)] "
        + "[:where(&_th)]:border-b [:where(&_th)]:border-line [:where(&_th)]:px-4 "
        + "[:where(&_th)]:text-left [:where(&_th)]:text-sm [:where(&_th)]:font-semibold "
        + "[:where(&_th)]:whitespace-nowrap [:where(&_th)]:text-fg-muted "
        + "[:where(&_td)]:border-b [:where(&_td)]:border-line [:where(&_td)]:px-4 [:where(&_td)]:align-middle "
        + "[&_tbody_tr:last-child>*]:border-b-0 "
        + "[&_tbody_th]:font-normal [&_tbody_th]:text-fg "
        + "[&_tfoot_tr>*]:border-t-2 [&_tfoot_tr>*]:border-b-0 [&_tfoot_tr>*]:font-semibold [&_tfoot_tr>*]:text-fg "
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

    private const string Collapsed = "w-full border-collapse";

    private const string Separate = "isolate w-full border-separate border-spacing-0";

    private const string Dense = " [:where(&_th)]:h-8 [:where(&_td)]:h-8 [:where(&_td)]:py-1";

    private const string Medium = " [:where(&_th)]:h-10 [:where(&_td)]:h-row [:where(&_td)]:py-2";

    private const string Roomy = " [:where(&_th)]:h-10 [:where(&_td)]:h-14 [:where(&_td)]:py-3";

    // Every second row, a step short of the hover fill, and weighing less than it.
    private const string Striped =
        " [&_tbody_tr:where(:nth-child(even))]:bg-[color-mix(in_srgb,var(--bg)_60%,var(--surface))]";

    private const string StickyHeader =
        " [&>thead_th]:sticky [&>thead_th]:top-0 [&>thead_th]:z-10 [&>thead_th]:bg-surface";

    // The first column's cells are over the others, and its header's over the rest of the header.
    private const string StickyColumn =
        " [:where(&_tr)]:bg-surface [&_tr>:first-child]:sticky [&_tr>:first-child]:left-0 "
        + "[&_tr>:first-child]:z-1 [&_tr>:first-child]:border-r [&_tr>:first-child]:border-line "
        + "[&_tr>:first-child]:bg-inherit [&>thead_tr>th:first-child]:z-20";

    private const string Scroll = "relative overflow-x-auto";

    private const string Frame = "relative max-h-80 overflow-auto";

    private const string Select = "w-[1%] pr-0";

    private const string Sort =
        "inline-flex cursor-pointer items-center gap-1 text-inherit hover:text-fg hover:no-underline [&>svg]:opacity-0 "
        + "hover:[&>svg]:opacity-100 focus-visible:[&>svg]:opacity-100 [[aria-sort]>&]:text-fg "
        + "[[aria-sort]>&>svg]:opacity-100";

    private const string Title =
        "[&>a]:block [&>a]:font-semibold [&>a]:text-(--grid-title) [&>strong]:block [&>strong]:font-semibold "
        + "[&>label]:block [&>label]:cursor-pointer [&>label]:font-semibold [&>span]:block [&>span]:text-sm "
        + "[&>span]:text-fg-muted";

    private const string Number = "text-right tabular-nums";

    private const string Actions = "w-[1%] py-0 text-right whitespace-nowrap";

    private const string Archived = "text-fg-muted [--grid-title:var(--text-muted)]";

    /// <summary>
    /// Gets or sets how high the table's rows are: <c>medium</c>, the default, <c>dense</c> or <c>roomy</c>.
    /// </summary>
    [HtmlAttributeName(SizeAttributeName)]
    public string? Size { get; set; }

    /// <summary>
    /// Gets or sets the table's design: <c>striped</c>, or <see langword="null"/> for a plain one.
    /// </summary>
    [HtmlAttributeName(DesignAttributeName)]
    public string? Design { get; set; }

    /// <summary>
    /// Gets or sets what stays in place as the table's frame scrolls: its <c>header</c>, its first <c>column</c>,
    /// <c>both</c>, or <see langword="null"/> for nothing.
    /// </summary>
    [HtmlAttributeName(StickyAttributeName)]
    public string? Sticky { get; set; }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                this.TableClasses(),
            _ when (this.Size ?? this.Design ?? this.Sticky) is not null =>
                throw new InvalidOperationException(
                    $"Only a grid itself has a size, a design or a part that stays in place, not its \"{part}\"."),
            "stack" =>
                Collapsed + Shared + Medium + " " + Stack,
            "scroll" =>
                Scroll,
            "frame" =>
                Frame,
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
                    "A grid's parts are scroll, frame, select, sort, title, number, actions and archived, or none "
                    + $"for the table itself, or stack for a table whose rows stack on a narrow card, not \"{part}\"."),
        };
    }

    /// <summary>
    /// Gives the utilities of the table: how its borders meet, what every table shares, its size, its design and what
    /// stays in place.
    /// </summary>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The grid has no such size, design or part that stays.</exception>
    private string TableClasses()
    {
        string size = this.Size switch
        {
            null or "medium" =>
                Medium,
            "dense" =>
                Dense,
            "roomy" =>
                Roomy,
            _ =>
                throw new InvalidOperationException(
                    $"A grid's size is dense, medium or roomy, not \"{this.Size}\"."),
        };
        string design = this.Design switch
        {
            null =>
                string.Empty,
            "striped" =>
                Striped,
            _ =>
                throw new InvalidOperationException($"A grid's design is striped, or none, not \"{this.Design}\"."),
        };
        string sticky = this.Sticky switch
        {
            null =>
                string.Empty,
            "header" =>
                StickyHeader,
            "column" =>
                StickyColumn,
            "both" =>
                StickyHeader + StickyColumn,
            _ =>
                throw new InvalidOperationException(
                    $"A grid keeps its header, its column or both in place, not \"{this.Sticky}\"."),
        };
        return (this.Sticky is null ? Collapsed : Separate) + Shared + size + design + sticky;
    }
}
