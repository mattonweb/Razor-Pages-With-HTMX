namespace HTMX.Application.Web.Pages.Components.Avatar;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws an avatar as the brand gives it, the signed-in user's initials at the right end of the header: <c>avatar</c>
/// on the element that holds the initials, a 32px circle in the brand's subtle color with the initials in capitals.
/// The view gives it the image role and its name, "Signed in as" and the user's name, so the initials are never all a
/// screen reader hears.
/// </summary>
/// <remarks>
/// In forced colors the circle's fill is gone, so it keeps a border. Tailwind finds the class names it generates by
/// reading this file, so each is written out whole. It sits beside the Avatar page, so that the component is one
/// folder; the base class it shares with the other components stays in TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class AvatarTagHelper : ComponentTagHelper
{
    private const string Name = "avatar";

    private const string Avatar = "inline-grid size-8 flex-none place-items-center rounded-full bg-brand-subtle "
        + "text-xs font-semibold uppercase text-brand-text forced-colors:border";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Avatar,
            _ =>
                throw new InvalidOperationException(
                    $"An avatar has no parts or kinds, so \"{part}\" is not one of them."),
        };
    }
}
