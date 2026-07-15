using MDWeb.Application.Generation;
using MDWeb.Application.Pipeline;
using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using MDWeb.Infrastructure.Content;
using MDWeb.Infrastructure.Rendering;
using Microsoft.Extensions.Logging.Abstractions;

namespace MDWeb.Tests.Pipeline;

public class SiteGenerationPipelineTests
{
    [Fact]
    public async Task ExecuteAsync_RunsAllStepsInOrder()
    {
        var steps = new List<FakeStep>
        {
            new("Alpha"),
            new("Beta"),
            new("Gamma")
        };

        var pipeline = new SiteGenerationPipeline(steps, NullLogger<SiteGenerationPipeline>.Instance);
        var context = new SiteContext
        {
            Configuration = new SiteConfiguration
            {
                SourceDirectory = "/tmp",
                OutputDirectory = "/tmp/out",
                ThemeDirectory = "/tmp/theme"
            }
        };

        await pipeline.ExecuteAsync(context);

        Assert.Equal(["Alpha", "Beta", "Gamma"], steps.Select(s => s.Name).ToList());
        Assert.True(steps.All(s => s.Executed));
    }

    [Fact]
    public async Task ReadContentStep_LoadsMarkdownFromDisk()
    {
        var source = TestPaths.CreateTempDirectory("read-content");
        await File.WriteAllTextAsync(Path.Combine(source, "hello.md"), """
            ---
            title: Hello Page
            ---
            # Hello
            """);

        var step = new ReadContentStep(
            new FileSystemContentReader(NullLogger<FileSystemContentReader>.Instance),
            NullLogger<ReadContentStep>.Instance);

        var context = new SiteContext
        {
            Configuration = new SiteConfiguration
            {
                SourceDirectory = source,
                OutputDirectory = TestPaths.CreateTempDirectory("read-out"),
                ThemeDirectory = TestPaths.DefaultTheme
            }
        };

        await step.ExecuteAsync(context);

        Assert.Single(context.AllPages);
        Assert.Equal("Hello Page", context.AllPages[0].Title);
    }

    [Fact]
    public async Task RenderMarkdownStep_ConvertsPagesToHtml()
    {
        var page = new MarkdownPage
        {
            Name = "test",
            RelativePath = "test.md",
            SourceFilePath = "/tmp/test.md",
            RawMarkdown = "## Section",
            OutputRelativePath = "test.html"
        };

        var context = new SiteContext
        {
            Configuration = new SiteConfiguration
            {
                SourceDirectory = "/tmp",
                OutputDirectory = "/tmp/out",
                ThemeDirectory = TestPaths.DefaultTheme
            }
        };
        context.AllPages.Add(page);

        var step = new RenderMarkdownStep(
            new MarkdigMarkdownRenderer(),
            NullLogger<RenderMarkdownStep>.Instance);

        await step.ExecuteAsync(context);

        Assert.Contains("<h2", page.HtmlContent);
        Assert.NotEmpty(page.TableOfContents);
    }

    private sealed class FakeStep(string name) : IGenerationStep
    {
        public string Name { get; } = name;
        public bool Executed { get; private set; }

        public Task ExecuteAsync(SiteContext context, CancellationToken cancellationToken = default)
        {
            Executed = true;
            return Task.CompletedTask;
        }
    }
}
