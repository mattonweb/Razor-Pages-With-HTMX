namespace HTMX.Application.Web.Pages.Components.ThemeController;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a theme controller as the brand gives it, three icon-only buttons in a track, one pressed:
/// <c>theme-controller</c> on the group, and <c>theme-controller="option"</c> on each button, which says in
/// <c>aria-pressed</c> whether it is the choice.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Theme controller page, so that the component is one folder; the base class it shares with the other components
/// stays in TagHelpers.
/// </para>
/// <para>
/// In forced colors the pressed button's face and shadow are gone, so it takes the theme's highlight, by name, and
/// adjusts no colors, as the side nav's current link does.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class ThemeControllerTagHelper : ComponentTagHelper
{
    private const string Name = "theme-controller";

    // The track, as a segmented control's.
    private const string Track = "inline-flex flex-none items-center gap-0.5 rounded-sm bg-neutral-subtle p-0.5";

    private const string Option =
        "inline-grid size-7 place-items-center rounded-[3px] text-fg-muted hover:text-fg [&_svg]:size-[18px] "
        + "aria-pressed:bg-surface aria-pressed:text-fg aria-pressed:shadow-card "
        + "forced-colors:aria-pressed:bg-[color:Highlight] forced-colors:aria-pressed:text-[color:HighlightText] "
        + "forced-colors:aria-pressed:forced-color-adjust-none";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Track,
            "option" =>
                Option,
            _ =>
                throw new InvalidOperationException(
                    $"A theme controller's part is option, or none for its group, not \"{part}\"."),
        };
    }
}
