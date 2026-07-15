---
title: Writing Content
order: 2
---

# Writing Content

MDWeb supports standard Markdown plus extensions for technical documentation.

## Headings

Use `#` through `######` for headings. A table of contents is auto-generated from `h2`–`h4` headings on each page.

## Code Blocks

Fenced code blocks are rendered with syntax-friendly styling:

```csharp
public class HelloWorld
{
    public static void Main()
    {
        Console.WriteLine("Hello, MDWeb!");
    }
}
```

Inline `code` is also supported.

## Lists

### Unordered

- Item one
- Item two
  - Nested item

### Ordered

1. First step
2. Second step
3. Third step

### Task Lists

- [x] Read the getting started guide
- [x] Generate your first site
- [ ] Customize the theme
- [ ] Deploy to production

## Tables

| Syntax | Result |
|--------|--------|
| `**bold**` | **bold** |
| `*italic*` | *italic* |
| `` `code` `` | `code` |

## Blockquotes

> Good documentation is written for the reader, not the author.
> Keep sentences short and examples practical.

## Links and Images

```markdown
[MDWeb on GitHub](https://github.com)
![Alt text](./images/diagram.png)
```

Place images in your content folder and reference them with relative paths.

## Tips

1. Use `index.md` or `README.md` as your home page
2. Name files with kebab-case for clean URLs (`my-guide.md` → `my-guide.html`)
3. Group related pages in sub-folders for logical navigation
