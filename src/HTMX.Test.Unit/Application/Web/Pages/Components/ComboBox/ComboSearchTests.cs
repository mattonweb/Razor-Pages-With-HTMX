namespace HTMX.Test.Unit.Application.Web.Pages.Components.ComboBox;

using System.Linq;
using HTMX.Application.Web.Pages.Components.ComboBox;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="ComboSearch"/> class: what it suggests for what is
/// typed, and which record the text names once it is sent.
/// </summary>
[TestClass]
public sealed class ComboSearchTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the suggestions hold the text in their name or detail, those that start with it first,
    /// and that a name already chosen lists every venue.
    /// </summary>
    /// <param name="text">What is typed.</param>
    /// <param name="chosenId">The id of the venue chosen, or <see langword="null"/>.</param>
    /// <param name="first">The first suggestion.</param>
    /// <param name="shown">How many show.</param>
    /// <param name="matching">How many match.</param>
    [TestMethod]
    [DataRow(null, null, "Ballast Hall", 8, 24, DisplayName = "Nothing typed")]
    [DataRow(" HAR ", null, "Harbor Room", 3, 3, DisplayName = "Part of a name, in capitals, with space around it")]
    [DataRow("loft", null, "Chandlery Loft", 2, 2, DisplayName = "The end of a name")]
    [DataRow("sampleton", null, "Canal Rooms", 6, 6, DisplayName = "A town")]
    [DataRow("Harbor Room", 10012L, "Ballast Hall", 8, 24, DisplayName = "The name of the one chosen")]
    [DataRow("Harbor Room", 10001L, "Harbor Room", 1, 1, DisplayName = "A name that is not the one chosen's")]
    public void Suggest_Text_FindsWhatHoldsIt(string? text, long? chosenId, string first, int shown, int matching)
    {
        // Arrange (Given)
        ComboList venues = Venues.List;

        // Act (When)
        ComboSuggestions suggestions = ComboSearch.Suggest(venues, text, chosenId);

        // Assert (Then)
        Assert.AreEqual(
            (first, shown, matching),
            (suggestions.Options[0].Name, suggestions.Options.Count, suggestions.Matching),
            "The suggestions should hold the text, eight at most.");
    }

    /// <summary>
    /// Unit test to verify that how many match is said in words.
    /// </summary>
    /// <param name="text">What is typed.</param>
    /// <param name="count">What is said.</param>
    [TestMethod]
    [DataRow("zzz", "No venue matches.", DisplayName = "None")]
    [DataRow("granary", "1 venue.", DisplayName = "One")]
    [DataRow("har", "3 venues.", DisplayName = "Several")]
    public void Count_HowManyMatch_SaysIt(string text, string count)
    {
        // Arrange (Given)
        ComboSuggestions suggestions = ComboSearch.Suggest(Venues.List, text, null);

        // Act (When)
        string said = suggestions.Count;

        // Assert (Then)
        Assert.AreEqual(
            count,
            said,
            "The status line should say how many match.");
    }

    /// <summary>
    /// Unit test to verify that the text decides which record is chosen, the id only telling two of one name apart.
    /// </summary>
    /// <param name="text">The text sent.</param>
    /// <param name="id">The id sent, or <see langword="null"/>.</param>
    /// <param name="chosen">The id of the venue chosen, or <see langword="null"/>.</param>
    /// <param name="candidates">How many it could be.</param>
    /// <param name="refusal">Why none was chosen, or <see langword="null"/>.</param>
    [TestMethod]
    [DataRow("", null, null, 0, null, DisplayName = "No text")]
    [DataRow("old mill", 10019L, 10019L, 0, null, DisplayName = "A shared name and its id")]
    [DataRow("old mill", null, null, 2, "2 venues match \u201cold mill\u201d. Choose one.", DisplayName = "A shared name alone")]
    [DataRow("Granary", 10019L, 10011L, 0, null, DisplayName = "A name typed over the one chosen")]
    [DataRow("quay", null, 10021L, 0, null, DisplayName = "Part of one name")]
    [DataRow("zzz", 10019L, null, 0, "No venue matches \u201czzz\u201d.", DisplayName = "Nothing")]
    public void Match_Text_ChoosesTheOneItNames(string text, long? id, long? chosen, int candidates, string? refusal)
    {
        // Arrange (Given)
        ComboList venues = Venues.List;

        // Act (When)
        ComboMatch match = ComboSearch.Match(venues, text, id);

        // Assert (Then)
        Assert.AreEqual(
            (chosen, candidates, refusal),
            (match.Chosen?.Id, match.Candidates.Count, match.Refusal),
            "The text should choose the venue it names, or say why it names none.");
    }

    /// <summary>
    /// Unit test to verify that a whole name is chosen though other names hold it too.
    /// </summary>
    [TestMethod]
    public void Match_AWholeNameOthersHold_ChoosesIt()
    {
        // Arrange (Given)
        ComboList list = new ComboList
        {
            Field = "hall",
            One = "hall",
            Several = "halls",
            All =
            [
                new ComboOption { Id = 1, Name = "Hall", Detail = string.Empty },
                new ComboOption { Id = 2, Name = "Hall Annex", Detail = string.Empty },
            ],
        };

        // Act (When)
        ComboMatch match = ComboSearch.Match(list, "hall", null);

        // Assert (Then)
        Assert.AreEqual(
            1L,
            match.Chosen?.Id,
            "The venue with that whole name should be chosen.");
    }

    #endregion Public Methods
}
