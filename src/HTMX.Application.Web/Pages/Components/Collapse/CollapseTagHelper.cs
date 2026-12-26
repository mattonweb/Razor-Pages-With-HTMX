namespace HTMX.Application.Web.Pages.Components.Collapse;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a collapse as the brand gives it, a section whose body shows only when the user opens it: <c>collapse</c> on
/// a <c>details</c>, whose <c>summary</c> is its title led by a chevron icon, and <c>collapse="body"</c> on the element
/// that holds what it shows when open. The summary and its chevron take their look from the collapse, so the view
/// writes them as plain HTML; the browser opens and closes it with no script. An icon after the chevron says what
/// the section holds, and <c>collapse-chevron="end"</c> takes the chevron last in the summary instead of first.
/// <c>collapse="more"</c> on a <c>details</c> is the rest of a text, whose summary holds two <c>span</c> elements: what
/// it says while closed, "Read more", and what it says once open, "Read less".
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Collapse page, which shows each part, so that the component is one folder; the base class it shares with the other
/// components stays in TagHelpers.
/// </para>
/// <para>
/// The 8px between collapses in a column is written inside <c>:where()</c>, which weighs nothing, so that an accordion,
/// which stands its collapses together, takes it away. The summary's corners are the frame's, less its border, and
/// square at the bottom while the collapse is open, so that its fill under the pointer stays inside the frame.
/// </para>
/// </remarks>
[HtmlTargetElement("details", Attributes = Name)]
[HtmlTargetElement("div", Attributes = Name)]
public sealed class CollapseTagHelper : ComponentTagHelper
{
    private const string Name = "collapse";
    private const string ChevronAttributeName = "collapse-chevron";

    // The frame, the space between collapses in a column, and the summary with its chevron.
    private const string Collapse =
        "rounded-lg border border-line bg-surface [:where(&)+&]:mt-2 [&>summary]:flex [&>summary]:cursor-pointer "
        + "[&>summary]:list-none [&>summary]:items-center [&>summary]:gap-2 [&>summary]:px-4 [&>summary]:py-3 "
        + "[&>summary]:font-semibold [&>summary]:rounded-[calc(var(--radius-lg)-1px)] [&[open]>summary]:rounded-b-none "
        + "[&>summary:hover]:bg-surface-hover [&>summary::-webkit-details-marker]:hidden [&>summary>svg]:shrink-0 "
        + "[&>summary>svg]:text-icon ";

    // The chevron, which turns, is the summary's first icon or its last; any other stays as it is.
    private const string ChevronAtTheStart =
        "[&>summary>svg:first-child]:transition-[rotate] [&>summary>svg:first-child]:duration-150 "
        + "[&>summary>svg:first-child]:ease-[ease] [&[open]>summary>svg:first-child]:rotate-90";

    // At the end it leaves the title at the summary's padding, so the body starts there too, unless an icon leads the
    // title. The body is found by the padding it has.
    private const string ChevronAtTheEnd =
        "[&>summary>svg:last-child]:ml-auto "
        + "[&>summary>svg:last-child]:transition-[rotate] [&>summary>svg:last-child]:duration-150 "
        + "[&>summary>svg:last-child]:ease-[ease] [&[open]>summary>svg:last-child]:rotate-90 "
        + "[&:has(>summary>svg:only-child)>.pl-10]:pl-4";

    // What shows when open, starting where the title starts: 16px of padding, the chevron's 16px and the 8px after it.
    private const string Body = "pr-4 pb-4 pl-10";

    private const string More =
        "[&>summary]:w-fit [&>summary]:cursor-pointer [&>summary]:list-none [&>summary]:text-accent "
        + "[&>summary:hover]:underline [&>summary::-webkit-details-marker]:hidden "
        + "[&:not([open])>summary>span:last-child]:hidden [&[open]>summary>span:first-child]:hidden "
        + "[&>summary~*]:mt-2";

    /// <summary>
    /// Gets or sets where the chevron is: at the <c>start</c> of the summary, the default, or at its <c>end</c>.
    /// </summary>
    [HtmlAttributeName(ChevronAttributeName)]
    public string? Chevron { get; set; }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Collapse + this.ChevronClasses(),
            _ when this.Chevron is not null =>
                throw new InvalidOperationException(
                    $"Only a collapse itself says where its chevron is, not its \"{part}\"."),
            "body" =>
                Body,
            "more" =>
                More,
            _ =>
                throw new InvalidOperationException(
                    "A collapse's part is body, or none for the collapse itself, or more for the rest of a text, not "
                    + $"\"{part}\"."),
        };
    }

    /// <summary>
    /// Gives the utilities of the chevron, by the end of the summary it is at.
    /// </summary>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The chevron is at neither end.</exception>
    private string ChevronClasses()
    {
        return this.Chevron switch
        {
            null or "start" =>
                ChevronAtTheStart,
            "end" =>
                ChevronAtTheEnd,
            _ =>
                throw new InvalidOperationException(
                    $"A collapse's chevron is at its start or its end, not \"{this.Chevron}\"."),
        };
    }
}
