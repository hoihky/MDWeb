---
title: Architecture Overview
order: 1
---

# Architecture Overview

MDWeb is built with clean architecture principles and several well-known design patterns.

## Solution Structure

```
MDWeb/
├── src/
│   ├── MDWeb.Core/           # Domain models & interfaces
│   ├── MDWeb.Infrastructure/ # File I/O, Markdig, Scriban
│   ├── MDWeb.Application/    # Pipeline & orchestration
│   └── MDWeb.Cli/            # CLI entry point (ASP.NET Core Host)
└── themes/default/           # HTML templates & CSS
```

## Design Patterns

### Composite Pattern

`ContentFolder` and `MarkdownPage` form a tree structure. Folders contain child nodes (pages or sub-folders), mirroring your filesystem.

### Builder Pattern

`SiteBuilder` provides a fluent API to configure source, output, theme, and metadata before generation.

### Strategy Pattern

- `IMarkdownRenderer` — Swap Markdig for another parser
- `ITemplateEngine` — Swap Scriban for Razor or another engine

### Chain of Responsibility

The generation pipeline runs discrete steps in order:

1. **Read Content** — Scan folders and parse markdown
2. **Render Markdown** — Convert `.md` to HTML
3. **Load Theme** — Load Scriban templates
4. **Generate Pages** — Render each page through the layout template
5. **Copy Assets** — Copy CSS, JS, and fonts to output

### Facade Pattern

`SiteGenerator` provides a single `GenerateAsync()` entry point that hides pipeline complexity.

## Dependency Injection

The CLI uses **ASP.NET Core Generic Host** (`Microsoft.Extensions.Hosting`) for:

- Dependency injection container
- Structured logging
- Configuration (extensible for `appsettings.json`)

```csharp
var host = Host.CreateDefaultBuilder()
    .ConfigureServices(services =>
    {
        services.AddMDWebApplication();
        services.AddMDWebInfrastructure(themeDir);
    })
    .Build();
```

## Extension Points

To customize MDWeb:

1. Implement `IMarkdownRenderer` for custom markdown processing
2. Implement `ITemplateEngine` for a different template language
3. Add new `IGenerationStep` implementations and register them in DI
4. Create new themes under `themes/your-theme/`
