namespace HTMX.Application.Web.Pages.Components.FileInput;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a file input as the brand gives it, a file chosen from the user's device: <c>file-input</c> on the
/// <c>&lt;input type="file"&gt;</c>, whose own button, which the browser writes, stands at its left edge.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// File input page, which sends a file with one, so that the component is one folder; the base class it shares with
/// the other components stays in TagHelpers.
/// </para>
/// <para>
/// The control's height, border and invalid look are those of every form control, in Styles/base.css. What is here is
/// the button, which Tailwind's <c>file:</c> variant reaches, and the room round it.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class FileInputTagHelper : ComponentTagHelper
{
    private const string Name = "file-input";

    // The button is the control's height less its two borders, and its one border is the line at its right.
    private const string Input =
        "cursor-pointer pr-3 pl-0 file:mr-3 file:h-[calc(var(--control-height)-2px)] file:cursor-pointer file:border-0 "
        + "file:border-r file:border-line-input file:bg-surface file:px-3 file:font-semibold file:text-fg "
        + "enabled:hover:file:bg-surface-hover disabled:cursor-not-allowed disabled:file:cursor-not-allowed "
        + "disabled:file:border-neutral-line disabled:file:bg-neutral-subtle disabled:file:text-fg-disabled";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part is null
            ? Input
            : throw new InvalidOperationException($"A file input has no parts, so it has none called \"{part}\".");
    }
}
