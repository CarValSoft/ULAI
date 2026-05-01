using ULAI.Models;

namespace ULAI.Services;

public class SymbolGenerator
{
    private const string Chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    public string GenerateNext(IEnumerable<UlaiEntry> entries)
    {
        var used = entries.Where(e => e.Status is EntryStatus.accepted or EntryStatus.proposal).Select(e => e.Symbol).ToHashSet();
        foreach (var c in Chars) if (!used.Contains(c.ToString())) return c.ToString();
        for (int len = 2; len <= 3; len++)
        {
            foreach (var candidate in GenerateCombinations(len))
                if (!used.Contains(candidate)) return candidate;
        }
        throw new InvalidOperationException("No symbols available");
    }

    private static IEnumerable<string> GenerateCombinations(int len)
    {
        var indexes = new int[len];
        while (true)
        {
            var chars = indexes.Select(i => Chars[i]).ToArray();
            yield return new string(chars);
            var pos = len - 1;
            while (pos >= 0)
            {
                indexes[pos]++;
                if (indexes[pos] < Chars.Length) break;
                indexes[pos] = 0;
                pos--;
            }
            if (pos < 0) yield break;
        }
    }
}
