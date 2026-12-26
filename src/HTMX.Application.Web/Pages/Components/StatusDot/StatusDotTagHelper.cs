namespace HTMX.Application.Web.Pages.Components.StatusDot;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a status dot as the brand gives it, a dot in a tone beside the words that say what it means: <c>status-dot</c>
/// on an empty <c>&lt;span&gt;</c>, in the neutral tone, or <c>status-dot="success"</c>, <c>"warning"</c>,
/// <c>"danger"</c> or <c>"info"</c> for another, with <c>status-dot-size="small"</c> or <c>"large"</c> beside it for a
/// size other than 8px.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Status dot page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers. The dot is a fill, which forced colors would take away, so there it takes the theme's text color by name.
/// </para>
/// <para>
/// The size is a bound attribute, public and settable because Razor sets it; that is the framework's shape, as a page
/// model's bound property is.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class StatusDotTagHelper : ComponentTagHelper
{
    private const string Name = "status-dot";
    private const string SizeAttributeName = "status-dot-size";

    private const string Shared =
        "inline-block shrink-0 rounded-[50%] forced-colors:bg-[color:CanvasText]";

    /// <summary>
    /// Gets or sets the dot's size: <c>medium</c>, the default, <c>small</c> or <c>large</c>.
    /// </summary>
    [HtmlAttributeName(SizeAttributeName)]
    public string? Size { get; set; }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return $"{Shared} {this.SizeClass()} {ToneClass(part)}";
    }

    /// <summary>
    /// Has a screen reader skip the element, whose words stand beside it, or, when the view named it because it stands
    /// alone, read it as a picture with that name.
    /// </summary>
    /// <param name="part">The value of the attribute, or <see langword="null"/> for none.</param>
    /// <param name="output">The element as it will be written.</param>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        TagHelperAttributeList attributes = output.Attributes;
        if (attributes.ContainsName("aria-label"))
        {
            attributes.SetAttribute("role", "img");
            return;
        }

        attributes.SetAttribute("aria-hidden", "true");
    }

    /// <summary>
    /// Gives the color of a tone.
    /// </summary>
    /// <param name="tone">The tone, as the view names it, or <see langword="null"/> for neutral.</param>
    /// <returns>The utility.</returns>
    /// <exception cref="InvalidOperationException">The dot has no such tone.</exception>
    private static string ToneClass(string? tone)
    {
        return tone switch
        {
            null or "neutral" =>
                "bg-neutral",
            "success" =>
                "bg-success",
            "warning" =>
                "bg-warning",
            "danger" =>
                "bg-danger",
            "info" =>
                "bg-info",
            _ =>
                throw new InvalidOperationException(
                    $"A status dot's tone is neutral, success, warning, danger or info, not \"{tone}\"."),
        };
    }

    /// <summary>
    /// Gives the utility of the dot's size.
    /// </summary>
    /// <returns>The utility.</returns>
    /// <exception cref="InvalidOperationException">The dot has no such size.</exception>
    private string SizeClass()
    {
        return this.Size switch
        {
            null or "medium" =>
                "size-2",
            "small" =>
                "size-1.5",
            "large" =>
                "size-3",
            _ =>
                throw new InvalidOperationException(
                    $"A status dot's size is small, medium or large, not \"{this.Size}\"."),
        };
    }
}
