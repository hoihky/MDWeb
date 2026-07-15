namespace MDWeb.Infrastructure.Rendering;

/// <summary>
/// Inline style presets for WeChat Official Account articles.
/// WeChat strips external CSS and class-based rules — only inline <c>style</c> attributes survive.
/// </summary>
internal static class WeChatStylePresets
{
    public const string H1 = "margin: 32px 0 16px; font-size: 22px; font-weight: bold; color: #1a1a1a; line-height: 1.4;";
    public const string H2 = "margin: 28px 0 14px; font-size: 20px; font-weight: bold; color: #1a1a1a; line-height: 1.4;";
    public const string H3 = "margin: 24px 0 12px; font-size: 18px; font-weight: bold; color: #333333; line-height: 1.4;";
    public const string H4 = "margin: 20px 0 10px; font-size: 16px; font-weight: bold; color: #333333; line-height: 1.4;";
    public const string H5 = "margin: 16px 0 8px; font-size: 15px; font-weight: bold; color: #333333; line-height: 1.4;";
    public const string H6 = "margin: 14px 0 7px; font-size: 14px; font-weight: bold; color: #333333; line-height: 1.4;";
    public const string Paragraph = "margin: 16px 0; font-size: 16px; color: #3f3f3f; line-height: 1.75; letter-spacing: 0.5px; text-align: justify;";
    public const string Link = "color: #576b95; text-decoration: none; border-bottom: 1px solid #576b95;";
    public const string Strong = "font-weight: bold; color: #1a1a1a;";
    public const string Emphasis = "font-style: italic; color: #3f3f3f;";
    public const string Blockquote = "margin: 16px 0; padding: 12px 16px; border-left: 4px solid #6366f1; background-color: #f8f9fa; color: #555555; font-size: 15px; line-height: 1.7;";
    public const string UnorderedList = "margin: 16px 0; padding-left: 24px; color: #3f3f3f; font-size: 16px; line-height: 1.75;";
    public const string OrderedList = "margin: 16px 0; padding-left: 24px; color: #3f3f3f; font-size: 16px; line-height: 1.75;";
    public const string ListItem = "margin: 8px 0; line-height: 1.75;";
    public const string Image = "display: block; max-width: 100%; height: auto; margin: 16px auto; border-radius: 4px;";
    public const string Table = "width: 100%; margin: 16px 0; border-collapse: collapse; font-size: 14px; line-height: 1.6;";
    public const string TableHeaderCell = "padding: 10px 12px; border: 1px solid #e5e7eb; background-color: #f3f4f6; font-weight: bold; color: #1a1a1a; text-align: left;";
    public const string TableCell = "padding: 10px 12px; border: 1px solid #e5e7eb; color: #3f3f3f;";
    public const string HorizontalRule = "border: none; border-top: 1px solid #e5e7eb; margin: 24px 0;";
    public const string InlineCode = "padding: 2px 6px; background-color: #f3f4f6; color: #e11d48; font-size: 14px; border-radius: 3px;";
    public const string CodeBlock = "display: block; margin: 16px 0; padding: 16px; background-color: #282c34; color: #abb2bf; font-size: 13px; line-height: 1.6; border-radius: 6px; overflow-x: auto; white-space: pre-wrap; word-break: break-all;";
    public const string DiagramPlaceholder = "margin: 16px 0; padding: 16px; background-color: #fff7ed; border: 1px dashed #f97316; color: #9a3412; font-size: 14px; line-height: 1.6; border-radius: 6px;";
}
