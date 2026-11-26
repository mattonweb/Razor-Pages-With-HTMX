namespace HTMX.Test.Unit.Application.Web.Pages.Components.Dialog;

using System;
using System.Linq;
using HTMX.Application.Web.Pages.Components.Dialog;
using Microsoft.VisualStudio.TestTools.UnitTesting;

/// <summary>
/// Contains unit tests for verifying the behavior of the <see cref="IndexModel"/> class: the Dialog page, which opens
/// a dialog, a confirm dialog in each of its tones and a preview dialog.
/// </summary>
[TestClass]
public sealed class IndexModelTests
{
    #region Public Methods

    /// <summary>
    /// Unit test to verify that the page's heading takes the focus when HTMX loaded the page, as a boosted link or Back
    /// does, and not when the browser loaded it on its own.
    /// </summary>
    /// <param name="kind">What sent the request, by its name in <see cref="HtmxRequest"/>.</param>
    /// <param name="focused">Whether the heading should take the focus.</param>
    [TestMethod]
    [DataRow(nameof(HtmxRequest.None), false, DisplayName = "Loaded by the browser")]
    [DataRow(nameof(HtmxRequest.Boosted), true, DisplayName = "Loaded by a boosted link")]
    [DataRow(nameof(HtmxRequest.HistoryRestore), true, DisplayName = "Loaded by Back")]
    public void OnGet_LoadedByHtmx_FocusesTheHeading(string kind, bool focused)
    {
        // Arrange (Given)
        IndexModel page = new IndexModel
        {
            PageContext = PageRequests.Create(Enum.Parse<HtmxRequest>(kind), "/Components/Dialog/Index"),
        };

        // Act (When)
        page.OnGet();

        // Assert (Then)
        Assert.AreEqual(
            focused,
            page.HeadingFocused,
            "Only a page that HTMX loaded should put the keyboard on its heading.");
    }

    /// <summary>
    /// Unit test to verify that the preview dialog's diff lists only fields whose value the roll-back would change, as
    /// the brand's diff does.
    /// </summary>
    [TestMethod]
    public void RollBack_EachField_ChangesItsValue()
    {
        // Arrange (Given)
        IndexModel page = new IndexModel();

        // Act (When)
        int changes = page.RollBack.Changes.Count;
        bool eachChanges = page.RollBack.Changes.All(change => change.Before != change.After);

        // Assert (Then)
        Assert.AreEqual(
            (2, true),
            (changes, eachChanges),
            "The diff should list its two fields, each with a value that changes.");
    }

    #endregion Public Methods
}
