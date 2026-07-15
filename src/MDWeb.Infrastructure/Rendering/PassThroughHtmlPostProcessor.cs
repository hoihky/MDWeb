using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;

namespace MDWeb.Infrastructure.Rendering;

/// <summary>
/// No-op HTML post-processor for standard site generation.
/// </summary>
public sealed class PassThroughHtmlPostProcessor : IHtmlPostProcessor
{
    public PublishMode Mode => PublishMode.Site;

    public string Process(string html) => html;
}
