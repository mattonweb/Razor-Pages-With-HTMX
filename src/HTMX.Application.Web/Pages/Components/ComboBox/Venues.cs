namespace HTMX.Application.Web.Pages.Components.ComboBox;

/// <summary>
/// The invented venues the Combo box page's sample chooses from, two of which share a name.
/// </summary>
public static class Venues
{
    /// <summary>
    /// Gets the venues, in order of name.
    /// </summary>
    public static ComboList List { get; } = new ComboList
    {
        Field = "venue",
        One = "venue",
        Several = "venues",
        All =
        [
            new ComboOption { Id = 10001, Name = "Ballast Hall", Detail = "Example Bay" },
            new ComboOption { Id = 10002, Name = "Boathouse Two", Detail = "Example Bay" },
            new ComboOption { Id = 10003, Name = "Canal Rooms", Detail = "Sampleton" },
            new ComboOption { Id = 10004, Name = "Chandlery Loft", Detail = "Example Bay" },
            new ComboOption { Id = 10005, Name = "Clock House", Detail = "Placeholder Hill" },
            new ComboOption { Id = 10006, Name = "Compass Room", Detail = "Sampleton" },
            new ComboOption { Id = 10007, Name = "Corn Store", Detail = "Mockup Green" },
            new ComboOption { Id = 10008, Name = "Cooper's Yard", Detail = "Placeholder Hill" },
            new ComboOption { Id = 10009, Name = "Ferry Office", Detail = "Example Bay" },
            new ComboOption { Id = 10010, Name = "Foundry Floor", Detail = "Mockup Green" },
            new ComboOption { Id = 10011, Name = "Granary", Detail = "Mockup Green" },
            new ComboOption { Id = 10012, Name = "Harbor Room", Detail = "Example Bay" },
            new ComboOption { Id = 10013, Name = "Harbor View Suite", Detail = "Sampleton" },
            new ComboOption { Id = 10014, Name = "Lantern Studio", Detail = "Placeholder Hill" },
            new ComboOption { Id = 10015, Name = "Library Annex", Detail = "Sampleton" },
            new ComboOption { Id = 10016, Name = "Lock Keeper's Hall", Detail = "Sampleton" },
            new ComboOption { Id = 10017, Name = "Net Loft", Detail = "Example Bay" },
            new ComboOption { Id = 10018, Name = "Old Mill", Detail = "Mockup Green" },
            new ComboOption { Id = 10019, Name = "Old Mill", Detail = "Sampleton" },
            new ComboOption { Id = 10020, Name = "Orchard Barn", Detail = "Placeholder Hill" },
            new ComboOption { Id = 10021, Name = "Quay House", Detail = "Example Bay" },
            new ComboOption { Id = 10022, Name = "Ropewalk", Detail = "Example Bay" },
            new ComboOption { Id = 10023, Name = "Signal Box", Detail = "Mockup Green" },
            new ComboOption { Id = 10024, Name = "Weavers' Hall", Detail = "Placeholder Hill" },
        ],
    };
}
