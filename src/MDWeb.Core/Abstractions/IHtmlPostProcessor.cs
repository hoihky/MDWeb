using MDWeb.Core.Models;

namespace MDWeb.Core.Abstractions;

/// <summary>
/// Post-processes rendered HTML for a specific publish profile.
/// </summary>
public interface IHtmlPostProcessor
{
    PublishMode Mode { get; }

    string Process(string html);
}
