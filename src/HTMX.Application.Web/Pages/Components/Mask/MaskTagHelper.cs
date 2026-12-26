namespace HTMX.Application.Web.Pages.Components.Mask;

using System;
using System.Collections.Generic;
using HTMX.Application.Web.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;

/// <summary>
/// Draws a mask as the brand gives it, a picture cut to a shape: <c>mask="hexagon"</c>, <c>mask="diamond"</c>,
/// <c>mask="pentagon"</c>, <c>mask="star"</c>, <c>mask="circle"</c> or <c>mask="squircle"</c> on the picture, or on the
/// element that holds it.
/// </summary>
/// <remarks>
/// <para>
/// Tailwind finds the class names it generates by reading this file, so each is written out whole. It sits beside the
/// Mask page, so that the component is one folder; the base class it shares with the other components stays in
/// TagHelpers.
/// </para>
/// <para>
/// Each shape but the last two is a polygon the element is clipped to, its corners given as fractions of the element's
/// width and height, so the shape scales with the picture. The element is square, so that the shape keeps its
/// proportions.
/// </para>
/// </remarks>
[HtmlTargetElement("*", Attributes = Name)]
public sealed class MaskTagHelper : ComponentTagHelper
{
    private const string Name = "mask";

    private const string Hexagon =
        "aspect-square [clip-path:polygon(50%_0,100%_25%,100%_75%,50%_100%,0_75%,0_25%)]";

    private const string Diamond = "aspect-square [clip-path:polygon(50%_0,100%_50%,50%_100%,0_50%)]";

    private const string Pentagon = "aspect-square [clip-path:polygon(50%_0,100%_38%,82%_100%,18%_100%,0_38%)]";

    // Its polygon is one class, so it is written on one line, where Tailwind finds it whole.
    private const string Star = "aspect-square "
        + "[clip-path:polygon(50%_0,61%_35%,98%_35%,68%_57%,79%_91%,50%_70%,21%_91%,32%_57%,2%_35%,39%_35%)]";

    private const string Circle = "aspect-square [clip-path:circle(50%)]";

    private const string Squircle = "aspect-square [clip-path:inset(0_round_40%)]";

    /// <summary>
    /// Gets the names of the shapes, in the order the brand gives them.
    /// </summary>
    public static IReadOnlyList<string> Shapes { get; } =
        ["hexagon", "diamond", "pentagon", "star", "circle", "squircle"];

    /// <inheritdoc/>
    protected override string AttributeName => Name;

    /// <inheritdoc/>
    protected override string ClassesFor(string? part)
    {
        return part switch
        {
            "hexagon" =>
                Hexagon,
            "diamond" =>
                Diamond,
            "pentagon" =>
                Pentagon,
            "star" =>
                Star,
            "circle" =>
                Circle,
            "squircle" =>
                Squircle,
            _ =>
                throw new InvalidOperationException(
                    "A mask's shape is hexagon, diamond, pentagon, star, circle or squircle, not "
                    + $"\"{part}\"."),
        };
    }
}
