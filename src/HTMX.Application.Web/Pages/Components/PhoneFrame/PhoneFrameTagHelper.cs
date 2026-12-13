namespace HTMX.Application.Web.Pages.Components.PhoneFrame;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a phone frame as the brand gives it, a view shown as a phone would show it: <c>phone-frame</c> on the
/// <c>figure</c>; <c>phone-frame="body"</c> on the phone's body, <c>phone-frame="speaker"</c> on the empty element at
/// its top, and <c>phone-frame="screen"</c> on what it shows; and <c>phone-frame="caption"</c> on the
/// <c>figcaption</c> under it.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Phone frame page, so that the component is one folder; the base class it shares with the other components stays
/// in TagHelpers.
/// </para>
/// <para>
/// The speaker is a border rather than a fill, so that forced colors keep it, and is hidden from assistive technology,
/// since it only decorates. The figure is named by its caption, as any figure is.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class PhoneFrameTagHelper : ComponentTagHelper
{
    private const string Name = "phone-frame";

    // No wider than its place, even as an item of a grid, the body centered in it with the caption under it.
    private const string Frame = "grid min-w-0 justify-items-center gap-2";

    private const string Body = "w-full max-w-72 rounded-3xl border border-line-input bg-page p-2 shadow-card";

    private const string Speaker = "mx-auto mb-2 block h-1 w-12 rounded-full border-2 border-line-input";

    // Its corners clip what it shows.
    private const string Screen = "block min-h-100 overflow-hidden rounded-lg border border-line bg-surface";

    private const string Caption = "text-center text-sm text-fg-muted";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Frame,
            "body" =>
                Body,
            "speaker" =>
                Speaker,
            "screen" =>
                Screen,
            "caption" =>
                Caption,
            _ =>
                throw new InvalidOperationException(
                    "A phone frame's parts are body, speaker, screen and caption, or none for its frame, "
                    + $"not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // The speaker only decorates.
        if (part == "speaker")
        {
            output.Attributes.SetAttribute("aria-hidden", "true");
        }
    }
}
