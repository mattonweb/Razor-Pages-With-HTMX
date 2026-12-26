namespace HTMX.Application.Web.Pages.Components.Toasts;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a toast as the brand gives it, a short message about an action that just ran: <c>toast="region"</c> on the
/// one live region toasts appear in, which the layout writes, <c>toast</c> on a toast, and <c>toast="message"</c> on
/// its message, which takes the room before Undo and Dismiss. <c>toast="success"</c>, <c>"warning"</c> or
/// <c>"danger"</c> on a toast colors the icon it holds; <c>toast="neutral"</c> is the same as none.
/// </summary>
/// <remarks>
/// The region is fixed 24px above the bottom of the window, centered, never nearer than 16px to its sides, and lets
/// clicks through around its toasts, which stack 8px apart. A toast rises and fades in, and fades away by itself after
/// 8 seconds (<c>animate-toast</c>), the fade waiting while the pointer or the keyboard is on it; the application's
/// script removes it then, or when Dismiss is pressed, and raises the region above a bar it would cover, finding each
/// by an id or a <c>data-</c> attribute rather than these classes. In forced colors its face and shadow are gone, so
/// it keeps a border. Tailwind finds the class names it generates by reading this file, so each is written out whole.
/// It sits beside the Toast page, so that the component is one folder, named Toasts so that its namespace hides no
/// page's <see cref="Pages.Toast"/>; the partial views that draw a toast, <c>_Toast</c> and <c>_ToastUpdate</c>, stay
/// in Pages/Shared, where every page finds them by name.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class ToastTagHelper : ComponentTagHelper
{
    private const string Name = "toast";

    private const string Region = "pointer-events-none fixed bottom-6 left-1/2 z-50 grid w-max "
        + "max-w-[calc(100vw-2*var(--space-4))] -translate-x-1/2 justify-items-center gap-2";

    private const string Toast = "pointer-events-auto flex min-h-11 animate-toast items-center gap-3 rounded-lg "
        + "bg-inverse py-2 pr-2 pl-4 text-on-inverse shadow-popup forced-colors:border "
        + "hover:[animation-play-state:running,paused] focus-within:[animation-play-state:running,paused]";

    private const string Message = "flex-1";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null or "neutral" =>
                Toast,
            "success" =>
                Toast + " [&>svg]:text-success-on-inverse",
            "warning" =>
                Toast + " [&>svg]:text-warning-on-inverse",
            "danger" =>
                Toast + " [&>svg]:text-danger-on-inverse",
            "region" =>
                Region,
            "message" =>
                Message,
            _ =>
                throw new InvalidOperationException(
                    "A toast's tone is neutral, success, warning or danger, and its part region or message, "
                    + $"not \"{part}\"."),
        };
    }
}
