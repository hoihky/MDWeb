using Scriban;
using Scriban.Parsing;
using Scriban.Runtime;
using MDWeb.Core.Abstractions;

namespace MDWeb.Infrastructure.Templating;

/// <summary>
/// Scriban-based template engine for rendering HTML pages.
/// </summary>
public sealed class ScribanTemplateEngine : ITemplateEngine
{
    private readonly Dictionary<string, string> _templateSources = new(StringComparer.OrdinalIgnoreCase);
    private string _templatesDirectory = string.Empty;

    public async Task LoadThemeAsync(string themeDirectory, CancellationToken cancellationToken = default)
    {
        _templateSources.Clear();
        _templatesDirectory = Path.Combine(themeDirectory, "templates");

        if (!Directory.Exists(_templatesDirectory))
        {
            throw new DirectoryNotFoundException($"Templates directory not found: {_templatesDirectory}");
        }

        foreach (var file in Directory.GetFiles(_templatesDirectory, "*.scriban"))
        {
            cancellationToken.ThrowIfCancellationRequested();
            var name = Path.GetFileNameWithoutExtension(file)!;
            _templateSources[name] = await File.ReadAllTextAsync(file, cancellationToken);
        }
    }

    public Task<string> RenderAsync(string templateName, object model, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!_templateSources.TryGetValue(templateName, out var source))
        {
            throw new KeyNotFoundException($"Template '{templateName}' not found. Available: {string.Join(", ", _templateSources.Keys)}");
        }

        var template = Template.Parse(source, templateName);
        var context = new TemplateContext
        {
            TemplateLoader = new InMemoryTemplateLoader(_templateSources)
        };

        var scriptObject = new ScriptObject();
        scriptObject.Import(model, renamer: member => ToSnakeCase(member.Name));

        // Inject HTML body after render to avoid Scriban re-indenting multiline markup/code blocks.
        const string contentPlaceholder = "__MDWEB_CONTENT__";
        const string footerPlaceholder = "__MDWEB_FOOTER__";
        string? rawContent = null;
        string? rawFooter = null;
        var contentProperty = model.GetType().GetProperty("Content");
        if (contentProperty?.GetValue(model) is string html)
        {
            rawContent = html;
            scriptObject["content"] = string.Empty;
        }

        var footerProperty = model.GetType().GetProperty("FooterHtml");
        if (footerProperty?.GetValue(model) is string footerHtml)
        {
            rawFooter = footerHtml;
            scriptObject["footer_html"] = string.Empty;
        }

        context.PushGlobal(scriptObject);

        var result = template.Render(context);
        if (rawContent is not null)
        {
            result = result.Replace(contentPlaceholder, rawContent, StringComparison.Ordinal);
        }

        if (rawFooter is not null)
        {
            result = result.Replace(footerPlaceholder, rawFooter, StringComparison.Ordinal);
        }

        return Task.FromResult(result);
    }

    private static string ToSnakeCase(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return name;
        }

        return string.Concat(name.Select((ch, i) =>
            i > 0 && char.IsUpper(ch) ? "_" + char.ToLower(ch) : char.ToLower(ch).ToString()));
    }

    private sealed class InMemoryTemplateLoader(Dictionary<string, string> sources) : ITemplateLoader
    {
        public string GetPath(TemplateContext context, SourceSpan callerSpan, string templateName) => templateName;

        public string Load(TemplateContext context, SourceSpan callerSpan, string templatePath)
        {
            if (!sources.TryGetValue(templatePath, out var content))
            {
                throw new KeyNotFoundException($"Include template '{templatePath}' not found.");
            }

            return content;
        }

        public ValueTask<string?> LoadAsync(TemplateContext context, SourceSpan callerSpan, string templatePath) =>
            new(Load(context, callerSpan, templatePath));
    }
}
