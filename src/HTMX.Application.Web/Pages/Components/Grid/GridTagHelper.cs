namespace HTMX.Application.Web.Pages.Components.Grid;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a grid as the brand gives it, a table of records: <c>grid</c> on the table, and on its parts:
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
/// while the card around the table waits for an answer.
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
        + "[&_tbody_tr:last-child_td]:border-b-0 [&_tbody_tr:hover]:bg-surface-hover "
        + "[&_tbody_tr:has(input:checked)]:bg-accent-subtle "
        + "in-busy:[&>tbody]:opacity-50 in-busy:[&>tbody]:transition-opacity in-busy:[&>tbody]:duration-200 "
        + "in-busy:[&>tbody]:ease-[ease]";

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
                    + $"the table itself, not \"{part}\"."),
        };
    }
}
