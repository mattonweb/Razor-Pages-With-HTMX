namespace HTMX.Application.Web.Pages.Components;

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using HTMX.Application.Web.Pages.Components.CodeSample;

/// <summary>
/// Reads the code of an example, the view itself as it is written, so that the code a page shows is always the code that
/// drew the example beside it.
/// </summary>
/// <remarks>
/// A published application holds its views compiled, not as files, so the project embeds every view whose name ends in
/// Example in the assembly, under the name the build gives an embedded file: its folders, with a dot between each.
/// </remarks>
public static class ExampleSource
{
    /// <summary>
    /// Reads the lines of an example's view.
    /// </summary>
    /// <param name="example">The example.</param>
    /// <returns>The lines, in order, each as typed.</returns>
    /// <exception cref="InvalidOperationException">The project embeds no such view.</exception>
    public static IReadOnlyList<CodeLine> Read(ComponentExample example)
    {
        ArgumentNullException.ThrowIfNull(example);
        string name = $"{typeof(ExampleSource).Namespace}.{example.Folder}.{example.View}.cshtml";
        using (Stream? stream = typeof(ExampleSource).Assembly.GetManifestResourceStream(name))
        {
            if (stream is null)
            {
                throw new InvalidOperationException($"The project embeds no view named {name}.");
            }

            using (StreamReader reader = new StreamReader(stream))
            {
                string[] lines = reader.ReadToEnd().TrimEnd().ReplaceLineEndings("\n").Split('\n');
                return [.. lines.Select(static line => new CodeLine { Text = line })];
            }
        }
    }
}
