using MDWeb.Core.Models;

namespace MDWeb.Core.Abstractions;

/// <summary>
/// Reads markdown content from the file system and builds a content tree.
/// </summary>
public interface IContentReader
{
    Task<ContentFolder> ReadAsync(SiteConfiguration configuration, CancellationToken cancellationToken = default);
}
