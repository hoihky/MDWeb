---
title: Getting Started
order: 1
---

# Getting Started

This guide walks you through creating your first documentation site with MDWeb.

## Prerequisites

- [.NET SDK 10+](https://dotnet.microsoft.com/download)
- A folder of `.md` files (optionally organized in sub-folders)

## Project Layout

Your content folder might look like this:

```
my-docs/
├── index.md
├── getting-started/
│   └── installation.md
└── guides/
    └── writing.md
```

Each markdown file becomes one HTML page. Folder structure becomes the sidebar navigation.

## Generate Your Site

```bash
dotnet run --project src/MDWeb.Cli -- \
  -s ./my-docs \
  -o ./site \
  -t ./themes/default \
  --title "My Project"
```

### CLI Options

| Option | Short | Description |
|--------|-------|-------------|
| `--source` | `-s` | Input folder with markdown files |
| `--output` | `-o` | Output folder for generated HTML |
| `--theme` | `-t` | Theme directory (templates + assets) |
| `--title` | | Site title shown in header |
| `--description` | `-d` | Meta description for SEO |

## Front Matter

Add YAML front matter at the top of any markdown file:

```yaml
---
title: Custom Page Title
order: 2
---
```

- `title` — Display name in navigation and page heading
- `order` — Sort order among siblings (lower numbers first)

## Deploy

Copy the output folder to any static host:

- **GitHub Pages** — Push `output/` to `gh-pages` branch
- **Netlify / Vercel** — Point build output to your `output` directory
- **Local preview** — `npx serve output` or open `index.html` directly
