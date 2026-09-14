namespace MDWeb.Desktop.Models;

public sealed class BundledTheme
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string DirectoryPath { get; init; }

    public override string ToString() => Name;
}
