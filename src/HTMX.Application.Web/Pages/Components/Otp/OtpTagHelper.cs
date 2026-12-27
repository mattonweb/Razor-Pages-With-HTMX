namespace HTMX.Application.Web.Pages.Components.Otp;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a one-time code field as the brand gives it, one input drawn as a row of boxes with a digit in each:
/// <c>otp</c> on the element that holds them, <c>otp="box"</c> on an empty element for each box, and <c>otp="field"</c>
/// on the input, which comes after the boxes and lies over them. <c>otp-takes="letters"</c> on the input has it take
/// letters as well as digits, and <c>otp-layout="halves"</c> on the holder draws the boxes in two halves with a gap
/// between them, whose boxes at the ends are <c>otp="first"</c> and <c>otp="last"</c>.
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
/// One input spaces its characters evenly, so the gap between two halves cannot move them. The boxes of a half stand
/// edge to edge instead, each 2.5ch wide around its character, and the gap is taken out of the two boxes beside it,
/// which leaves their characters a few pixels from the middle.
/// </para>
/// <para>
/// The input also gets <c>data-otp-field</c>, which the application's script finds it by: once it holds as many
/// characters as it takes, all of the kind its <c>pattern</c> names, the script sends its form.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class OtpTagHelper : ComponentTagHelper
{
    private const string Name = "otp";
    private const string TakesAttributeName = "otp-takes";
    private const string LayoutAttributeName = "otp-layout";

    // The boxes in a row, as wide as they are, with the focus ring round the row and the boxes' borders following the
    // input's focus and its invalid state; the invalid border is important, so that it wins over the focused one.
    private const string Holder =
        "relative grid w-fit grid-flow-col rounded-sm font-mono text-2xl "
        + "has-focus-visible:outline-2 has-focus-visible:outline-offset-2 has-focus-visible:outline-accent "
        + "has-focus-visible:[&>span]:border-accent [&:has([aria-invalid=true])>span]:border-danger! "
        + "[&:has([aria-invalid=true]:focus-visible)]:outline-danger";

    private const string Apart = " auto-cols-[2ch] gap-[0.5ch] [&>input]:ps-[0.5ch]!";

    private const string Halves = " auto-cols-[2.5ch] [&>input]:ps-[0.75ch]!";

    private const string Face = "h-12 border border-line-input bg-surface";

    private const string Box = Face + " rounded-sm in-data-[otp-layout=halves]:-ml-px "
        + "in-data-[otp-layout=halves]:rounded-none";

    // The boxes at the ends of a half, whose outer corners are rounded. The first box of the second half and the last
    // of the first give up the gap between them.
    private const string First = Face + " rounded-l-sm not-first:ml-[0.375ch]";

    private const string Last = Face + " -ml-px rounded-r-sm not-nth-last-2:mr-[0.375ch]";

    // The input lies over the boxes, a digit to each box, with no look of its own and no ring: the row has the ring.
    private const string Field =
        "absolute! inset-y-0! start-0! h-full! w-[16ch]! rounded-none! border-0! bg-transparent! p-0! "
        + "font-mono! text-2xl! tracking-[1.5ch]! text-fg! outline-none!";

    /// <summary>
    /// Gets or sets what the input takes: <c>digits</c>, the default, or <c>letters</c>, which takes digits too.
    /// </summary>
    [HtmlAttributeName(TakesAttributeName)]
    public string? Takes { get; set; }

    /// <summary>
    /// Gets or sets how the boxes stand: <c>apart</c>, the default, or in <c>halves</c>.
    /// </summary>
    [HtmlAttributeName(LayoutAttributeName)]
    public string? Layout { get; set; }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Holder + this.LayoutClasses(),
            "box" =>
                Box,
            "first" =>
                First,
            "last" =>
                Last,
            "field" =>
                Field + (this.TakesLetters() ? " uppercase!" : string.Empty),
            _ =>
                throw new InvalidOperationException(
                    "A one-time code field's parts are box, first, last and field, or none for its holder, not "
                    + $"\"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // The script sends the input's form once the input is full, and the boxes are decoration.
        if (part == "field")
        {
            bool letters = this.TakesLetters();
            output.Attributes.SetAttribute("data-otp-field", string.Empty);
            output.Attributes.SetAttribute("inputmode", letters ? "text" : "numeric");
            output.Attributes.SetAttribute("pattern", letters ? "[A-Za-z0-9]*" : "[0-9]*");
            if (letters)
            {
                output.Attributes.SetAttribute("autocapitalize", "characters");
            }
        }
        else if (part is null)
        {
            output.Attributes.SetAttribute("data-otp-layout", this.Layout ?? "apart");
        }
        else
        {
            output.Attributes.SetAttribute("aria-hidden", "true");
        }
    }

    /// <summary>
    /// Gives the utilities a layout adds to the holder.
    /// </summary>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The field has no such layout.</exception>
    private string LayoutClasses()
    {
        return this.Layout switch
        {
            null or "apart" =>
                Apart,
            "halves" =>
                Halves,
            _ =>
                throw new InvalidOperationException(
                    $"A one-time code field's layout is apart or halves, not \"{this.Layout}\"."),
        };
    }

    /// <summary>
    /// Says whether the input takes letters as well as digits.
    /// </summary>
    /// <returns><see langword="true"/> when it does.</returns>
    /// <exception cref="InvalidOperationException">The input takes no such thing.</exception>
    private bool TakesLetters()
    {
        return this.Takes switch
        {
            null or "digits" =>
                false,
            "letters" =>
                true,
            _ =>
                throw new InvalidOperationException(
                    $"A one-time code field takes digits or letters, not \"{this.Takes}\"."),
        };
    }
}
