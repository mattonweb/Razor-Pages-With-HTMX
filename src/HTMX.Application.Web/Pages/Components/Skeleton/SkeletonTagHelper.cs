namespace HTMX.Application.Web.Pages.Components.Skeleton;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a skeleton's shape as the brand gives it, a gray placeholder where content will be while the server draws it:
/// <c>skeleton</c> on a block, the size of the image or chart it stands for; <c>skeleton="line"</c> on a line of text;
/// and <c>skeleton="circle"</c> on a circle, the size of the icon it stands for. The view gives each its width, and a
/// block and a circle their height, since a shape takes the size of what replaces it. Each fades to half strength and
/// back, and is hidden from assistive technology, since the element around the shapes names what is loading.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Skeleton page, which shows each shape, so that the component is one folder; the base class it shares with the other
/// components stays in TagHelpers.
/// </para>
/// <para>
/// A line fills the 20px line of the body text it stands for and paints a 12px bar in the middle of it.
/// When the user asks for reduced motion, the fade slows to 4 seconds rather than stopping, as other busy indicators
/// do; in forced colors a shape is the system's gray, since a fill of the brand's own would be taken away.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class SkeletonTagHelper : ComponentTagHelper
{
    private const string Name = "skeleton";

    // What a block and a circle share: their fill and their fade.
    private const string Shape =
        "block animate-pulse bg-neutral-subtle motion-reduce:[animation-duration:4s] forced-colors:bg-[color:GrayText]";

    private const string Block = Shape + " rounded-sm";

    // A line is a 20px box, the line of text it stands for, that paints its 12px bar 4px in from its top and bottom,
    // so that two lines in a row stand 20px apart, as margins would not: theirs would collapse into one.
    private const string Line =
        "relative block h-5 before:absolute before:inset-x-0 before:inset-y-1 before:animate-pulse before:rounded-sm "
        + "before:bg-neutral-subtle motion-reduce:before:[animation-duration:4s] "
        + "forced-colors:before:bg-[color:GrayText]";

    private const string Circle = Shape + " shrink-0 rounded-full";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Block,
            "line" =>
                Line,
            "circle" =>
                Circle,
            _ =>
                throw new InvalidOperationException(
                    $"A skeleton's shapes are line and circle, or none for a block, not \"{part}\"."),
        };
    }

    /// <summary>
    /// Hides every shape from assistive technology, which hears what is loading from the element around the shapes.
    /// </summary>
    /// <param name="part">The shape, as the view names it, or <see langword="null"/> for a block.</param>
    /// <param name="output">The element as it will be written.</param>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        output.Attributes.SetAttribute("aria-hidden", "true");
    }
}
