namespace HTMX.Application.Web.Pages.Components.RadialProgress;

using System;
using System.Globalization;
using System.IO;
using System.Text.Encodings.Web;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a radial progress as the brand gives it, a ring around a percentage that fills clockwise from the top:
/// <c>radial-progress</c> on the element that holds the figure, 80px across, and <c>radial-progress="small"</c> for
/// one 48px across. The view gives the percentage in <c>aria-valuenow</c>, and the figure, its name and its words as
/// the element's content, <c>aria-labelledby</c> and <c>aria-valuetext</c>.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Radial progress page, so that the component is one folder; the base class it shares with the other components
/// stays in TagHelpers.
/// </para>
/// <para>
/// The ring is an SVG behind the figure: a circle for the track and, above it, a circle whose path counts as 100 long,
/// so that the dash drawn is the percentage itself. The page's security policy allows no inline style, and an SVG's
/// own attributes are not one. Rotated a quarter turn back, the dash starts at the top.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class RadialProgressTagHelper : ComponentTagHelper
{
    private const string Name = "radial-progress";

    private const string ValueName = "aria-valuenow";

    private const string Holder = "relative isolate inline-flex shrink-0 items-center justify-center font-semibold "
        + "tabular-nums";

    private const string Large = Holder + " size-20 text-base";

    private const string Small = Holder + " size-12 text-xs";

    // The ring is drawn on 80 units, its circle's middle 4 in from the edge, so the track is a tenth of its width.
    private const string RingStart = "<svg class=\"absolute inset-0 -z-10 size-full -rotate-90 "
        + "forced-colors:forced-color-adjust-none\" viewBox=\"0 0 80 80\" aria-hidden=\"true\" focusable=\"false\">"
        + "<circle class=\"stroke-neutral-line forced-colors:stroke-[color:GrayText]\" cx=\"40\" cy=\"40\" r=\"36\" "
        + "fill=\"none\" stroke-width=\"8\" />";

    private const string DoneFormat = "<circle class=\"stroke-accent forced-colors:stroke-[color:Highlight]\" "
        + "cx=\"40\" cy=\"40\" r=\"36\" fill=\"none\" stroke-width=\"8\" stroke-linecap=\"round\" pathLength=\"100\" "
        + "stroke-dasharray=\"{0} 100\" />";

    private const string RingEnd = "</svg>";

    /// <summary>
    /// Works out a percentage as a radial progress shows it: a whole number from 0 to 100, rounded down, so that
    /// nothing reads 100 until all of it is done.
    /// </summary>
    /// <param name="done">How many are done; fewer than none counts as none.</param>
    /// <param name="total">How many there are in all; with none, nothing is done.</param>
    /// <returns>The percentage.</returns>
    public static int PercentOf(int done, int total)
    {
        if (total <= 0)
        {
            return 0;
        }

        return Math.Clamp(done, 0, total) * 100 / total;
    }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Large,
            "small" =>
                Small,
            _ =>
                throw new InvalidOperationException(
                    $"A radial progress's kind is small, or none for one 80px across, not \"{part}\"."),
        };
    }

    /// <summary>
    /// Gives the element the progressbar role from 0 to 100, and draws the ring behind its figure, filled as far as
    /// <c>aria-valuenow</c> says.
    /// </summary>
    /// <param name="part">The kind, as the view names it, or <see langword="null"/> for one 80px across.</param>
    /// <param name="output">The element as it will be written.</param>
    /// <exception cref="InvalidOperationException">The element says no percentage in <c>aria-valuenow</c>.</exception>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        int percent = Math.Clamp(ValueOf(output), 0, 100);
        output.Attributes.SetAttribute("role", "progressbar");
        output.Attributes.SetAttribute("aria-valuemin", "0");
        output.Attributes.SetAttribute("aria-valuemax", "100");
        output.Attributes.SetAttribute(ValueName, percent.ToString(CultureInfo.InvariantCulture));
        output.PreContent.AppendHtml(RingStart);

        // A dash of no length would still show its rounded ends, as a dot at the top.
        if (percent > 0)
        {
            output.PreContent.AppendHtml(string.Format(CultureInfo.InvariantCulture, DoneFormat, percent));
        }

        output.PreContent.AppendHtml(RingEnd);
    }

    /// <summary>
    /// Reads the percentage the view gave in <c>aria-valuenow</c>, as Razor wrote it.
    /// </summary>
    /// <param name="output">The element as it will be written.</param>
    /// <returns>The percentage, not yet kept within 0 to 100.</returns>
    /// <exception cref="InvalidOperationException">The element says no whole number there.</exception>
    private static int ValueOf(TagHelperOutput output)
    {
        string? text = output.Attributes.TryGetAttribute(ValueName, out TagHelperAttribute? attribute)
            ? TextOf(attribute.Value)
            : null;
        if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
        {
            throw new InvalidOperationException(
                $"A radial progress says how far it has got in {ValueName}, a whole number from 0 to 100.");
        }

        return value;
    }

    /// <summary>
    /// Writes an attribute's value as text, whether Razor kept it as a string, a number or HTML.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The text.</returns>
    private static string? TextOf(object? value)
    {
        if (value is not IHtmlContent html)
        {
            return Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        using StringWriter writer = new StringWriter(CultureInfo.InvariantCulture);
        html.WriteTo(writer, HtmlEncoder.Default);
        return writer.ToString();
    }
}
