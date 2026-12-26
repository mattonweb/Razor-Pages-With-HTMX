namespace HTMX.Test.Unit.Application.Web.Pages;

using System.Text;
using HTMX.Application.Web.Pages;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="CsvFile"/> class: its byte order mark, its lines,
/// and values that need quotes or that a spreadsheet would run.
/// </summary>
[TestClass]
public sealed class CsvFileTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a value is written as a spreadsheet will show it, in quotes where it needs them, and
    /// that one that starts as a formula does is made harmless.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <param name="written">The value as the file should hold it.</param>
    [TestMethod]
    [DataRow("Pat Example", "Pat Example", DisplayName = "Plain")]
    [DataRow("", "", DisplayName = "Empty")]
    [DataRow("Example, Inc.", "\"Example, Inc.\"", DisplayName = "A comma")]
    [DataRow("The \"best\"", "\"The \"\"best\"\"\"", DisplayName = "Quotes")]
    [DataRow("One\nTwo", "\"One\nTwo\"", DisplayName = "A line break")]
    [DataRow("=1+1", "'=1+1", DisplayName = "A formula")]
    [DataRow("@SUM(A1,A2)", "\"'@SUM(A1,A2)\"", DisplayName = "A formula with a comma")]
    public void Write_AValue_EscapesIt(string value, string written)
    {
        // Arrange (Given)
        string[][] rows = [[value, "end"]];

        // Act (When)
        string file = Encoding.UTF8.GetString(CsvFile.Write(rows));

        // Assert (Then)
        Assert.AreEqual(
            "\uFEFF" + written + ",end\r\n",
            file,
            "The value should be written as a spreadsheet will show it, after a byte order mark.");
    }

    #endregion Public Methods
}
