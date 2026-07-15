# WeChat Publishing Theme

This theme converts Markdown into **WeChat Official Account** (微信公众号) compatible HTML.

## Features

- **Inline styles only** — survives WeChat editor paste/filtering
- **No external assets** — no CSS/JS copied to output
- **WeChat-safe markdown** — no Mermaid/Bootstrap extensions
- **HTML post-processing** — strips `class`/`id`, removes scripts, styles code blocks
- **Local preview** — optional minimal HTML wrapper for browser preview

## Usage

```bash
dotnet run --project src/MDWeb.Cli -- \
  -s ./articles \
  -o ./wechat-out \
  -t ./themes/wechat \
  --title "My Article"
```

## Publishing Workflow

1. Generate HTML with the `wechat` theme
2. Open the output `.html` file in a browser
3. Select the article content inside `#mdweb-wechat-article` (or the full section)
4. Copy and paste into the WeChat Official Account editor (源码 / rich-text mode)
5. **Re-upload images** in the WeChat editor — local image paths will not work on WeChat servers
6. Replace Mermaid diagram placeholders with exported images
7. Preview on mobile before publishing

## Theme Manifest (`theme.json`)

| Field | Default (wechat) | Description |
|-------|------------------|-------------|
| `publishMode` | `wechat` | Enables WeChat HTML post-processing |
| `layoutTemplate` | `layout` | Scriban template name |
| `copyAssets` | `false` | Skip copying theme assets |
| `includeNavigation` | `false` | No sidebar navigation |
| `includeTableOfContents` | `false` | No TOC panel |
| `includePreviewWrapper` | `true` | Wrap output in minimal HTML for browser preview |

## Creating Custom Publish Themes

Copy `themes/wechat/` and adjust `theme.json` and `layout.scriban`. The WeChat post-processor activates when `publishMode` is `"wechat"`.

For standard documentation sites, use `themes/default` (or omit `theme.json`).
