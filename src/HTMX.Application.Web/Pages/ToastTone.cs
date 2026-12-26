namespace HTMX.Application.Web.Pages;

/// <summary>
/// The tone of a toast, which gives it an icon when its result is not the one a glance would expect. Most toasts are
/// neutral, since the message says enough.
/// </summary>
public enum ToastTone
{
    /// <summary>
    /// An action ran, as it should: no icon.
    /// </summary>
    Neutral = 0,

    /// <summary>
    /// Something the user waited for has finished.
    /// </summary>
    Success = 1,

    /// <summary>
    /// Something was only partly done, or a time ran out.
    /// </summary>
    Warning = 2,

    /// <summary>
    /// Something failed or was refused.
    /// </summary>
    Danger = 3,
}
