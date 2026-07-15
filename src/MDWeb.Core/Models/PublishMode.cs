namespace MDWeb.Core.Models;

/// <summary>
/// Output profile for a theme — controls rendering and post-processing behavior.
/// </summary>
public enum PublishMode
{
    /// <summary>Multi-page documentation site with assets and navigation.</summary>
    Site,

    /// <summary>WeChat Official Account article HTML with inline styles.</summary>
    WeChat
}
