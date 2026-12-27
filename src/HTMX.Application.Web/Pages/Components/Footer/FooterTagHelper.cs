namespace HTMX.Application.Web.Pages.Components.Footer;

using System;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a footer as the brand gives it, the foot of a page people reach from outside the application: <c>footer</c> on
/// the footer; <c>footer="columns"</c> on the element that holds the product and the groups in columns;
/// <c>footer="product"</c> on the product, with <c>footer="name"</c> on its logo and name; <c>footer="group"</c> on
/// each group of links, a navigation landmark, with <c>footer="title"</c> on its heading and <c>footer="links"</c> on
/// its list; and <c>footer="bottom"</c> on the line of small print under them. <c>footer-layout="line"</c> on the
/// footer makes it one row in the middle, whose children are the name, one landmark of links and the small print.
/// </summary>
/// <remarks>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Footer page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class FooterTagHelper : ComponentTagHelper
{
    private const string Name = "footer";
    private const string LayoutAttributeName = "footer-layout";

    private const string Shared = "border-t border-line bg-surface text-sm ";

    private const string Columned = "block p-6";

    // One row in the middle, which wraps; its small print and its links' list take their look from it.
    private const string Line =
        "flex flex-wrap items-center justify-center gap-x-6 gap-y-2 px-6 py-4 [&>small]:text-xs "
        + "[&>small]:text-fg-muted [&_ul]:flex [&_ul]:flex-wrap [&_ul]:justify-center [&_ul]:gap-x-4 [&_ul]:gap-y-2";

    // As many columns of at least 160px as fit, so that they stack one under another on a phone with no breakpoint.
    private const string Columns = "grid grid-cols-[repeat(auto-fit,minmax(10rem,1fr))] gap-6";

    private const string Product = "grid content-start gap-2";

    private const string ProductName = "flex items-center gap-2 text-base font-semibold text-fg [&_svg]:size-7";

    private const string Group = "grid content-start gap-2";

    private const string Title = "text-xs font-semibold text-fg-muted";

    private const string Links = "m-0 grid list-none gap-2 p-0";

    private const string Bottom =
        "mt-6 flex flex-wrap justify-between gap-2 border-t border-line pt-4 text-xs text-fg-muted";

    /// <summary>
    /// Gets or sets how the footer stands: <c>columns</c>, the default, or <c>line</c>.
    /// </summary>
    [HtmlAttributeName(LayoutAttributeName)]
    public string? Layout { get; set; }

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            null =>
                Shared + this.LayoutClasses(),
            "columns" =>
                Columns,
            "product" =>
                Product,
            "name" =>
                ProductName,
            "group" =>
                Group,
            "title" =>
                Title,
            "links" =>
                Links,
            "bottom" =>
                Bottom,
            _ =>
                throw new InvalidOperationException(
                    "A footer's parts are columns, product, name, group, title, links and bottom, or none for the "
                    + $"footer itself, not \"{part}\"."),
        };
    }

    /// <summary>
    /// Gives the utilities of the footer's layout.
    /// </summary>
    /// <returns>The utilities.</returns>
    /// <exception cref="InvalidOperationException">The footer has no such layout.</exception>
    private string LayoutClasses()
    {
        return this.Layout switch
        {
            null or "columns" =>
                Columned,
            "line" =>
                Line,
            _ =>
                throw new InvalidOperationException(
                    $"A footer's layout is columns or line, not \"{this.Layout}\"."),
        };
    }
}
