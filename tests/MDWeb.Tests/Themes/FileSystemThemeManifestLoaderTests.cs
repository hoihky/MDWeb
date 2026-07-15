using MDWeb.Core.Models;
using MDWeb.Infrastructure.Themes;
using Microsoft.Extensions.Logging.Abstractions;

namespace MDWeb.Tests.Themes;

public class FileSystemThemeManifestLoaderTests
{
    [Fact]
    public void Load_MissingManifest_ReturnsSiteDefaults()
    {
        var loader = new FileSystemThemeManifestLoader(NullLogger<FileSystemThemeManifestLoader>.Instance);

        var manifest = loader.Load(TestPaths.DefaultTheme);

        Assert.Equal(PublishMode.Site, manifest.PublishMode);
        Assert.True(manifest.CopyAssets);
        Assert.True(manifest.IncludeNavigation);
    }

    [Fact]
    public void Load_WeChatTheme_ReturnsWeChatProfile()
    {
        var loader = new FileSystemThemeManifestLoader(NullLogger<FileSystemThemeManifestLoader>.Instance);

        var manifest = loader.Load(TestPaths.WeChatTheme);

        Assert.Equal(PublishMode.WeChat, manifest.PublishMode);
        Assert.False(manifest.CopyAssets);
        Assert.False(manifest.IncludeNavigation);
        Assert.False(manifest.IncludeTableOfContents);
        Assert.True(manifest.IncludePreviewWrapper);
    }
}
