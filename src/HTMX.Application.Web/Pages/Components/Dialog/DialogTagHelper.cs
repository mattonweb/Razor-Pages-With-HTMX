namespace HTMX.Application.Web.Pages.Components.Dialog;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a dialog as the brand gives it, a native modal <c>&lt;dialog&gt;</c> over a scrim: <c>dialog</c> on the dialog
/// itself, with a <c>dialog-size</c> of <c>small</c>, <c>medium</c>, <c>large</c> or <c>extra-large</c>, or
/// <c>dialog="confirm"</c> for a confirm dialog, which has one size; then, inside it directly or inside one
/// form, its parts:
/// <list type="bullet">
/// <item><description><c>header</c>, which holds the h2 title and any close button;</description></item>
/// <item><description><c>body</c>, which scrolls on its own; <c>confirm-body</c>, a confirm dialog's, which sets its
/// icon beside its message; or <c>preview-body</c>, a preview dialog's, whose parts stand 12px
/// apart;</description></item>
/// <item><description><c>icon</c>, a confirm dialog's icon in a circle of its tone, danger, or <c>icon-warning</c> or
/// <c>icon-info</c> for another;</description></item>
/// <item><description><c>message</c>, a confirm dialog's message, whose paragraphs and list stand 8px
/// apart;</description></item>
/// <item><description><c>footer</c>, which holds the buttons at the right.</description></item>
/// </list>
/// </summary>
/// <remarks>
/// A large or an extra large dialog fills a window narrower than 48rem, a phone's. Tailwind finds the class names
/// it generates by reading this file, so each is written out whole. A form inside the dialog adds no box of its
/// own, so the header, body and footer lay out as the dialog's own. It sits beside the Dialog page, which opens
/// each kind, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class DialogTagHelper : ComponentTagHelper
{
    private const string Name = "dialog";
    private const string SizeAttributeName = "dialog-size";

    // What every dialog shares: the surface, never nearer than 64px to the window's top and bottom, a column of parts
    // once it is open, and the scrim behind it.
    private const string Shared =
        "max-h-[calc(100dvh_-_2_*_var(--space-8))] rounded-lg border border-line bg-surface p-0 text-fg shadow-popup "
        + "backdrop:bg-scrim open:flex open:flex-col [&>form]:contents";

    // The widest a dialog that does not fill the window may be.
    private const string Inset = " max-w-[calc(100vw_-_2_*_var(--space-4))]";

    // On a phone the two wide sizes take the whole window, edge to edge.
    private const string FillsPhone = Inset + " max-md:h-dvh max-md:max-h-none max-md:w-screen max-md:max-w-none "
        + "max-md:rounded-none max-md:border-0";

    private const string Confirm = Shared + " w-[min(420px,calc(100vw_-_2_*_var(--space-4)))]";

    private const string Header =
        "flex items-center justify-between gap-3 border-b border-line px-4 py-3 [&>h2]:text-base [&>h2]:leading-tight";

    private const string Body = "flex-1 overflow-y-auto p-4";

    private const string ConfirmBody = Body + " flex items-start gap-3";

    private const string PreviewBody = Body + " grid gap-3";

    // What every icon shares: a 40px circle that centers its icon.
    private const string IconShared = "grid size-10 flex-none place-items-center rounded-full";

    private const string Icon = IconShared + " bg-danger-subtle text-danger";

    private const string IconWarning = IconShared + " bg-warning-subtle text-warning";

    private const string IconInfo = IconShared + " bg-info-subtle text-info";

    private const string Message = "grid gap-2 [&_ul]:m-0 [&_ul]:list-disc [&_ul]:pl-5";

    private const string Footer = "flex flex-wrap justify-end gap-2 border-t border-line px-4 py-3";

    /// <summary>
    /// Gets or sets the dialog's size: <c>medium</c>, the default, <c>small</c>, <c>large</c> or <c>extra-large</c>.
    /// A confirm dialog and the parts have none.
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
                Shared + this.SizeClasses(),
            _ when this.Size is not null =>
                throw new InvalidOperationException($"Only a dialog itself has a size, not its \"{part}\"."),
            "confirm" =>
                Confirm,
            "header" =>
                Header,
            "body" =>
                Body,
            "confirm-body" =>
                ConfirmBody,
            "preview-body" =>
                PreviewBody,
            "icon" =>
                Icon,
            "icon-warning" =>
                IconWarning,
            "icon-info" =>
                IconInfo,
            "message" =>
                Message,
            "footer" =>
                Footer,
            _ =>
                throw new InvalidOperationException(
                    "A dialog is a dialog or a confirm, and its parts are header, body, confirm-body, preview-body, "
                    + $"icon, icon-warning, icon-info, message and footer, not \"{part}\"."),
        };
    }

    /// <summary>
    /// Gives the utilities of the dialog's size.
    /// </summary>
    /// <returns>The utilities, led by a space.</returns>
    /// <exception cref="InvalidOperationException">The dialog has no such size.</exception>
    private string SizeClasses()
    {
        return this.Size switch
        {
            null or "medium" =>
                " w-xl" + Inset,
            "small" =>
                " w-[24rem]" + Inset,
            "large" =>
                " w-3xl" + FillsPhone,
            "extra-large" =>
                " w-[64rem]" + FillsPhone,
            _ =>
                throw new InvalidOperationException(
                    $"A dialog's size is small, medium, large or extra-large, not \"{this.Size}\"."),
        };
    }
}
