namespace HTMX.Application.Web.Pages.Components.ItemList;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a list as the brand gives it, items that are each read on their own, top to bottom: <c>list</c> on the
/// <c>ul</c>, or the <c>ol</c> whose order means something, and on two parts of each row:
/// <list type="bullet">
/// <item><description><c>main</c>, which takes the rest of the row's width and holds the title, a link or a
/// <c>strong</c>, and an optional second line in a <c>span</c>;</description></item>
/// <item><description><c>actions</c>, at the row's end, no wider than its content, which holds a chip, buttons or
/// links drawn as buttons, which on a card narrower than <c>xl</c> take a line of their own under the main part.
/// </description></item>
/// </list>
/// The rows and an icon that leads one take their look from the list, so the view writes them as plain HTML.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// List page, which shows each part, so that the component is one folder; the base class it shares with the other
/// components stays in TagHelpers.
/// </para>
/// <para>
/// The folder is ItemList, not List, because a namespace named List would hide <c>List&lt;T&gt;</c> from every other
/// file in the Components namespace. The parts are found only on a <c>div</c> or a <c>span</c>, so that an
/// <c>input</c>'s own <c>list</c> attribute, which names a <c>datalist</c>, is never taken for one.
/// </para>
/// </remarks>
[HtmlTargetElement("ul", Attributes = Name)]
[HtmlTargetElement("ol", Attributes = Name)]
[HtmlTargetElement("div", Attributes = Name)]
[HtmlTargetElement("span", Attributes = Name)]
public sealed class ListTagHelper : ComponentTagHelper
{
    private const string Name = "list";

    // The list, and through it each row and the icon that leads one.
    private const string List =
        "m-0 list-none p-0 [&>li]:flex [&>li]:min-h-row [&>li]:items-center [&>li]:gap-3 [&>li]:border-b "
        + "[&>li]:border-line [&>li]:px-4 [&>li]:py-3 [&>li:last-child]:border-b-0 [&>li>svg]:shrink-0 "
        + "[&>li>svg]:text-icon @max-xl:[&>li]:flex-wrap @max-xl:[&>li]:gap-y-2";

    // The title, on its own line and semibold, and the second line under it, muted; both break anywhere.
    private const string Main =
        "min-w-0 flex-1 wrap-anywhere [&>a]:block [&>a]:font-semibold [&>strong]:block [&>strong]:font-semibold "
        + "[&>span]:block [&>span]:text-sm [&>span]:text-fg-muted";

    // On a card narrower than xl, the actions take a line of their own under the main part, starting where it starts.
    private const string Actions =
        "flex shrink-0 flex-wrap items-center justify-end gap-2 @max-xl:basis-full @max-xl:justify-start "
        + "@max-xl:[li:has(>svg)>&]:pl-8";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                List,
            "main" =>
                Main,
            "actions" =>
                Actions,
            _ =>
                throw new InvalidOperationException(
                    $"A list's parts are main and actions, or none for the list itself, not \"{part}\"."),
        };
    }
}
