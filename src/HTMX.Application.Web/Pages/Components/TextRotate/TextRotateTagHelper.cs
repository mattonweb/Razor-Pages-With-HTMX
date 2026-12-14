namespace HTMX.Application.Web.Pages.Components.TextRotate;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a text rotate as the brand gives it, a few words that take turns in one place in a sentence:
/// <c>text-rotate</c> on the <c>span</c> that is the one-line box, and <c>text-rotate="words"</c> on the <c>span</c>
/// inside it that holds the words, each a <c>span</c> of its own.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Text rotate page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// The words part counts its words, two to four, into <c>--words</c>, which the theme's <c>text-rotate</c> animation
/// reads to step through them once and stop on the last; under reduced motion it stands on the last from the start.
/// It hides the words from assistive technology, so the view writes a text alternative beside the box, out of sight.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class TextRotateTagHelper : ComponentTagHelper
{
    private const string Name = "text-rotate";

    // One line high and as wide as the widest word, its bottom on the line's, clipping the words not showing.
    private const string Box = "inline-block h-[1lh] overflow-hidden align-bottom";

    private const string Words =
        "block animate-text-rotate whitespace-nowrap [&>*]:block "
        + "[&:has(>:nth-child(2):last-child)]:[--words:2] "
        + "[&:has(>:nth-child(3):last-child)]:[--words:3] "
        + "[&:has(>:nth-child(4):last-child)]:[--words:4] "
        + "motion-reduce:animate-none motion-reduce:translate-y-[calc((var(--words)_-_1)*-1lh)]";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Box,
            "words" =>
                Words,
            _ =>
                throw new InvalidOperationException(
                    $"A text rotate's part is words, or none for its box, not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // The words move, so the text alternative the view writes beside the box is read instead.
        if (part == "words")
        {
            output.Attributes.SetAttribute("aria-hidden", "true");
        }
    }
}
