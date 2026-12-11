namespace HTMX.Application.Web.Pages.Components.Stack;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a stack as the brand gives it, cards laid over each other with only the top one whole: <c>stack</c> on the
/// element that holds the top card, and after the card <c>stack="second"</c> and <c>stack="third"</c> on empty
/// elements for the edges of the cards under it, as many as are waiting, two at most.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Stack page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// An edge is a strip 8px high under the card above it, in the flow of the page, narrower at each side and drawn by
/// its border, so that forced colors keep it. Edges are decoration, hidden from assistive technology.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class StackTagHelper : ComponentTagHelper
{
    private const string Name = "stack";

    // A stack stands 16px from the cards around it, as a card after a card does.
    private const string Holder = "block my-4";

    private const string Edge = "block h-2 rounded-b-lg border border-t-0 border-line bg-surface shadow-card";

    private const string Second = Edge + " mx-2";

    private const string Third = Edge + " mx-4";

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Holder,
            "second" =>
                Second,
            "third" =>
                Third,
            _ =>
                throw new InvalidOperationException(
                    $"A stack's parts are second and third, or none for its holder, not \"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);

        // The edges show only that more cards wait, which the top card says in words.
        if (part is not null)
        {
            output.Attributes.SetAttribute("aria-hidden", "true");
        }
    }
}
