namespace HTMX.Application.Web.Pages.Components.Menu;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a menu as the brand gives it, a short list of actions on one thing: <c>menu</c> on the popover, which the
/// browser places 4px below the button that opens it, right edges aligned, or above it when there is no room below;
/// and then its parts:
/// <list type="bullet">
/// <item><description><c>header</c>, which says whose menu it is, above the items;</description></item>
/// <item><description><c>title</c>, the name of the group of items after it;</description></item>
/// <item><description><c>item</c>, a link or a button, which may be disabled;</description></item>
/// <item><description><c>danger</c>, an action that cannot be undone, which comes last;</description></item>
/// <item><description><c>choice</c>, a label around a checkbox or a radio button;</description></item>
/// <item><description><c>hint</c>, the key that presses an item while the menu is open, at its
/// right.</description></item>
/// </list>
/// A plain <c>&lt;hr&gt;</c> separates groups.
/// </summary>
/// <remarks>
/// A menu with more items than fit in 320px scrolls. A key hint shows only where script runs, since the application's
/// script is what presses the item. Tailwind finds the class names it generates by reading this file, so each is
/// written out whole. A browser that cannot place the menu by its button shows it in the middle of the window. It sits
/// beside the Menu page, which shows a menu and its parts, so that the component is one folder; the base class it
/// shares with the other components stays in TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class MenuTagHelper : ComponentTagHelper
{
    private const string Name = "menu";

    private const string Menu =
        "inset-auto mx-0 mt-1 mb-0 max-h-[min(320px,100dvh_-_2_*_var(--space-4))] min-w-[180px] overflow-y-auto "
        + "rounded-lg border border-line bg-surface p-1 text-fg shadow-popup [position-area:bottom_span-left] "
        + "[position-try-fallbacks:flip-block,flip-inline,flip-block_flip-inline] "
        + "not-supports-[position-area:bottom]:inset-0 not-supports-[position-area:bottom]:m-auto "
        + "not-supports-[position-area:bottom]:h-fit [&>hr]:my-1 [&>hr]:border-t [&>hr]:border-line";

    // What every item shares: a row the menu's width, its 18px icon, and the wash under the pointer.
    private const string Shared =
        "flex h-control w-full cursor-pointer items-center gap-2 rounded-sm px-2 text-left whitespace-nowrap "
        + "hover:bg-surface-hover hover:no-underline [&>svg]:size-[18px] [&>svg]:flex-none disabled:cursor-not-allowed "
        + "disabled:bg-transparent disabled:text-fg-disabled disabled:[&>svg]:text-fg-disabled "
        + "forced-colors:disabled:text-[color:GrayText]";

    private const string Item = Shared + " text-fg [&>svg]:text-icon";

    private const string Danger = Shared + " text-danger [&>svg]:text-danger";

    // A label is the whole row, so that a press anywhere on it changes its control.
    private const string Choice = Shared + " text-fg has-disabled:cursor-not-allowed has-disabled:text-fg-disabled "
        + "forced-colors:has-disabled:text-[color:GrayText]";

    private const string Header = "mb-1 grid border-b border-line px-2 pt-1 pb-2 [&>:last-child]:text-xs "
        + "[&>:last-child]:text-fg-muted [&>strong]:text-fg";

    private const string Title = "px-2 pt-2 pb-1 text-xs font-semibold text-fg-muted";

    private const string Hint = "ml-auto hidden pl-4 htmx:inline-flex";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Menu,
            "item" =>
                Item,
            "danger" =>
                Danger,
            "choice" =>
                Choice,
            "header" =>
                Header,
            "title" =>
                Title,
            "hint" =>
                Hint,
            _ =>
                throw new InvalidOperationException(
                    "A menu's parts are header, title, item, danger, choice and hint, or none for the menu itself, not "
                    + $"\"{part}\"."),
        };
    }
}
