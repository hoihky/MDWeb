---
title: MDWeb Documentation
order: 0
---

# Welcome to MDWeb

**MDWeb** is a static site generator that turns folders of Markdown files into beautiful documentation websites.

## Features

- **Folder-based content** — Organize docs in nested folders; navigation is built automatically
- **Markdown extensions** — Tables, task lists, fenced code blocks, and more via Markdig
- **Front matter** — YAML metadata for titles and sort order
- **Beautiful theme** — Modern, responsive layout with sidebar, search, and table of contents
- **Fast generation** — Pure static HTML output, ready to deploy anywhere

## Quick Start

```bash
dotnet run --project src/MDWeb.Cli -- \
  --source ./sample-content \
  --output ./output \
  --theme ./themes/default \
  --title "My Docs"
```

Open `output/index.html` in your browser to view the generated site.

## Why Static Sites?

| Benefit | Description |
|---------|-------------|
| Speed | No server rendering — pages load instantly |
| Security | No database or dynamic backend to attack |
| Hosting | Deploy to GitHub Pages, Netlify, or any static host |
| Version control | Docs live alongside your code in Git |

## Next Steps

Explore the guides in the sidebar to learn how MDWeb works under the hood.
