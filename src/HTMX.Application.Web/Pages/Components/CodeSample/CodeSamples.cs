namespace HTMX.Application.Web.Pages.Components.CodeSample;

using System.Collections.Generic;

/// <summary>
/// The samples on the Code sample page: the command that starts this application, and the controls of the Carousel
/// page with the line that morphs it marked.
/// </summary>
public static class CodeSamples
{
    /// <summary>
    /// Gets the command that starts this application, from the repository's root, and the lines it prints.
    /// </summary>
    public static CodeSampleContent Run { get; } = new CodeSampleContent
    {
        Id = "run",
        Title = "Terminal",
        Lines =
        [
            new CodeLine { Prompt = "$", Text = "dotnet run --project src/HTMX.Application.Web" },
            new CodeLine { Text = "info: Microsoft.Hosting.Lifetime[14]" },
            new CodeLine { Text = "      Now listening on: http://localhost:5049" },
        ],
    };

    /// <summary>
    /// Gets the controls of the Carousel page, numbered, with the line that makes HTMX morph the carousel marked.
    /// </summary>
    public static CodeSampleContent CarouselControls { get; } = new CodeSampleContent
    {
        Id = "carousel-controls",
        Title = "The carousel's controls",
        Lines =
        [
            new CodeLine { Prompt = "1", Text = "<div carousel=\"controls\"" },
            new CodeLine { Prompt = "2", Text = "     hx-boost:inherited=\"true\" hx-target:inherited=\"#tour\"" },
            new CodeLine { Prompt = "3", Text = "     hx-swap:inherited=\"outerMorph\"", Marked = true },
            new CodeLine
            {
                Prompt = "4",
                Text = "     hx-indicator:inherited=\"#tour\" hx-sync:inherited=\"#tour:replace\">",
            },
        ],
    };
}
