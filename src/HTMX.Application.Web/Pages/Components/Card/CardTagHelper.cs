namespace HTMX.Application.Web.Pages.Components.Card;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a card as the brand gives it, the surface every list, form and panel sits on: <c>card</c> on the card itself,
/// <c>card="header"</c> on its optional header, which holds its title, an h2 or a lower heading, and at most one
/// action, or <c>card="tabs-header"</c> on one that holds tabs beside its title, <c>card="body"</c> on its body and
/// <c>card="footer"</c> on its optional footer. <c>card="picture"</c> is on an <c>img</c> above everything else in
/// the card, and <c>card="beside"</c> on an element whose first child is an <c>img</c>, which stands beside the
/// second. The card itself may have a <c>card-size</c> of <c>dense</c>, a <c>card-tone</c> and, with it, a
/// <c>card-design</c>. A card is a size container, so a component inside it adapts to the card's width, at the card
/// breakpoint, rather than to the window's, and cards in a column stand 16px apart. It sits beside the Card page,
/// which shows each part, so that the component is one folder; the base class it shares with the other components
/// stays in TagHelpers.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole.
/// </para>
/// <para>
/// A tone gives the card its own <c>--border</c>, which every line in it is drawn from, so its header's line and a
/// table's inside it take the tone with it. A dense card finds its header, body and footer by the padding they have,
/// each a child of the card, and gives them less.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class CardTagHelper : ComponentTagHelper
{
    private const string Name = "card";
    private const string SizeAttributeName = "card-size";
    private const string ToneAttributeName = "card-tone";
    private const string DesignAttributeName = "card-design";

    // A card that follows another card in a column stands 16px below it. The variant's selector is the utility's own
    // class twice, so it matches only a card after a card. The margin adds to any gap the cards' container sets, so
    // cards in a column sit in a container that sets none: two cards in a grid with gap-4 would stand 32px apart.
    private const string Card =
        "relative @container rounded-lg border border-line shadow-card [&+&]:mt-4";

    private const string Dense =
        " [&>.px-4]:px-3 [&>.py-3]:py-2 [&>.p-4]:p-3 [&>header>:is(h2,h4)]:text-sm";

    private const string Header =
        "flex items-center justify-between gap-3 border-b border-line px-4 py-3 "
        + "[&>:is(h2,h4)]:text-base [&>:is(h2,h4)]:leading-tight";

    // The tabs stand on the header's bottom line, which is their own line too, so they give up theirs and their space.
    private const string TabsHeader =
        "flex flex-wrap items-end justify-between gap-x-4 border-b border-line px-4 pt-3 [&>:is(h2,h4)]:pb-3 "
        + "[&>:is(h2,h4)]:text-base [&>:is(h2,h4)]:leading-tight [&>nav]:mb-0 [&>nav]:border-b-0";

    private const string Body = "p-4";

    private const string Footer = "flex flex-wrap items-center gap-2 border-t border-line px-4 py-3";

    // The corners are the card's, less its border, since the picture sits inside it.
    private const string Picture =
        "block h-48 w-full rounded-t-[calc(var(--radius-lg)-1px)] border-b border-line object-cover";

    // On a wide card the picture is as high as what it stands beside: it asks for no height of its own, so that it
    // never makes the card higher, and takes the row's.
    private const string Beside =
        "grid @xl:grid-cols-[2fr_3fr] [&>img]:block [&>img]:h-48 [&>img]:w-full [&>img]:border-line "
        + "[&>img]:object-cover @max-xl:[&>img]:rounded-t-[calc(var(--radius-lg)-1px)] @max-xl:[&>img]:border-b "
        + "@xl:[&>img]:h-0 @xl:[&>img]:min-h-full @xl:[&>img]:rounded-l-[calc(var(--radius-lg)-1px)] "
        + "@xl:[&>img]:border-r";

    /// <summary>
    /// Gets or sets the card's size: <c>medium</c>, the default, or <c>dense</c>.
    /// </summary>
    [HtmlAttributeName(SizeAttributeName)]
    public string? Size { get; set; }

    /// <summary>
    /// Gets or sets the card's tone: <c>neutral</c>, <c>info</c>, <c>success</c>, <c>warning</c>, <c>danger</c>, or
    /// <see langword="null"/> for a plain card.
    /// </summary>
    [HtmlAttributeName(ToneAttributeName)]
    public string? Tone { get; set; }

    /// <summary>
    /// Gets or sets how a card with a tone shows it: <c>soft</c>, the default, or <c>outline</c>.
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
            null =>
                this.CardClasses(),
            _ when (this.Size ?? this.Tone ?? this.Design) is not null =>
                throw new InvalidOperationException(
                    $"Only a card itself has a size, a tone or a design, not its \"{part}\"."),
            "header" =>
                Header,
            "tabs-header" =>
                TabsHeader,
            "body" =>
                Body,
            "footer" =>
                Footer,
            "picture" =>
                Picture,
            "beside" =>
                Beside,
            _ =>
                throw new InvalidOperationException(
                    "A card's parts are header, tabs-header, body, footer, picture and beside, or none for the card "
                    + $"itself, not \"{part}\"."),
        };
    }

    /// <summary>
    /// Gives the utilities of the card itself: what every card shares, its size, and its fill and lines.
    /// </summary>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The card has no such size, tone or design.</exception>
    private string CardClasses()
    {
        string size = this.Size switch
        {
            null or "medium" =>
                string.Empty,
            "dense" =>
                Dense,
            _ =>
                throw new InvalidOperationException($"A card's size is medium or dense, not \"{this.Size}\"."),
        };
        return Card + size + this.ToneClasses();
    }

    /// <summary>
    /// Gives the card's fill and, when it has a tone, the color its lines are drawn in.
    /// </summary>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">
    /// The card has no such tone or design, or has a design and no tone.
    /// </exception>
    private string ToneClasses()
    {
        return (this.Tone, this.Design ?? "soft") switch
        {
            (null, _) when this.Design is null =>
                " bg-surface",
            ("neutral", "soft") =>
                " bg-surface-hover [--border:var(--neutral-line)]",
            ("info", "soft") =>
                " bg-info-subtle [--border:var(--info-line)]",
            ("success", "soft") =>
                " bg-success-subtle [--border:var(--success-line)]",
            ("warning", "soft") =>
                " bg-warning-subtle [--border:var(--warning-line)]",
            ("danger", "soft") =>
                " bg-danger-subtle [--border:var(--danger-line)]",
            ("neutral", "outline") =>
                " bg-surface [--border:var(--neutral)]",
            ("info", "outline") =>
                " bg-surface [--border:var(--info)]",
            ("success", "outline") =>
                " bg-surface [--border:var(--success)]",
            ("warning", "outline") =>
                " bg-surface [--border:var(--warning)]",
            ("danger", "outline") =>
                " bg-surface [--border:var(--danger)]",
            _ =>
                throw new InvalidOperationException(
                    "A card's tone is neutral, info, success, warning or danger, and its design soft or outline, not "
                    + $"\"{this.Tone}\" and \"{this.Design}\"."),
        };
    }
}
