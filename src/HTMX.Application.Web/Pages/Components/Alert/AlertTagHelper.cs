namespace HTMX.Application.Web.Pages.Components.Alert;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws an alert as the brand gives it, a banner about a state that lasts: <c>alert</c> on the banner, in the neutral
/// tone, or <c>alert="info"</c>, <c>"success"</c>, <c>"warning"</c> or <c>"danger"</c> for another, with
/// <c>alert-design="outline"</c> or <c>"solid"</c> beside it for a design other than soft; then
/// <c>alert="content"</c> on its title and text, <c>alert="actions"</c> on its one or two buttons, and
/// <c>alert="dismiss"</c> on the form that holds the button that puts it away. An icon is optional, and comes first.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Alert page, which shows each design and tone, so that the component is one folder; the base class it shares with the
/// other components stays in TagHelpers.
/// </para>
/// <para>
/// The design is a bound attribute, public and settable because Razor sets it; that is the framework's shape, as a page
/// model's bound property is.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class AlertTagHelper : ComponentTagHelper
{
    private const string Name = "alert";
    private const string DesignAttributeName = "alert-design";

    // What every design and tone shares: the banner's shape, 16px above the content, and its icon 1px lower than the
    // text's top. A Dismiss button stands in the corner, so the alert that has one keeps its content clear of it.
    private const string Shared =
        "relative mb-4 flex flex-wrap items-start gap-3 rounded-lg border px-4 py-3 has-[>[data-alert-dismiss]]:pr-12 "
        + "[&>svg]:mt-px ";

    // On a strong fill a link takes the text's color, and so does the focus ring of anything in the alert: the accent
    // would be lost on it. A link drawn as a button stands in no paragraph or list, and keeps its own.
    private const string OnSolid = "[&_:is(p,li)_a]:text-current [&_:focus-visible]:outline-current";

    // Beside it the buttons wrap below once it would be narrower than 280px; in an alert narrower than that it still
    // leaves room for the icon, 20px and the 12px gap, so the two share a line. A list in it has its bullets, which
    // Tailwind's reset takes away.
    private const string Content =
        "grid flex-[1_1_min(280px,calc(100%_-_32px))] gap-0.5 [&>ul]:m-0 [&>ul]:grid "
        + "[&>ul]:list-disc [&>ul]:gap-0.5 [&>ul]:pl-5";

    private const string Actions = "flex flex-wrap gap-2";

    // In the corner, level with the first line, its button in the alert's own text color, whatever the design.
    private const string Dismiss =
        "absolute top-1.5 right-1.5 [&_button]:text-current "
        + "[&_button:hover]:bg-[color-mix(in_srgb,currentColor_12%,transparent)]";

    /// <summary>
    /// Gets or sets the alert's design: <c>soft</c>, the default, <c>outline</c> or <c>solid</c>.
    /// </summary>
    [HtmlAttributeName(DesignAttributeName)]
    public string? Design { get; set; }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            "content" =>
                Content,
            "actions" =>
                Actions,
            "dismiss" =>
                Dismiss,
            _ =>
                Shared + this.ColorsFor(part ?? "neutral"),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // The alert finds its Dismiss by this, to keep its content clear of it; a class is for looks only.
        if (part == "dismiss")
        {
            output.Attributes.SetAttribute("data-alert-dismiss", string.Empty);
        }
    }

    /// <summary>
    /// Gives a tone's colors in the soft design: a line, a subtle fill and the icon's color.
    /// </summary>
    /// <param name="tone">The tone, as the view names it.</param>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The alert has no such tone or part.</exception>
    private static string Soft(string tone)
    {
        return tone switch
        {
            "neutral" =>
                "border-neutral-line bg-neutral-subtle [&>svg]:text-neutral",
            "info" =>
                "border-info-line bg-info-subtle [&>svg]:text-info",
            "success" =>
                "border-success-line bg-success-subtle [&>svg]:text-success",
            "warning" =>
                "border-warning-line bg-warning-subtle [&>svg]:text-warning",
            "danger" =>
                "border-danger-line bg-danger-subtle [&>svg]:text-danger",
            _ =>
                throw UnknownTone(tone),
        };
    }

    /// <summary>
    /// Gives a tone's colors in the outline design: a border and the icon in the tone's text color, and no fill.
    /// </summary>
    /// <param name="tone">The tone, as the view names it.</param>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The alert has no such tone or part.</exception>
    private static string Outline(string tone)
    {
        return tone switch
        {
            "neutral" =>
                "border-neutral [&>svg]:text-neutral",
            "info" =>
                "border-info [&>svg]:text-info",
            "success" =>
                "border-success [&>svg]:text-success",
            "warning" =>
                "border-warning [&>svg]:text-warning",
            "danger" =>
                "border-danger [&>svg]:text-danger",
            _ =>
                throw UnknownTone(tone),
        };
    }

    /// <summary>
    /// Gives a tone's colors in the solid design: the strong fill, a border of the same color, and the text that goes
    /// on it, which the icon takes too.
    /// </summary>
    /// <param name="tone">The tone, as the view names it.</param>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The alert has no such tone or part.</exception>
    private static string Solid(string tone)
    {
        return tone switch
        {
            "neutral" =>
                OnSolid + " border-neutral-fill bg-neutral-fill text-on-accent",
            "info" =>
                OnSolid + " border-info-fill bg-info-fill text-on-accent",
            "success" =>
                OnSolid + " border-success-fill bg-success-fill text-on-accent",
            "warning" =>
                OnSolid + " border-warning-fill bg-warning-fill text-on-warning",
            "danger" =>
                OnSolid + " border-danger-fill bg-danger-fill text-on-accent",
            _ =>
                throw UnknownTone(tone),
        };
    }

    /// <summary>
    /// Makes the exception for a value of the attribute that is neither a tone nor a part.
    /// </summary>
    /// <param name="tone">The value, as the view wrote it.</param>
    /// <returns>The exception.</returns>
    private static InvalidOperationException UnknownTone(string tone)
    {
        return new InvalidOperationException(
            "An alert's tones are neutral, info, success, warning and danger, and its parts content, actions and "
            + $"dismiss, not \"{tone}\".");
    }

    /// <summary>
    /// Gives a tone's colors in the design the view chose.
    /// </summary>
    /// <param name="tone">The tone, as the view names it.</param>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The alert has no such design, tone or part.</exception>
    private string ColorsFor(string tone)
    {
        return this.Design switch
        {
            null or "soft" =>
                Soft(tone),
            "outline" =>
                Outline(tone),
            "solid" =>
                Solid(tone),
            _ =>
                throw new InvalidOperationException(
                    $"An alert's designs are soft, outline and solid, not \"{this.Design}\"."),
        };
    }
}
