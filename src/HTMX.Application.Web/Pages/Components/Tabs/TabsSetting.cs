namespace HTMX.Application.Web.Pages.Components.Tabs;

/// <summary>
/// A section of the Tabs page's vertical example, the settings of an invented workspace, one to a tab, named in the
/// query string in lower case.
/// </summary>
public enum TabsSetting
{
    /// <summary>
    /// The workspace's name and region, the section shown first.
    /// </summary>
    General,

    /// <summary>
    /// Who may open the workspace.
    /// </summary>
    Members,

    /// <summary>
    /// What the workspace writes to people about.
    /// </summary>
    Notifications,

    /// <summary>
    /// The other systems the workspace is joined to.
    /// </summary>
    Connections,
}
