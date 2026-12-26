namespace HTMX.Application.Web.Pages.Components.DropZone;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a drop zone as the brand gives it, a large area that files are dropped on or chosen from, and the list of
/// those chosen: <c>drop-zone</c> on the area, which holds an icon, a line of words, a hint and an
/// <c>&lt;input type="file" multiple&gt;</c>; and <c>drop-zone="files"</c> on the list. In a file's row,
/// <c>drop-zone="picture"</c> is the square its picture or icon is in.
/// </summary>
/// <remarks>
/// <para>
/// Where script runs, the input covers the area and is out of sight, so the browser's own file input takes the click,
/// the keyboard and the drop. Without script it shows in the area as a file input, and names the files itself. The
/// application's script finds the field by <c>data-drop-zone</c>, lists the files the input holds and removes one.
/// </para>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Drop zone page, so that the component is one folder.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class DropZoneTagHelper : ComponentTagHelper
{
    private const string Name = "drop-zone";

    private const string Area =
        "relative grid justify-items-center gap-1 rounded-lg border border-line-input bg-surface p-6 text-center "
        + "hover:bg-surface-hover in-data-dropping:border-accent in-data-dropping:bg-accent-subtle "
        + "has-focus-visible:outline-2 has-focus-visible:outline-offset-2 has-focus-visible:outline-accent "
        + "forced-colors:has-focus-visible:outline-[color:Highlight] "
        + "forced-colors:in-data-dropping:border-[color:Highlight] "
        + "has-[[aria-invalid=true]]:border-danger has-disabled:border-neutral-line has-disabled:bg-neutral-subtle "
        + "has-disabled:text-fg-disabled [&>svg]:text-icon [&>p>strong]:text-accent "
        + "[@media(scripting:enabled)]:[&>input]:absolute [@media(scripting:enabled)]:[&>input]:inset-0 "
        + "[@media(scripting:enabled)]:[&>input]:size-full [@media(scripting:enabled)]:[&>input]:opacity-0 "
        + "[@media(scripting:none)]:[&>input]:mt-2";

    private const string Files = "[&>li]:px-0!";

    private const string Picture =
        "flex size-10 shrink-0 items-center justify-center overflow-hidden rounded-sm bg-neutral-subtle text-icon";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Area,
            "files" =>
                Files,
            "picture" =>
                Picture,
            _ =>
                throw new InvalidOperationException(
                    $"A drop zone's parts are files and picture, or none for the area itself, not \"{part}\"."),
        };
    }
}
