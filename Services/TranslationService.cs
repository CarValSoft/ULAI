using ULAI.Models;

namespace ULAI.Services;

public class TranslationService
{
    public string HumanToUlai(string input, IEnumerable<UlaiEntry> entries)
    {
        var term = input.Trim();
        var entry = entries.FirstOrDefault(e => e.SpanishEquivalents.Any(s => s.Equals(term, StringComparison.OrdinalIgnoreCase))
                                             || e.EnglishEquivalents.Any(s => s.Equals(term, StringComparison.OrdinalIgnoreCase)));
        return entry?.Symbol ?? "(sin coincidencia)";
    }

    public string UlaiToHuman(string symbol, IEnumerable<UlaiEntry> entries)
    {
        var entry = entries.FirstOrDefault(e => e.Symbol == symbol.Trim());
        return entry is null ? "(símbolo desconocido)" : $"{entry.SpanishEquivalents.FirstOrDefault()} / {entry.EnglishEquivalents.FirstOrDefault()} / {entry.ConceptType}";
    }
}
