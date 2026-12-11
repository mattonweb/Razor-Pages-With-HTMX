namespace HTMX.Application.Web.Pages.Components.Kbd;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a key the user presses as the brand gives it, a keycap: <c>kbd</c> on a <c>&lt;kbd&gt;</c> that holds one
/// key's name, and <c>kbd="keys"</c> on a <c>&lt;kbd&gt;</c> around the keys of a combination, which HTML nests that
/// way, with a <c>+</c> between each key and the next.
/// </summary>
/// <remarks>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Kbd page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class KbdTagHelper : ComponentTagHelper
{
    private const string Name = "kbd";

    private const string Key = "inline-flex h-5 min-w-5 items-center justify-center rounded-sm border border-b-2 "
        + "border-line bg-surface px-1.5 font-mono text-xs text-fg";

    private const string Keys = "inline-flex items-center gap-1 font-sans text-xs text-fg-muted";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Key,
            "keys" =>
                Keys,
            _ =>
                throw new InvalidOperationException(
                    $"A kbd's part is keys, or none for one key, not \"{part}\"."),
        };
    }
}
