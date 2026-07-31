using MDWeb.Application;
using MDWeb.Application.Building;
using MDWeb.Application.Watching;
using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;
using MDWeb.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MDWeb.Cli;

internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        if (args.Length == 0 || args.Contains("--help") || args.Contains("-h"))
        {
            PrintHelp();
            return args.Length == 0 ? 1 : 0;
        }

        var options = ParseArgs(args);

        if (string.IsNullOrWhiteSpace(options.Source))
        {
            Console.Error.WriteLine("Error: --source is required.");
            PrintHelp();
            return 1;
        }

        if (string.IsNullOrWhiteSpace(options.Output))
        {
            if (options.PdfOnly && !string.IsNullOrWhiteSpace(options.PdfOutput))
            {
                options.Output = Path.GetDirectoryName(Path.GetFullPath(options.PdfOutput))!;
            }
            else
            {
                Console.Error.WriteLine("Error: --output is required.");
                PrintHelp();
                return 1;
            }
        }

        var themeDir = options.Theme ?? FindDefaultThemeDirectory();
        if (!Directory.Exists(themeDir))
        {
            Console.Error.WriteLine($"Theme directory not found: {themeDir}");
            return 1;
        }

        if (!Directory.Exists(options.Source))
        {
            Console.Error.WriteLine($"Source directory not found: {options.Source}");
            return 1;
        }

        var host = Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                services.AddMDWebApplication();
                services.AddMDWebInfrastructure(themeDir);
            })
            .Build();

        var builder = host.Services.GetRequiredService<ISiteBuilder>();
        var siteBuilder = builder
            .WithSource(options.Source)
            .WithOutput(options.Output)
            .WithTheme(themeDir)
            .WithTitle(options.Title)
            .WithDescription(options.Description);

        if (options.ExportPdf || options.PdfOnly)
        {
            siteBuilder = siteBuilder.WithPdfExport(options.PdfOutput, options.PdfOnly);
        }

        if (!options.FixMarkdownLinksOnDisk)
        {
            siteBuilder = siteBuilder.WithFixMarkdownLinksOnDisk(false);
        }

        if (!string.IsNullOrWhiteSpace(options.Footer))
        {
            siteBuilder = siteBuilder.WithFooter(options.Footer);
        }
        else if (!string.IsNullOrWhiteSpace(options.FooterFile))
        {
            siteBuilder = siteBuilder.WithFooterFile(options.FooterFile);
        }

        SiteConfiguration config;
        try
        {
            config = siteBuilder.Build();
        }
        catch (FileNotFoundException ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }

        Console.WriteLine("MDWeb — Generating site...");
        Console.WriteLine($"  Source:  {config.SourceDirectory}");
        Console.WriteLine($"  Output:  {config.OutputDirectory}");
        Console.WriteLine($"  Theme:   {config.ThemeDirectory}");
        if (config.PdfExport.ShouldExport)
        {
            var pdfPath = config.PdfExport.OutputFilePath
                ?? Path.Combine(config.OutputDirectory, "document.pdf");
            Console.WriteLine($"  PDF:     {Path.GetFullPath(pdfPath)}");
            if (config.PdfExport.PdfOnly)
            {
                Console.WriteLine("  Mode:    PDF only");
            }
        }
        if (config.ThemeManifest.PublishMode == PublishMode.WeChat)
        {
            Console.WriteLine("  Profile: WeChat article publishing");
        }
        if (options.Watch)
        {
            Console.WriteLine("  Mode:    watch");
        }
        Console.WriteLine();

        if (options.Watch)
        {
            using var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (_, e) =>
            {
                e.Cancel = true;
                cts.Cancel();
            };

            var watcher = host.Services.GetRequiredService<SiteWatchService>();
            await watcher.RunAsync(config, cts.Token);
            return 0;
        }

        var generator = host.Services.GetRequiredService<ISiteGenerator>();
        var result = await generator.GenerateAsync(config);

        if (result.Success)
        {
            Console.WriteLine($"✓ Generated {result.PagesGenerated} pages in {result.Duration.TotalSeconds:F2}s");
            Console.WriteLine($"  Output: {result.OutputDirectory}");
            if (!string.IsNullOrEmpty(result.PdfOutputPath))
            {
                Console.WriteLine($"  PDF:    {result.PdfOutputPath}");
            }
            return 0;
        }

        Console.Error.WriteLine("✗ Generation failed:");
        foreach (var error in result.Errors)
        {
            Console.Error.WriteLine($"  - {error}");
        }

        return 1;
    }

    private static CliOptions ParseArgs(string[] args)
    {
        var options = new CliOptions();

        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--source" or "-s":
                    options.Source = NextValue(args, ref i);
                    break;
                case "--output" or "-o":
                    options.Output = NextValue(args, ref i);
                    break;
                case "--theme" or "-t":
                    options.Theme = NextValue(args, ref i);
                    break;
                case "--title":
                    options.Title = NextValue(args, ref i);
                    break;
                case "--description" or "-d":
                    options.Description = NextValue(args, ref i);
                    break;
                case "--watch" or "-w":
                    options.Watch = true;
                    break;
                case "--export-pdf":
                    options.ExportPdf = true;
                    break;
                case "--pdf-only":
                    options.PdfOnly = true;
                    break;
                case "--pdf-output":
                    options.PdfOutput = NextValue(args, ref i);
                    break;
                case "--no-fix-markdown-links":
                    options.FixMarkdownLinksOnDisk = false;
                    break;
                case "--footer":
                    options.Footer = NextValue(args, ref i);
                    break;
                case "--footer-file":
                    options.FooterFile = NextValue(args, ref i);
                    break;
            }
        }

        return options;
    }

    private static string NextValue(string[] args, ref int index)
    {
        if (index + 1 >= args.Length)
        {
            throw new ArgumentException($"Missing value for {args[index]}");
        }

        return args[++index];
    }

    private static void PrintHelp()
    {
        Console.WriteLine("""
            MDWeb — Static site generator from Markdown folders

            Usage:
              mdweb --source <dir> --output <dir> [options]

            Options:
              -s, --source <dir>       Folder containing markdown files (required)
              -o, --output <dir>       Output folder for generated HTML (required)
              -t, --theme <dir>        Theme directory (default: ./themes/default)
              --title <text>           Site title (default: Documentation)
              -d, --description <text> Site meta description
              -w, --watch              Rebuild automatically when files change
              --export-pdf             Also export all markdown as a single PDF
              --pdf-only               Export PDF only (skip HTML site generation)
              --pdf-output <file>      PDF output file path (default: <output>/document.pdf)
              --no-fix-markdown-links  Do not rewrite source .md link targets on disk
              --footer <html>          Footer HTML fragment
              --footer-file <path>     Footer HTML fragment read from a file
              -h, --help               Show help

            Themes:
              themes/default           Documentation site (navigation, assets, syntax highlighting)
              themes/wechat            WeChat Official Account articles (inline styles, paste-ready)

            Examples:
              mdweb -s ./sample-content -o ./output -t ./themes/default
              mdweb -s ./articles -o ./wechat-out -t ./themes/wechat
              mdweb -s ./docs -o ./site --watch
              mdweb -s ./ebook -o ./out --pdf-only --pdf-output ./ebook.pdf
              mdweb -s ./docs -o ./site --export-pdf --pdf-output ./book.pdf
            """);
    }

    private static string FindDefaultThemeDirectory()
    {
        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "themes", "default"),
            Path.Combine(Directory.GetCurrentDirectory(), "themes", "default"),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "themes", "default"))
        };

        return candidates.FirstOrDefault(Directory.Exists)
            ?? Path.Combine(Directory.GetCurrentDirectory(), "themes", "default");
    }

    private sealed class CliOptions
    {
        public string? Source { get; set; }
        public string? Output { get; set; }
        public string? Theme { get; set; }
        public string Title { get; set; } = "Documentation";
        public string Description { get; set; } = "Generated documentation site";
        public bool Watch { get; set; }
        public bool ExportPdf { get; set; }
        public bool PdfOnly { get; set; }
        public string? PdfOutput { get; set; }
        public bool FixMarkdownLinksOnDisk { get; set; } = true;
        public string? Footer { get; set; }
        public string? FooterFile { get; set; }
    }
}
