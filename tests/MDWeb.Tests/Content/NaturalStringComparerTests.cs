using MDWeb.Infrastructure.Content;

namespace MDWeb.Tests.Content;

public class NaturalStringComparerTests
{
  private readonly NaturalStringComparer _comparer = NaturalStringComparer.OrdinalIgnoreCase;

    [Theory]
    [InlineData("part1-welcome", "part2-setup", -1)]
    [InlineData("part2-setup", "part10-tetris-logic", -1)]
    [InlineData("part9-tetris-foundations", "part10-tetris-logic", -1)]
    [InlineData("part10-tetris-logic", "part11-classes", -1)]
    [InlineData("01-intro", "02-setup", -1)]
    [InlineData("chapter2", "chapter10", -1)]
    public void Compare_SortsNumericSegmentsNaturally(string left, string right, int expectedSign)
    {
        var result = Math.Sign(_comparer.Compare(left, right));
        Assert.Equal(expectedSign, result);
    }

    [Fact]
    public void Compare_SortsTutorialPartsInOrder()
    {
        var names = new[]
        {
            "part12-finale",
            "part1-welcome",
            "part10-tetris-logic",
            "part2-setup",
            "part11-classes",
            "index",
        };

        var sorted = names.OrderBy(n => n, _comparer).ToArray();

        Assert.Equal(
            new[] { "index", "part1-welcome", "part2-setup", "part10-tetris-logic", "part11-classes", "part12-finale" },
            sorted);
    }
}
