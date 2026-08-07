using MDWeb.Application;
using MDWeb.Application.Generation;
using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using MDWeb.Infrastructure.Themes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace MDWeb.Tests.Integration;

public class SiteGeneratorIntegrationTests : IDisposable
{
    private readonly string _sourceDir;
    private readonly string _outputDir;

    public SiteGeneratorIntegrationTests()
    {
        _sourceDir = TestPaths.CreateTempDirectory("gen-source");
        _outputDir = TestPaths.CreateTempDirectory("gen-output");

        Directory.CreateDirectory(Path.Combine(_sourceDir, "guides"));
        File.WriteAllText(Path.Combine(_sourceDir, "index.md"), """
            ---
            title: Home
            ---
            # Welcome

            ```csharp
            Console.WriteLine("hi");
            ```
            """);
        File.WriteAllText(Path.Combine(_sourceDir, "guides", "topic.md"), """
            ---
            title: Topic Guide
            order: 1
            ---
            ## Details

            Some content here.
            """);
    }

    [Fact]
    public async Task GenerateAsync_ProducesHtmlPagesAndAssets()
    {
        var provider = TestServiceProvider.Create(TestPaths.DefaultTheme);

        var generator = provider.GetRequiredService<ISiteGenerator>();
        var config = new SiteConfiguration
        {
            SourceDirectory = _sourceDir,
            OutputDirectory = _outputDir,
            ThemeDirectory = TestPaths.DefaultTheme,
            SiteTitle = "Test Site"
        };

        var result = await generator.GenerateAsync(config);

        Assert.True(result.Success, string.Join("; ", result.Errors));
        Assert.Equal(2, result.PagesGenerated);
        Assert.True(File.Exists(Path.Combine(_outputDir, "index.html")));
        Assert.True(File.Exists(Path.Combine(_outputDir, "guides", "topic.html")));
        Assert.True(File.Exists(Path.Combine(_outputDir, "assets", "css", "site.css")));
        Assert.True(File.Exists(Path.Combine(_outputDir, "assets", "vendor", "highlight.min.js")));
        Assert.True(File.Exists(Path.Combine(_outputDir, "assets", "vendor", "mermaid.min.js")));

        var indexHtml = await File.ReadAllTextAsync(Path.Combine(_outputDir, "index.html"));
        Assert.Contains("Test Site", indexHtml);
        Assert.Contains("Welcome", indexHtml);
        Assert.Contains("highlight.min.js", indexHtml);
        Assert.Contains("mermaid.min.js", indexHtml);
        Assert.Contains("language-csharp", indexHtml);
        Assert.Contains("doc-footer", indexHtml);
        Assert.Contains(SiteFooterDefaults.Html, indexHtml);
    }

    [Fact]
    public async Task GenerateAsync_WithCustomFooter_RendersFooterHtml()
    {
        var provider = TestServiceProvider.Create(TestPaths.DefaultTheme);

        var generator = provider.GetRequiredService<ISiteGenerator>();
        var config = new SiteConfiguration
        {
            SourceDirectory = _sourceDir,
            OutputDirectory = _outputDir,
            ThemeDirectory = TestPaths.DefaultTheme,
            SiteTitle = "Test Site",
            FooterHtml = "<p>Custom footer from config</p>"
        };

        var result = await generator.GenerateAsync(config);

        Assert.True(result.Success, string.Join("; ", result.Errors));
        var indexHtml = await File.ReadAllTextAsync(Path.Combine(_outputDir, "index.html"));
        Assert.Contains("<p>Custom footer from config</p>", indexHtml);
        Assert.DoesNotContain(SiteFooterDefaults.Html, indexHtml);
    }

    [Fact]
    public async Task GenerateAsync_PreservesComparisonOperatorsInCodeSnippets()
    {
        var source = TestPaths.CreateTempDirectory("ops-source");
        var output = TestPaths.CreateTempDirectory("ops-output");
        File.WriteAllText(Path.Combine(source, "operators.md"), """
            ---
            title: Operators
            ---
            ```csharp
            if (x <= y && a >= b && c != d) {}
            ```

            Inline `x <= y`.
            """);

        var provider = TestServiceProvider.Create(TestPaths.DefaultTheme);
        var generator = provider.GetRequiredService<ISiteGenerator>();
        var config = new SiteConfiguration
        {
            SourceDirectory = source,
            OutputDirectory = output,
            ThemeDirectory = TestPaths.DefaultTheme,
            SiteTitle = "Ops Test"
        };

        var result = await generator.GenerateAsync(config);

        Assert.True(result.Success, string.Join("; ", result.Errors));
        var html = await File.ReadAllTextAsync(Path.Combine(output, "operators.html"));
        Assert.Contains("x &lt;= y", html);
        Assert.Contains("a &gt;= b", html);
        Assert.Contains("c != d", html);
        Assert.DoesNotContain("≤", html);
        Assert.DoesNotContain("≥", html);
        Assert.DoesNotContain("≠", html);
        Assert.DoesNotContain("⇐", html);
    }

    [Fact]
    public async Task GenerateAsync_RewritesShortenedInternalLinks()
    {
        var provider = TestServiceProvider.Create(TestPaths.DefaultTheme);
        var source = TestPaths.CreateTempDirectory("link-source");
        var output = TestPaths.CreateTempDirectory("link-output");

        Directory.CreateDirectory(Path.Combine(source, "1-foundations"));
        File.WriteAllText(Path.Combine(source, "index.md"), """
            [Chapter](foundations/01-topic.html)
            """);
        File.WriteAllText(Path.Combine(source, "1-foundations", "01-topic.md"), "# Topic");

        var generator = provider.GetRequiredService<ISiteGenerator>();
        var config = new SiteConfiguration
        {
            SourceDirectory = source,
            OutputDirectory = output,
            ThemeDirectory = TestPaths.DefaultTheme
        };

        var result = await generator.GenerateAsync(config);

        Assert.True(result.Success);
        var indexHtml = await File.ReadAllTextAsync(Path.Combine(output, "index.html"));
        Assert.Contains("href=\"1-foundations/01-topic.html\"", indexHtml);
        Assert.DoesNotContain("href=\"foundations/", indexHtml);
    }

    [Fact]
    public async Task GenerateAsync_WithWeChatTheme_ProducesInlineStyledHtmlWithoutAssets()
    {
        var provider = TestServiceProvider.Create(TestPaths.WeChatTheme);

        var generator = provider.GetRequiredService<ISiteGenerator>();
        var config = new SiteConfiguration
        {
            SourceDirectory = _sourceDir,
            OutputDirectory = TestPaths.CreateTempDirectory("wechat-out"),
            ThemeDirectory = TestPaths.WeChatTheme,
            SiteTitle = "WeChat Article",
            ThemeManifest = new FileSystemThemeManifestLoader(NullLogger<FileSystemThemeManifestLoader>.Instance)
                .Load(TestPaths.WeChatTheme)
        };

        var result = await generator.GenerateAsync(config);

        Assert.True(result.Success, string.Join("; ", result.Errors));
        Assert.False(Directory.Exists(Path.Combine(config.OutputDirectory, "assets")));

        var indexHtml = await File.ReadAllTextAsync(Path.Combine(config.OutputDirectory, "index.html"));
        Assert.Contains("mdweb-wechat-article", indexHtml);
        Assert.Contains("style=", indexHtml);
        Assert.DoesNotContain("highlight.min.js", indexHtml);
        Assert.DoesNotContain("class=\"lead\"", indexHtml);
        Assert.Contains("Welcome", indexHtml);
    }

    public void Dispose()
    {
        if (Directory.Exists(_sourceDir))
        {
            Directory.Delete(_sourceDir, recursive: true);
        }

        if (Directory.Exists(_outputDir))
        {
            Directory.Delete(_outputDir, recursive: true);
        }
    }
}
