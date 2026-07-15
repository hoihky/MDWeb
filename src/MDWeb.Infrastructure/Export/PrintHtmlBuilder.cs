using System.Net;
using System.Text;
using MDWeb.Core.Models;

namespace MDWeb.Infrastructure.Export;

/// <summary>
/// Builds a single printable HTML document from composed markdown sections.
/// </summary>
internal static class PrintHtmlBuilder
{
    public const string PrintFileName = "_mdweb-print.html";

    public static string Build(ComposedDocument document)
    {
        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"en\">");
        sb.AppendLine("<head>");
        sb.AppendLine("  <meta charset=\"utf-8\">");
        sb.AppendLine($"  <title>{Encode(document.Title)}</title>");
        sb.AppendLine("  <link rel=\"stylesheet\" href=\"assets/css/site.css\">");
        sb.AppendLine("  <link rel=\"stylesheet\" href=\"assets/vendor/atom-one-dark.min.css\">");
        sb.AppendLine("  <link rel=\"stylesheet\" href=\"assets/css/print.css\">");
        sb.AppendLine("  <style>body { margin: 0; background: #fff; }</style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("  <div class=\"print-document\">");

        sb.AppendLine("    <section class=\"print-cover\">");
        sb.AppendLine($"      <h1>{Encode(document.Title)}</h1>");
        if (!string.IsNullOrWhiteSpace(document.Description))
        {
            sb.AppendLine($"      <p>{Encode(document.Description)}</p>");
        }
        sb.AppendLine("    </section>");

        foreach (var section in document.Sections)
        {
            sb.AppendLine("    <section class=\"print-chapter\">");
            sb.AppendLine("      <header class=\"print-chapter-header\">");
            if (!string.IsNullOrWhiteSpace(section.PartName))
            {
                sb.AppendLine($"        <p class=\"print-part-label\">{Encode(section.PartName)}</p>");
            }
            sb.AppendLine($"        <h2>{Encode(section.Title)}</h2>");
            sb.AppendLine("      </header>");
            sb.AppendLine($"      <div class=\"doc-body\">{section.HtmlContent}</div>");
            sb.AppendLine("    </section>");
        }

        sb.AppendLine("  </div>");
        sb.AppendLine("  <script src=\"assets/vendor/mermaid.min.js\"></script>");
        sb.AppendLine("  <script src=\"assets/vendor/highlight.min.js\"></script>");
        sb.AppendLine("  <script>");
        sb.AppendLine("""
            document.addEventListener('DOMContentLoaded', async () => {
              try {
                if (window.hljs) {
                  document.querySelectorAll('pre code').forEach((el) => hljs.highlightElement(el));
                }
                if (window.mermaid) {
                  mermaid.initialize({ startOnLoad: false, theme: 'neutral', securityLevel: 'loose' });
                  const nodes = document.querySelectorAll('.mermaid, pre.mermaid');
                  if (nodes.length > 0) {
                    await mermaid.run({ nodes });
                  }
                }
                await new Promise((r) => setTimeout(r, 300));
              } catch (err) {
                console.error('MDWeb print preparation failed:', err);
              } finally {
                window.__mdwebPrintReady = true;
              }
            });
            """);
        sb.AppendLine("  </script>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");

        return sb.ToString();
    }

    private static string Encode(string text) => WebUtility.HtmlEncode(text);
}
