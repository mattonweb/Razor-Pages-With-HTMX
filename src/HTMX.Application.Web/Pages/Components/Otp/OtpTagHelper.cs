namespace HTMX.Application.Web.Pages.Components.Otp;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a one-time code field as the brand gives it, one input drawn as a row of boxes with a digit in each:
/// <c>otp</c> on the element that holds them, <c>otp="box"</c> on an empty element for each box, and
/// <c>otp="field"</c> on the input, which comes after the boxes and lies over them.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// OTP page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// The boxes and the input are measured in <c>ch</c>, the width of a digit in their monospaced font. A box is 2ch wide
/// and the boxes stand half a digit apart, so a digit, 1ch, followed by 1.5ch of letter spacing, starts each next digit
/// 2.5ch on, and half a digit of padding before the first puts each in the middle of its box. The input's own look,
/// which every input has with no class, gives way to the boxes, so its utilities are marked important. Its background
/// is transparent, which forced colors keep, so the boxes show through.
/// </para>
/// <para>
/// The input also gets <c>data-otp-field</c>, which the application's script finds it by: once it holds as many
/// digits as it takes, the script sends its form.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class OtpTagHelper : ComponentTagHelper
{
    private const string Name = "otp";

    // The boxes in a row, as wide as they are, with the focus ring round the row and the boxes' borders following the
    // input's focus and its invalid state; the invalid border is important, so that it wins over the focused one.
    private const string Holder =
        "relative grid w-fit grid-flow-col auto-cols-[2ch] gap-[0.5ch] rounded-sm font-mono text-2xl "
        + "has-focus-visible:outline-2 has-focus-visible:outline-offset-2 has-focus-visible:outline-accent "
        + "has-focus-visible:[&>span]:border-accent [&:has([aria-invalid=true])>span]:border-danger! "
        + "[&:has([aria-invalid=true]:focus-visible)]:outline-danger";

    private const string Box = "h-12 rounded-sm border border-line-input bg-surface";

    // The input lies over the boxes, a digit to each box, with no look of its own and no ring: the row has the ring.
    private const string Field =
        "absolute! inset-y-0! start-0! h-full! w-[16ch]! rounded-none! border-0! bg-transparent! p-0! ps-[0.5ch]! "
        + "font-mono! text-2xl! tracking-[1.5ch]! text-fg! outline-none!";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Holder,
            "box" =>
                Box,
            "field" =>
                Field,
            _ =>
                throw new InvalidOperationException(
                    $"A one-time code field's parts are box and field, or none for its holder, not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // The script sends the input's form once the input is full, and the boxes are decoration.
        if (part == "field")
        {
            output.Attributes.SetAttribute("data-otp-field", string.Empty);
        }
        else if (part == "box")
        {
            output.Attributes.SetAttribute("aria-hidden", "true");
        }
    }
}
