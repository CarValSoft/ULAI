using ULAI.Models;

namespace ULAI.Services;

public class ValidationService
{
    public List<string> ValidateLexicon(List<UlaiEntry> entries)
    {
        var r = new List<string>();
        if (entries.Count == 0) r.Add("Lexicon vacío");
        if (entries.Any(e => string.IsNullOrWhiteSpace(e.BaseConcept))) r.Add("Hay conceptos vacíos");
        var dup = entries.Where(e => e.Status is EntryStatus.accepted or EntryStatus.proposal).GroupBy(e => e.Symbol).Where(g => g.Count() > 1).Select(g => g.Key);
        r.AddRange(dup.Select(d => $"Símbolo duplicado: {d}"));
        return r;
    }
}
