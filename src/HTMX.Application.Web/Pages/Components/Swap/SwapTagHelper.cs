namespace HTMX.Application.Web.Pages.Components.Swap;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a swap as the brand gives it, a button that shows whether something is on by which of two icons it holds:
/// <c>swap</c> on the button, which says its state in <c>aria-pressed</c>, and <c>swap="off"</c> and <c>swap="on"</c>
/// on its two icons.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Swap page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// The stylesheet shows the icons from <c>aria-pressed</c> alone: the on icon sits over the off icon, and while the
/// button is pressed the off icon turns a quarter turn away and shrinks as it fades, and the on icon turns in from a
/// quarter turn back. The icons only turn when the button that holds them is kept as the server's answer changes its
/// state, as a morph keeps it; with reduced motion they change at once.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class SwapTagHelper : ComponentTagHelper
{
    private const string Name = "swap";

    // The button holds the on icon over the off icon.
    private const string Holder = "relative";

    private const string Turning = "transition-[opacity,rotate,scale] duration-150 motion-reduce:transition-none";

    private const string Off = Turning + " in-aria-pressed:rotate-90 in-aria-pressed:scale-50 in-aria-pressed:opacity-0";

    // The on icon sits over the off icon, filled: important, since an icon's own fill-none would win otherwise.
    private const string On = Turning + " absolute inset-0 m-auto -rotate-90 scale-50 fill-current! text-warning "
        + "opacity-0 in-aria-pressed:rotate-0 in-aria-pressed:scale-100 in-aria-pressed:opacity-100";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Holder,
            "off" =>
                Off,
            "on" =>
                On,
            _ =>
                throw new InvalidOperationException(
                    $"A swap's parts are off and on, or none for the button, not \"{part}\"."),
        };
    }
}
