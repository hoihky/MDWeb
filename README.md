# MDWeb — Static Site Generator
do some commit test

Turn folders of Markdown files into beautiful, deployable documentation websites.

## Features

- Recursive folder scanning with automatic sidebar navigation
- Markdown rendering via [Markdig](https://github.com/xoofx/markdig) (tables, task lists, fenced code, emoji)
- YAML front matter for titles and sort order
- Modern responsive theme with search, sidebar, and table of contents
- Syntax highlighting via Highlight.js (Atom One Dark) for fenced code blocks
- Mermaid diagrams rendered client-side (vendored `mermaid@11.15.0`, verified via Socket.dev/CVE advisories)
- Watch mode — rebuild automatically when content or theme files change
- Clean architecture with dependency injection (ASP.NET Core Generic Host)
- Extensible pipeline — swap renderers, templates, or add new steps
- **Automatic internal link rewriting** — normalizes markdown sources to relative `.md` links (IDE/GitHub-friendly) and rewrites HTML output to correct `.html` paths (e.g. `foundations/` → `1-foundations/`)
- **WeChat publishing theme** — export Markdown as inline-styled HTML for 微信公众号 articles
- **PDF export** — combine all markdown pages into a single PDF via headless Chrome (PuppeteerSharp)

## Quick Start

```bash
# Build
dotnet build

# Generate site from sample content
dotnet run --project src/MDWeb.Cli -- \
  --source ./sample-content \
  --output ./output \
  --theme ./themes/default \
  --title "My Documentation"

# Preview (HTTP server recommended for Mermaid diagrams)
npx serve output
# Then open http://localhost:3000
```

## Project Structure

```
MDWeb/
├── src/
│   ├── MDWeb.Core/            # Domain models & interfaces
│   ├── MDWeb.Infrastructure/  # Markdig, Scriban, file I/O
│   ├── MDWeb.Application/     # Pipeline orchestration
│   └── MDWeb.Cli/             # CLI entry point
├── themes/default/            # HTML templates & CSS
├── themes/wechat/             # WeChat Official Account publishing theme
├── sample-content/            # Example markdown docs
├── tests/MDWeb.Tests/         # Unit & integration tests
├── TUTORIAL.md                # Step-by-step build guide
└── output/                    # Generated site (gitignored)
```

## CLI Usage

```
mdweb --source <dir> --output <dir> [options]

  -s, --source <dir>       Input folder with .md files (required)
  -o, --output <dir>       Output folder for HTML (required)
  -t, --theme <dir>        Theme directory (default: ./themes/default)
      --title <text>       Site title
  -d, --description <text> Meta description
  -w, --watch              Rebuild when source or theme files change
      --export-pdf           Also export all markdown as a single PDF
      --pdf-only             Export PDF only (skip HTML site generation)
      --pdf-output <file>    PDF output file path (default: <output>/document.pdf)
  -h, --help               Show help
```

### PDF export

```bash
# PDF only (no HTML site)
dotnet run --project src/MDWeb.Cli -- \
  -s ./docs --pdf-only --pdf-output ./book.pdf -o ./out

# HTML site + companion PDF
dotnet run --project src/MDWeb.Cli -- \
  -s ./docs -o ./site --export-pdf --pdf-output ./book.pdf
```

### Watch mode

```bash
dotnet run --project src/MDWeb.Cli -- \
  -s ./sample-content -o ./output --watch
```

Edit any `.md` file or theme asset and the site rebuilds automatically. Press `Ctrl+C` to stop.

### Tests

```bash
dotnet test
```

## WeChat Article Publishing

Use the `wechat` theme to generate HTML suitable for pasting into the WeChat Official Account editor:

```bash
dotnet run --project src/MDWeb.Cli -- \
  -s ./articles \
  -o ./wechat-out \
  -t ./themes/wechat \
  --title "My Article"
```

The WeChat theme:

- Applies **inline styles** (WeChat strips external CSS and `class` attributes)
- Skips navigation, TOC, and static assets
- Post-processes HTML to remove scripts and unsupported markup
- Wraps output in a minimal preview document for local browser review

See [themes/wechat/README.md](./themes/wechat/README.md) for the full publishing workflow.

## Content Authoring

Place `.md` files in any folder structure. Each file becomes one HTML page.

```yaml
---
title: My Page Title
order: 1
---

# Page content here
```

See `sample-content/` for examples.

## Learn More

Read **[TUTORIAL.md](./TUTORIAL.md)** for the full development guide — architecture, design patterns, and how every layer was built.

## License

MIT
