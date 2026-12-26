namespace HTMX.Test.Unit.Application.Web.Pages.Components.PasswordField;

using System.Linq;
using HTMX.Application.Web.Pages.Components.PasswordField;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="PasswordChecks"/> class: how strong a password is,
/// and which rules it meets.
/// </summary>
[TestClass]
public sealed class PasswordChecksTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that a password is weak until it meets the three rules it must, then fair, and strong once
    /// it is long.
    /// </summary>
    /// <param name="password">The password.</param>
    /// <param name="level">How strong it should be.</param>
    /// <param name="met">Whether each rule should be met, in order, Y or N.</param>
    [TestMethod]
    [DataRow(null, PasswordLevel.None, "NNNN", DisplayName = "Nothing typed")]
    [DataRow("", PasswordLevel.None, "NNNN", DisplayName = "Emptied")]
    [DataRow("tall hats", PasswordLevel.Weak, "NYYN", DisplayName = "Too short")]
    [DataRow("aaaaaaaaaaaaaaaaaaaa", PasswordLevel.Weak, "YNYY", DisplayName = "One key held down")]
    [DataRow("my PassWord is long", PasswordLevel.Weak, "YYNY", DisplayName = "A common word, however capitalized")]
    [DataRow("tall blue ha", PasswordLevel.Fair, "YYYN", DisplayName = "Twelve characters")]
    [DataRow("tall blue hats s", PasswordLevel.Strong, "YYYY", DisplayName = "Sixteen characters")]
    public void Check_APassword_SaysHowStrongItIs(string? password, PasswordLevel level, string met)
    {
        // Arrange (Given)
        string? typed = password;

        // Act (When)
        PasswordStrength strength = PasswordChecks.Check(typed);
        string rules = string.Concat(strength.Rules.Select(static rule => rule.IsMet ? "Y" : "N"));

        // Assert (Then)
        Assert.AreEqual(
            (level, met),
            (strength.Level, rules),
            "The password should be as strong as the rules it meets.");
    }

    #endregion Public Methods
}
