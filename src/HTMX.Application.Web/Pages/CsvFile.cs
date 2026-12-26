namespace HTMX.Application.Web.Pages;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

/// <summary>
/// Writes a table as a CSV file a spreadsheet opens as it is meant: comma-separated values in UTF-8, as RFC 4180 gives
/// them.
/// </summary>
/// <remarks>
/// The file starts with a byte order mark, without which Excel reads it in the computer's own code page and spoils any
/// accented letter. A value that starts as a formula does gets an apostrophe before it, so that a spreadsheet shows it
/// and never runs it: a name someone typed as <c>=HYPERLINK(...)</c> would otherwise run on the computer of whoever
/// opens the export.
/// </remarks>
public static class CsvFile
{
    /// <summary>
    /// The content type a CSV file is served with.
    /// </summary>
    public const string ContentType = "text/csv; charset=utf-8";

    // What a spreadsheet takes as the start of a formula.
    private const string FormulaStarts = "=+-@\t\r";

    /// <summary>
    /// Writes the table.
    /// </summary>
    /// <param name="rows">The rows, the header first, each with its values in the columns' order.</param>
    /// <returns>The file's bytes.</returns>
    public static byte[] Write(IEnumerable<IEnumerable<string>> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        IEnumerable<string> lines = rows.Select(static row => string.Join(',', row.Select(Escape)) + "\r\n");
        return [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(string.Concat(lines))];
    }

    /// <summary>
    /// Writes one value: made harmless if it starts as a formula does, and in quotes if it holds a comma, a quote or
    /// a line break.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns>The value as the file holds it.</returns>
    private static string Escape(string value)
    {
        string safe = value.Length > 0 && FormulaStarts.Contains(value[0], StringComparison.Ordinal)
            ? "'" + value
            : value;
        return safe.AsSpan().ContainsAny("\",\r\n")
            ? $"\"{safe.Replace("\"", "\"\"", StringComparison.Ordinal)}\""
            : safe;
    }
}
