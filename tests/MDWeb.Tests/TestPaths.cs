namespace MDWeb.Tests;

internal static class TestPaths
{
    public static string WeChatTheme
    {
        get
        {
            var fromOutput = Path.Combine(AppContext.BaseDirectory, "themes", "wechat");
            if (Directory.Exists(fromOutput))
            {
                return fromOutput;
            }

            var repoRoot = FindRepositoryRoot();
            return Path.Combine(repoRoot, "themes", "wechat");
        }
    }

    public static string DefaultTheme
    {
        get
        {
            var fromOutput = Path.Combine(AppContext.BaseDirectory, "themes", "default");
            if (Directory.Exists(fromOutput))
            {
                return fromOutput;
            }

            var repoRoot = FindRepositoryRoot();
            return Path.Combine(repoRoot, "themes", "default");
        }
    }

    public static string CreateTempDirectory(string prefix = "mdweb-test")
    {
        var path = Path.Combine(Path.GetTempPath(), $"{prefix}-{Guid.NewGuid():N}");
        Directory.CreateDirectory(path);
        return path;
    }

    private static string FindRepositoryRoot()
    {
        foreach (var start in new[] { AppContext.BaseDirectory, Directory.GetCurrentDirectory() })
        {
            var dir = start;
            while (dir is not null)
            {
                if (File.Exists(Path.Combine(dir, "MDWeb.sln")))
                {
                    return dir;
                }

                dir = Directory.GetParent(dir)?.FullName;
            }
        }

        throw new InvalidOperationException("Could not locate repository root (MDWeb.sln).");
    }
}
