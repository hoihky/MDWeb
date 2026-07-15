using System.Text;
using AngleSharp;
using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using MDWeb.Core.Abstractions;
using MDWeb.Core.Models;

namespace MDWeb.Infrastructure.Rendering;

/// <summary>
/// Converts rendered HTML into WeChat Official Account compatible markup:
/// inline styles only, stripped scripts/classes, safe tag subset.
/// </summary>
public sealed class WeChatHtmlPostProcessor : IHtmlPostProcessor
{
    private static readonly HashSet<string> RemovedTags = new(StringComparer.OrdinalIgnoreCase)
    {
        "script", "style", "link", "iframe", "noscript", "object", "embed", "form", "input", "button"
    };

    private readonly HtmlParser _parser = new();

    public PublishMode Mode => PublishMode.WeChat;

    public string Process(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
        {
            return string.Empty;
        }

        var document = _parser.ParseDocument($"<body>{html}</body>");
        var body = document.Body!;
        SanitizeChildren(body);

        foreach (var element in body.QuerySelectorAll("*").OfType<IElement>().ToList())
        {
            if (RemovedTags.Contains(element.TagName))
            {
                element.Remove();
                continue;
            }

            ReplaceMermaidBlocks(element);
            StripUnsupportedAttributes(element);
            ApplyPresetStyle(element);
            NormalizeCodeBlocks(element);
        }

        return ExtractBodyHtml(body);
    }

    private static void SanitizeChildren(IElement parent)
    {
        foreach (var child in parent.Children.ToList())
        {
            if (RemovedTags.Contains(child.TagName))
            {
                child.Remove();
                continue;
            }

            SanitizeChildren(child);
        }
    }

    private static void ReplaceMermaidBlocks(IElement element)
    {
        if (!element.TagName.Equals("pre", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var code = element.QuerySelector("code");
        var className = code?.ClassName ?? element.ClassName ?? string.Empty;
        if (!className.Contains("mermaid", StringComparison.OrdinalIgnoreCase)
            && !className.Contains("language-mermaid", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var replacement = element.Owner!.CreateElement("section");
        replacement.SetAttribute("style", WeChatStylePresets.DiagramPlaceholder);
        replacement.TextContent = "[Diagram: export as image and upload in WeChat editor]";
        element.ReplaceWith(replacement);
    }

    private static void StripUnsupportedAttributes(IElement element)
    {
        var remove = element.Attributes
            .Where(a => a.Name is "class" or "id"
                        || a.Name.StartsWith("data-", StringComparison.OrdinalIgnoreCase)
                        || a.Name.StartsWith("on", StringComparison.OrdinalIgnoreCase))
            .Select(a => a.Name)
            .ToList();

        foreach (var name in remove)
        {
            element.RemoveAttribute(name);
        }
    }

    private static void ApplyPresetStyle(IElement element)
    {
        var preset = element.TagName.ToLowerInvariant() switch
        {
            "h1" => WeChatStylePresets.H1,
            "h2" => WeChatStylePresets.H2,
            "h3" => WeChatStylePresets.H3,
            "h4" => WeChatStylePresets.H4,
            "h5" => WeChatStylePresets.H5,
            "h6" => WeChatStylePresets.H6,
            "p" => WeChatStylePresets.Paragraph,
            "a" => WeChatStylePresets.Link,
            "strong" or "b" => WeChatStylePresets.Strong,
            "em" or "i" => WeChatStylePresets.Emphasis,
            "blockquote" => WeChatStylePresets.Blockquote,
            "ul" => WeChatStylePresets.UnorderedList,
            "ol" => WeChatStylePresets.OrderedList,
            "li" => WeChatStylePresets.ListItem,
            "img" => WeChatStylePresets.Image,
            "table" => WeChatStylePresets.Table,
            "th" => WeChatStylePresets.TableHeaderCell,
            "td" => WeChatStylePresets.TableCell,
            "hr" => WeChatStylePresets.HorizontalRule,
            "code" when IsInlineCode(element) => WeChatStylePresets.InlineCode,
            _ => null
        };

        if (preset is not null)
        {
            MergeStyle(element, preset);
        }

        if (element.TagName.Equals("img", StringComparison.OrdinalIgnoreCase))
        {
            element.SetAttribute("alt", element.GetAttribute("alt") ?? string.Empty);
        }
    }

    private static bool IsInlineCode(IElement code)
    {
        var parent = code.ParentElement;
        return parent is null
               || !parent.TagName.Equals("pre", StringComparison.OrdinalIgnoreCase);
    }

    private static void NormalizeCodeBlocks(IElement element)
    {
        if (!element.TagName.Equals("pre", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        MergeStyle(element, WeChatStylePresets.CodeBlock);

        foreach (var code in element.QuerySelectorAll("code").OfType<IElement>())
        {
            code.RemoveAttribute("style");
            code.RemoveAttribute("class");
        }
    }

    private static void MergeStyle(IElement element, string preset)
    {
        var existing = element.GetAttribute("style");
        if (string.IsNullOrWhiteSpace(existing))
        {
            element.SetAttribute("style", preset);
            return;
        }

        element.SetAttribute("style", $"{existing.TrimEnd(';')}; {preset}");
    }

    private static string ExtractBodyHtml(IElement body)
    {
        var builder = new StringBuilder();
        foreach (var child in body.ChildNodes)
        {
            builder.Append(child.ToHtml());
        }

        return builder.ToString();
    }
}
