namespace HTMX.Application.Web.Pages.Components.ProgressBar;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a progress bar as the brand gives it, how far a task with a known end has got: <c>progress-bar</c> on a
/// <c>&lt;progress&gt;</c>, whose <c>max</c> and <c>value</c> say how far, as wide as the field it sits in. The element
/// gives the bar the progressbar role, its value and its maximum, and the field's label names it.
/// </summary>
/// <remarks>
/// The element is the track, 8px high and fully rounded, and the part done is a pseudo-element the browser draws:
/// <c>::-webkit-progress-value</c> in Edge, Chrome and Safari, <c>::-moz-progress-bar</c> in Firefox. Tailwind writes
/// each arbitrary variant in a rule of its own, which matters, since a browser drops a whole rule for one selector it
/// does not know. <c>appearance-none</c> lets the parts be styled at all. In forced colors the track keeps a border and
/// the part done is the theme's highlight, kept as it is, since a fill would otherwise take the window's color.
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Progress bar page, so that the component is one folder; the base class it shares with the other components stays
/// in TagHelpers.
/// </remarks>
[HtmlTargetElement("progress", Attributes = Name)]
public sealed class ProgressBarTagHelper : ComponentTagHelper
{
    private const string Name = "progress-bar";

    private const string Bar = "block h-2 w-full appearance-none overflow-hidden rounded-full border-0 bg-neutral-line "
        + "[&::-webkit-progress-bar]:bg-transparent "
        + "[&::-webkit-progress-value]:rounded-full [&::-webkit-progress-value]:bg-accent "
        + "[&::-moz-progress-bar]:rounded-full [&::-moz-progress-bar]:bg-accent "
        + "forced-colors:border forced-colors:border-[color:CanvasText] "
        + "forced-colors:[&::-webkit-progress-value]:bg-[color:Highlight] "
        + "forced-colors:[&::-webkit-progress-value]:forced-color-adjust-none "
        + "forced-colors:[&::-moz-progress-bar]:bg-[color:Highlight] "
        + "forced-colors:[&::-moz-progress-bar]:forced-color-adjust-none";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Bar,
            _ =>
                throw new InvalidOperationException(
                    $"A progress bar has no parts or kinds, so \"{part}\" is not one of them."),
        };
    }
}
