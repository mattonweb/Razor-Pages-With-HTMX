namespace HTMX.Application.Web.Pages.Components.PasswordField;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a password field as the brand gives it: <c>password-field</c> on the input group that holds an
/// <c>&lt;input type="password"&gt;</c>, and <c>password-field="show"</c> on the button that shows what is typed, which
/// holds an <c>eye</c> icon and then an <c>eye-off</c> one. For a new password's strength,
/// <c>password-field="meter"</c> on the element that holds three empty bars and says in <c>data-level</c> how strong it
/// is, <c>weak</c>, <c>fair</c> or <c>strong</c>, and <c>password-field="rules"</c> on the list of what makes it so.
/// </summary>
/// <remarks>
/// <para>
/// The button shows the icon of what a press would do, by its <c>aria-pressed</c>, which the application's script keeps
/// with the input's type. It finds the button by <c>data-action</c>, which also takes it off a page without script.
/// </para>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Password field page, so that the component is one folder.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class PasswordFieldTagHelper : ComponentTagHelper
{
    private const string Name = "password-field";

    // Edge draws a show button of its own in a password input, which would be a second one.
    private const string Group = "[&>input::-ms-reveal]:hidden";

    private const string Show =
        "[&>svg:last-child]:hidden aria-pressed:[&>svg:first-child]:hidden aria-pressed:[&>svg:last-child]:block";

    // Three bars sharing the width. In forced colors each has a border, and one that is filled the theme's highlight.
    private const string Meter =
        "flex gap-1 [&>span]:h-1 [&>span]:flex-1 [&>span]:rounded-full [&>span]:bg-neutral-line "
        + "data-[level=weak]:[&>:first-child]:bg-danger "
        + "data-[level=fair]:[&>:not(:last-child)]:bg-warning "
        + "data-[level=strong]:[&>span]:bg-success "
        + "forced-colors:[&>span]:h-1.5 forced-colors:[&>span]:border forced-colors:[&>span]:border-[color:CanvasText] "
        + "forced-colors:[&>span]:forced-color-adjust-none forced-colors:[&>span]:bg-[color:Canvas] "
        + "forced-colors:data-[level=weak]:[&>:first-child]:bg-[color:Highlight] "
        + "forced-colors:data-[level=fair]:[&>:not(:last-child)]:bg-[color:Highlight] "
        + "forced-colors:data-[level=strong]:[&>span]:bg-[color:Highlight]";

    private const string Rules =
        "m-0 grid list-none gap-1 p-0 text-fg-muted [&>li]:flex [&>li]:items-start [&>li]:gap-2 "
        + "[&_svg]:mt-0.5 [&_svg]:shrink-0";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Group,
            "show" =>
                Show,
            "meter" =>
                Meter,
            "rules" =>
                Rules,
            _ =>
                throw new InvalidOperationException(
                    "A password field's parts are show, meter and rules, or none for the group itself, "
                    + $"not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        TagHelperAttributeList attributes = output.Attributes;
        if (part is null)
        {
            attributes.SetAttribute("data-password-field", string.Empty);
        }
        else if (part == "show")
        {
            attributes.SetAttribute("data-action", "show-password");
            attributes.SetAttribute("aria-pressed", "false");
        }
    }
}
