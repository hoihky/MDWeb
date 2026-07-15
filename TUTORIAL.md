# Building MDWeb: A Static Site Generator Tutorial

This tutorial walks through designing and implementing **MDWeb**, a static site generator that converts folders of Markdown files into beautiful documentation websites. We use **C#**, **ASP.NET Core** (Generic Host + DI), and several classic design patterns.

---

## Table of Contents

1. [What We're Building](#1-what-were-building)
2. [Architecture Design](#2-architecture-design)
3. [Development Plan](#3-development-plan)
4. [Step 1: Solution Setup](#4-step-1-solution-setup)
5. [Step 2: Core Domain Layer](#5-step-2-core-domain-layer)
6. [Step 3: Infrastructure Layer](#6-step-3-infrastructure-layer)
7. [Step 4: Application Pipeline](#7-step-4-application-pipeline)
8. [Step 5: CLI with ASP.NET Core Host](#8-step-5-cli-with-aspnet-core-host)
9. [Step 6: Beautiful Theme](#9-step-6-beautiful-theme)
10. [Design Patterns Reference](#10-design-patterns-reference)
11. [Running & Extending](#11-running--extending)

---

## 1. What We're Building

### Goals

| Goal | How we achieve it |
|------|-------------------|
| Read markdown from nested folders | `FileSystemContentReader` walks the directory tree |
| Generate static HTML | Pipeline renders each page through a layout template |
| Beautiful documentation UI | Custom CSS theme with sidebar, TOC, and search |
| Good OOP & testability | Interfaces in Core, implementations swappable via DI |
| Technical docs & tutorials | Markdig extensions for code blocks, tables, task lists |

### High-Level Flow

```mermaid
flowchart LR
    A[Markdown Folder] --> B[Read Content]
    B --> C[Render Markdown]
    C --> D[Load Theme]
    D --> E[Generate HTML Pages]
    E --> F[Copy Assets]
    F --> G[Static Website]
```

---

## 2. Architecture Design

We follow **Clean Architecture** with four projects:

```
┌─────────────────────────────────────────────────────────┐
│                      MDWeb.Cli                          │
│              (Entry point, DI composition)              │
└────────────────────────┬────────────────────────────────┘
                         │
┌────────────────────────▼────────────────────────────────┐
│                  MDWeb.Application                      │
│     SiteGenerator, Pipeline Steps, NavigationBuilder    │
└────────────────────────┬────────────────────────────────┘
                         │ depends on interfaces
┌────────────────────────▼────────────────────────────────┐
│                    MDWeb.Core                           │
│        Models, IContentReader, IMarkdownRenderer,       │
│        ITemplateEngine, IGenerationStep, etc.           │
└────────────────────────▲────────────────────────────────┘
                         │ implements
┌────────────────────────┴────────────────────────────────┐
│               MDWeb.Infrastructure                      │
│   Markdig, Scriban, FileSystem readers/writers          │
└─────────────────────────────────────────────────────────┘
```

### Why this split?

- **Core** has zero dependencies — pure domain logic and contracts
- **Application** orchestrates the workflow without knowing about Markdig or Scriban
- **Infrastructure** contains all I/O and third-party library details
- **Cli** wires everything together using ASP.NET Core's DI container

### Key Interfaces

| Interface | Responsibility |
|-----------|----------------|
| `IContentReader` | Scan source folder → content tree |
| `IMarkdownRenderer` | Markdown string → HTML |
| `ITemplateEngine` | Template + model → final HTML page |
| `IThemeProvider` | Copy CSS/JS assets to output |
| `IOutputWriter` | Write files to disk |
| `IGenerationStep` | One step in the pipeline |
| `ISiteGenerator` | Facade for the entire process |
| `ISiteBuilder` | Fluent configuration builder |

---

## 3. Development Plan

| Phase | Task | Output |
|-------|------|--------|
| 1 | Create solution & projects | `MDWeb.sln`, 4 projects |
| 2 | Define domain models | `ContentNode`, `MarkdownPage`, `SiteConfiguration` |
| 3 | Define interfaces | Abstractions in `MDWeb.Core` |
| 4 | Implement file reader | `FileSystemContentReader` |
| 5 | Implement markdown renderer | `MarkdigMarkdownRenderer` |
| 6 | Implement template engine | `ScribanTemplateEngine` |
| 7 | Build generation pipeline | 5 chained `IGenerationStep`s |
| 8 | Create CLI host | `Microsoft.Extensions.Hosting` |
| 9 | Design theme | Scriban layout + CSS |
| 10 | Sample content & docs | `sample-content/`, README |

---

## 4. Step 1: Solution Setup

Create the solution and projects:

```bash
dotnet new sln -n MDWeb
dotnet new classlib -n MDWeb.Core -o src/MDWeb.Core
dotnet new classlib -n MDWeb.Infrastructure -o src/MDWeb.Infrastructure
dotnet new classlib -n MDWeb.Application -o src/MDWeb.Application
dotnet new console -n MDWeb.Cli -o src/MDWeb.Cli

dotnet sln add src/MDWeb.Core src/MDWeb.Infrastructure src/MDWeb.Application src/MDWeb.Cli

dotnet add src/MDWeb.Infrastructure reference src/MDWeb.Core
dotnet add src/MDWeb.Application reference src/MDWeb.Core
dotnet add src/MDWeb.Cli reference src/MDWeb.Application src/MDWeb.Infrastructure
```

Add NuGet packages:

```bash
# Infrastructure
dotnet add src/MDWeb.Infrastructure package Markdig
dotnet add src/MDWeb.Infrastructure package Scriban
dotnet add src/MDWeb.Infrastructure package Microsoft.Extensions.Logging.Abstractions

# Application
dotnet add src/MDWeb.Application package Microsoft.Extensions.Logging.Abstractions
dotnet add src/MDWeb.Application package Microsoft.Extensions.DependencyInjection.Abstractions

# CLI (ASP.NET Core hosting stack)
dotnet add src/MDWeb.Cli package Microsoft.Extensions.Hosting
```

---

## 5. Step 2: Core Domain Layer

### Composite Pattern — Content Tree

The filesystem maps naturally to a **Composite** tree:

```csharp
public abstract class ContentNode
{
    public required string Name { get; init; }
    public required string RelativePath { get; init; }
    public string? Title { get; set; }
    public int Order { get; set; }
}

public sealed class ContentFolder : ContentNode
{
    public List<ContentNode> Children { get; } = [];
}

public sealed class MarkdownPage : ContentNode
{
    public required string SourceFilePath { get; init; }
    public string RawMarkdown { get; set; } = string.Empty;
    public string HtmlContent { get; set; } = string.Empty;
    public Dictionary<string, string> FrontMatter { get; } = new();
}
```

- `ContentFolder` = composite (contains children)
- `MarkdownPage` = leaf (one `.md` file)

### Builder Pattern — Site Configuration

```csharp
var config = new SiteBuilder()
    .WithSource("./docs")
    .WithOutput("./site")
    .WithTheme("./themes/default")
    .WithTitle("My API Docs")
    .Build();
```

The builder validates required fields and returns an immutable `SiteConfiguration`.

### Site Context

`SiteContext` is passed through every pipeline step, accumulating state:

```csharp
public sealed class SiteContext
{
    public required SiteConfiguration Configuration { get; init; }
    public ContentFolder Root { get; set; } = null!;
    public List<MarkdownPage> AllPages { get; } = [];
    public MarkdownPage? HomePage { get; set; }
}
```

---

## 6. Step 3: Infrastructure Layer

### Reading Markdown Files

`FileSystemContentReader` recursively walks the source directory:

1. For each subfolder → create a `ContentFolder`, recurse
2. For each `*.md` file → create a `MarkdownPage`, read content
3. Parse YAML front matter (`title`, `order`)
4. Sort children (home page first, then by order, then alphabetically)

Front matter example:

```markdown
---
title: Installation Guide
order: 2
---

# Installation
...
```

### Strategy Pattern — Markdown Rendering

`MarkdigMarkdownRenderer` implements `IMarkdownRenderer`:

```csharp
_pipeline = new MarkdownPipelineBuilder()
    .UseAdvancedExtensions()
    .UseAutoIdentifiers(AutoIdentifierOptions.GitHub)  // heading anchors
    .UsePipeTables()
    .UseTaskLists()
    .UseBootstrap()
    .Build();
```

Swapping to another parser (e.g., custom) means implementing `IMarkdownRenderer` and registering it in DI.

### Strategy Pattern — Template Engine

`ScribanTemplateEngine` loads `.scriban` templates from `themes/default/templates/`:

```csharp
public async Task<string> RenderAsync(string templateName, object model, ...)
{
    var template = Template.Parse(_templateSources[templateName]);
    var context = new TemplateContext();
    scriptObject.Import(model, renamer: member => ToSnakeCase(member.Name));
    return template.Render(context);
}
```

Scriban was chosen because it's fast, lightweight, and works well for static generation without needing the full Razor runtime.

### Output Writer

`FileSystemOutputWriter` handles:
- Cleaning the output directory before generation
- Writing HTML files preserving folder structure
- Copying asset files

---

## 7. Step 4: Application Pipeline

### Chain of Responsibility

Each step implements `IGenerationStep`:

```csharp
public interface IGenerationStep
{
    string Name { get; }
    Task ExecuteAsync(SiteContext context, CancellationToken cancellationToken = default);
}
```

The five steps run in order:

| Step | Class | What it does |
|------|-------|--------------|
| 1 | `ReadContentStep` | Build content tree from filesystem |
| 2 | `RenderMarkdownStep` | Convert all pages to HTML |
| 3 | `LoadThemeStep` | Parse Scriban templates |
| 4 | `GeneratePagesStep` | Render layout for each page |
| 5 | `CopyAssetsStep` | Copy CSS/JS to output |

```csharp
public sealed class SiteGenerationPipeline
{
    public async Task ExecuteAsync(SiteContext context, ...)
    {
        foreach (var step in _steps)
            await step.ExecuteAsync(context, cancellationToken);
    }
}
```

### Facade Pattern — SiteGenerator

`SiteGenerator` hides pipeline complexity behind one method:

```csharp
public async Task<GenerationResult> GenerateAsync(SiteConfiguration configuration, ...)
{
    outputWriter.SetOutputDirectory(configuration.OutputDirectory);
    outputWriter.CleanOutputDirectory();

    var context = new SiteContext { Configuration = configuration };
    await pipeline.ExecuteAsync(context, cancellationToken);

    return GenerationResult.Ok(...);
}
```

### Navigation Builder

`NavigationBuilder` converts the content tree into a flat list for simple template rendering:

```csharp
public static List<FlatNavItem> Flatten(NavigationItem root)
{
    // Depth-first traversal with depth tracking for indentation
}
```

---

## 8. Step 5: CLI with ASP.NET Core Host

Even though MDWeb generates static sites (not a web server), we use **ASP.NET Core's Generic Host** for:

- **Dependency Injection** — `IServiceCollection` registers all components
- **Logging** — structured `ILogger<T>` throughout the pipeline
- **Configuration** — extensible to `appsettings.json` later

```csharp
var host = Host.CreateDefaultBuilder()
    .ConfigureServices(services =>
    {
        services.AddMDWebApplication();
        services.AddMDWebInfrastructure(themeDir);
    })
    .Build();

var generator = host.Services.GetRequiredService<ISiteGenerator>();
var result = await generator.GenerateAsync(config);
```

### Dependency Injection Registration

**Application** (`AddMDWebApplication`):
```csharp
services.AddSingleton<ISiteBuilder, SiteBuilder>();
services.AddSingleton<ISiteGenerator, SiteGenerator>();
services.AddSingleton<IGenerationStep, ReadContentStep>();
services.AddSingleton<IGenerationStep, RenderMarkdownStep>();
// ... more steps
```

**Infrastructure** (`AddMDWebInfrastructure`):
```csharp
services.AddSingleton<IContentReader, FileSystemContentReader>();
services.AddSingleton<IMarkdownRenderer, MarkdigMarkdownRenderer>();
services.AddSingleton<ITemplateEngine, ScribanTemplateEngine>();
services.AddSingleton<IOutputWriter, FileSystemOutputWriter>();
```

---

## 9. Step 6: Beautiful Theme

A theme consists of:

```
themes/default/
├── templates/
│   └── layout.scriban      # Main HTML layout
└── assets/
    ├── css/site.css        # Styles
    └── js/site.js          # Sidebar toggle & search
```

### Layout Template

The Scriban layout includes:

- **Sticky top bar** with site title and search
- **Sidebar** with indented navigation (depth-based padding)
- **Main content** area with rendered markdown
- **Table of contents** (auto-generated from headings)
- **Responsive design** — collapsible sidebar on mobile

### CSS Design Choices

| Element | Design |
|---------|--------|
| Typography | Inter (body) + JetBrains Mono (code) |
| Colors | Indigo accent on slate neutrals |
| Code blocks | Dark background with rounded corners |
| Tables | Subtle shadow, zebra striping |
| TOC | Sticky right sidebar on desktop |

### Relative Path Handling

Nested pages like `guides/architecture.html` need `../assets/css/site.css`. We compute a path prefix based on nesting depth:

```csharp
var depth = page.OutputRelativePath.Count(c => c == '/');
var pathPrefix = depth == 0 ? "" : string.Concat(Enumerable.Repeat("../", depth));
```

---

## 10. Design Patterns Reference

| Pattern | Where | Why |
|---------|-------|-----|
| **Composite** | `ContentFolder` / `MarkdownPage` | Mirror nested folder structure |
| **Builder** | `SiteBuilder` | Fluent, validated configuration |
| **Strategy** | `IMarkdownRenderer`, `ITemplateEngine` | Swappable algorithms |
| **Chain of Responsibility** | `IGenerationStep` pipeline | Ordered, extensible processing |
| **Facade** | `SiteGenerator` | Simple API over complex subsystem |
| **Dependency Injection** | ASP.NET Core Host | Loose coupling, testability |
| **Repository** (light) | `IContentReader` | Abstract data access from filesystem |

### SOLID Principles Applied

- **S** — Each pipeline step has one job
- **O** — Add new steps without modifying existing ones
- **L** — All `ContentNode` subtypes work in the tree uniformly
- **I** — Small, focused interfaces (`IMarkdownRenderer`, `IOutputWriter`)
- **D** — Application depends on Core abstractions, not Infrastructure

---

## 11. Running & Extending

### Generate Your Site

```bash
dotnet run --project src/MDWeb.Cli -- \
  -s ./my-docs \
  -o ./site \
  -t ./themes/default \
  --title "My Project Docs"
```

### Deploy

Copy the `output/` folder to any static host:
- GitHub Pages
- Netlify / Vercel
- Azure Static Web Apps
- Any web server (nginx, IIS)

### Extension Ideas

1. **Custom theme** — Copy `themes/default/`, modify CSS and `layout.scriban`
2. **Syntax highlighting** — Add Highlight.js to the theme assets
3. **PDF export** — New `IGenerationStep` using a PDF library
4. **Live preview** — Add an ASP.NET Core minimal API project that runs the pipeline on file change
5. **Razor templates** — Implement `ITemplateEngine` with RazorLight
6. **Plugins** — Load `IGenerationStep` implementations from assemblies via reflection

### Adding a New Pipeline Step

```csharp
public sealed class SitemapStep(IOutputWriter writer) : IGenerationStep
{
    public string Name => "Generate Sitemap";

    public async Task ExecuteAsync(SiteContext context, CancellationToken ct)
    {
        var urls = context.AllPages.Select(p => p.OutputRelativePath);
        var xml = BuildSitemapXml(urls);
        await writer.WriteTextAsync("sitemap.xml", xml, ct);
    }
}

// Register in DependencyInjection.cs:
services.AddSingleton<IGenerationStep, SitemapStep>();
```

---

## Summary

You now have a production-ready static site generator that:

1. Scans nested markdown folders
2. Renders beautiful HTML with navigation and TOC
3. Uses clean architecture with proven design patterns
4. Runs on ASP.NET Core's hosting infrastructure
5. Is fully extensible through interfaces and pipeline steps

The complete source code is in this repository. Start with `sample-content/`, run the CLI, and open `output/index.html` to see the result.

Happy documenting!
