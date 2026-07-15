using MDWeb.Infrastructure.Rendering;

namespace MDWeb.Tests.Rendering;

public class CodeBlockIndentFixerTests
{
    [Fact]
    public void FixCodeContent_RemovesSpuriousContinuationIndent()
    {
        const string input = """
            public interface IFileService
                        {
                            Task OpenAsync();
                        }
            """;

        var result = CodeBlockIndentFixer.FixCodeContent(input);

        Assert.Equal("""
            public interface IFileService
            {
                Task OpenAsync();
            }
            """.TrimEnd(), result);
    }

    [Fact]
    public void FixCodeContent_PreservesCorrectlyIndentedCode()
    {
        const string input = """
            public void M()
            {
                var x = 1;
            }
            """;

        var result = CodeBlockIndentFixer.FixCodeContent(input);

        Assert.Equal(input.TrimEnd(), result);
    }

    [Fact]
    public void Fix_RemovesSpuriousIndentFromHtmlCodeBlocks()
    {
        const string html = """
            <p>Text</p>
            <pre><code class="language-csharp">public class App
                        {
                            void Run() {}
                        }</code></pre>
            """;

        var result = CodeBlockIndentFixer.Fix(html);

        Assert.Contains("public class App\n{\n    void Run() {}", result);
        Assert.DoesNotContain("                        {", result);
    }
}
