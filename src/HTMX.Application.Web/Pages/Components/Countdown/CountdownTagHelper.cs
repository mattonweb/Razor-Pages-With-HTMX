namespace HTMX.Application.Web.Pages.Components.Countdown;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a countdown as the brand gives it, the minutes and seconds left until a moment: <c>countdown</c> on an
/// element that sits in a line of text, and <c>countdown="large"</c> on one that stands on its own line. Either is a
/// timer to assistive technology.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Countdown page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// The view gives the seconds left in <c>data-countdown-seconds</c>, and the application's script counts down from
/// them and raises <c>countdown-ended</c> at zero.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class CountdownTagHelper : ComponentTagHelper
{
    private const string Name = "countdown";

    private const string Inline = "font-semibold tabular-nums";

    private const string Large = "block text-2xl leading-tight font-semibold tabular-nums";

    /// <summary>
    /// Writes a number of seconds as a countdown shows it: minutes and seconds, two digits each, such as 01:05.
    /// </summary>
    /// <param name="seconds">The seconds left; fewer than none counts as none.</param>
    /// <returns>The minutes and seconds.</returns>
    public static string ClockOf(int seconds)
    {
        int left = Math.Max(0, seconds);
        return $"{left / 60:00}:{left % 60:00}";
    }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Inline,
            "large" =>
                Large,
            _ =>
                throw new InvalidOperationException(
                    $"A countdown's part is large, or none for one in a line of text, not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // A timer is not announced as it changes, which a live region would be every second.
        output.Attributes.SetAttribute("role", "timer");
    }
}
