namespace HTMX.Application.Web.Pages.Components.Swap;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a swap as the brand gives it, a button that shows whether something is on by which of two icons it holds:
/// <c>swap</c> on the button, which says its state in <c>aria-pressed</c>, and <c>swap="off"</c> and <c>swap="on"</c>
/// on its two icons. A button of words holds <c>swap="words"</c> instead, whose <c>swap-on</c> says its state, around
/// <c>swap="word-off"</c> and <c>swap="word-on"</c>.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Swap page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// The stylesheet shows the icons from <c>aria-pressed</c> alone: the on icon sits over the off icon, and while the
/// button is pressed the off icon turns a quarter turn away and shrinks as it fades, and the on icon turns in from a
/// quarter turn back. The icons only turn when the button that holds them is kept as the server's answer changes its
/// state, as a morph keeps it; with reduced motion they change at once.
/// </para>
/// <para>
/// The two words share one cell, which is as wide as the longer, so the button keeps its width. The one not showing is
/// hidden from assistive technology as well as from sight, so the button's name is the word that shows, which says what
/// a press does; the button then says nothing in <c>aria-pressed</c>.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class SwapTagHelper : ComponentTagHelper
{
    private const string Name = "swap";
    private const string OnAttributeName = "swap-on";

    // The button holds the on icon over the off icon.
    private const string Holder = "relative";

    private const string Turning = "transition-[opacity,rotate,scale] duration-150 motion-reduce:transition-none";

    private const string OffIcon =
        Turning + " in-aria-pressed:rotate-90 in-aria-pressed:scale-50 in-aria-pressed:opacity-0";

    // The on icon sits over the off icon, filled: important, since an icon's own fill-none would win otherwise.
    private const string OnIcon = Turning + " absolute inset-0 m-auto -rotate-90 scale-50 fill-current! text-warning "
        + "opacity-0 in-aria-pressed:rotate-0 in-aria-pressed:scale-100 in-aria-pressed:opacity-100";

    private const string Words = "inline-grid justify-items-center";

    private const string WordOff = "col-start-1 row-start-1 in-data-[swap=on]:invisible";

    private const string WordOn = "col-start-1 row-start-1 in-data-[swap=off]:invisible";

    /// <summary>
    /// Gets or sets a value indicating whether what the words are about is on, which shows the second of them.
    /// </summary>
    [HtmlAttributeName(OnAttributeName)]
    public bool On { get; set; }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Holder,
            "off" =>
                OffIcon,
            "on" =>
                OnIcon,
            "words" =>
                Words,
            "word-off" =>
                WordOff,
            "word-on" =>
                WordOn,
            _ =>
                throw new InvalidOperationException(
                    "A swap's parts are off, on, words, word-off and word-on, or none for the button, not "
                    + $"\"{part}\"."),
        };
    }

    /// <inheritdoc/>
    protected override void AddAttributesFor(string? part, TagHelperOutput output)
    {
        ArgumentNullException.ThrowIfNull(output);
        if (part == "words")
        {
            output.Attributes.SetAttribute("data-swap", this.On ? "on" : "off");
        }
    }
}
