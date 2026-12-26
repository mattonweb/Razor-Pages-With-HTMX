namespace HTMX.Application.Web.Pages.Components.Avatar;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws an avatar as the brand gives it, a person in a circle: <c>avatar</c> on the element that holds their initials,
/// or on the <c>img</c> that is their picture, 32px across unless its <c>avatar-size</c> is <c>small</c> or
/// <c>large</c>; <c>avatar="group"</c> on a list of them, which stand 4px over one another; and
/// <c>avatar="more"</c> on the group's last circle, which says how many people it leaves out. The view gives initials
/// the image role and the person's name, so that they are never all a screen reader hears.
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
    private const string SizeAttributeName = "avatar-size";

    private const string Shared = "inline-grid flex-none place-items-center rounded-full object-cover "
        + "font-semibold uppercase forced-colors:border ";

    private const string Person = " bg-brand-subtle text-brand-text";

    private const string Others = " bg-neutral-subtle text-neutral tabular-nums";

    private const string Medium = "size-8 text-xs";

    private const string Small = "size-6 text-xs";

    private const string Large = "size-12 text-lg";

    // Each circle after the first covers 4px of the one before it, short of its initials. The ring round each,
    // in the surface's color, is a shadow, so that it takes no room; in forced colors it goes, and the circle's own
    // border does its work.
    private const string Group = "m-0 flex list-none p-0 [&>li]:flex [&>li+li]:-ml-1 [&>li>*]:ring-2 "
        + "[&>li>*]:ring-surface";

    /// <summary>
    /// Gets or sets how large the circle is: <c>medium</c>, the default, <c>small</c> or <c>large</c>.
    /// </summary>
    [HtmlAttributeName(SizeAttributeName)]
    public string? Size { get; set; }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Shared + this.SizeClasses() + Person,
            "more" =>
                Shared + this.SizeClasses() + Others,
            "group" when this.Size is null =>
                Group,
            _ =>
                throw new InvalidOperationException(
                    $"An avatar's kinds are group, which has no size, and more, or none for a person, not \"{part}\"."),
        };
    }

    /// <summary>
    /// Gives the utilities of the circle's size.
    /// </summary>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">An avatar has no such size.</exception>
    private string SizeClasses()
    {
        return this.Size switch
        {
            null or "medium" =>
                Medium,
            "small" =>
                Small,
            "large" =>
                Large,
            _ =>
                throw new InvalidOperationException(
                    $"An avatar's size is small, medium or large, not \"{this.Size}\"."),
        };
    }
}
