namespace MDWeb.Infrastructure.Content;

/// <summary>
/// Compares strings with numeric segments ordered numerically (e.g. part2 before part10).
/// </summary>
public sealed class NaturalStringComparer : IComparer<string?>
{
    public static NaturalStringComparer OrdinalIgnoreCase { get; } = new(ignoreCase: true);

    private readonly bool _ignoreCase;

    public NaturalStringComparer(bool ignoreCase = true) => _ignoreCase = ignoreCase;

    public int Compare(string? x, string? y)
    {
        if (ReferenceEquals(x, y)) return 0;
        if (x is null) return -1;
        if (y is null) return 1;

        var i = 0;
        var j = 0;

        while (i < x.Length && j < y.Length)
        {
            var cx = x[i];
            var cy = y[j];

            if (char.IsDigit(cx) && char.IsDigit(cy))
            {
                var numCompare = CompareNumberRuns(x, ref i, y, ref j);
                if (numCompare != 0) return numCompare;
                continue;
            }

            if (_ignoreCase)
            {
                cx = char.ToLowerInvariant(cx);
                cy = char.ToLowerInvariant(cy);
            }

            if (cx != cy) return cx.CompareTo(cy);
            i++;
            j++;
        }

        return x.Length.CompareTo(y.Length);
    }

    private static int CompareNumberRuns(string x, ref int i, string y, ref int j)
    {
        var startI = i;
        var startJ = j;

        while (i < x.Length && char.IsDigit(x[i])) i++;
        while (j < y.Length && char.IsDigit(y[j])) j++;

        var runX = x.AsSpan(startI, i - startI);
        var runY = y.AsSpan(startJ, j - startJ);

        if (runX.Length != runY.Length)
        {
            return runX.Length.CompareTo(runY.Length);
        }

        return runX.SequenceCompareTo(runY);
    }
}
