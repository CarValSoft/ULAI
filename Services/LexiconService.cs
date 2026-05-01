using System.Text.Json;
using ULAI.Models;

namespace ULAI.Services;

public class LexiconService
{
    private readonly string _lexiconPath;
    private readonly LedgerService _ledger;
    private readonly EconomyScorer _scorer;
    public LexiconService(string dataDir, LedgerService ledger, EconomyScorer scorer)
    {
        _lexiconPath = Path.Combine(dataDir, "lexicon.json");
        _ledger = ledger;
        _scorer = scorer;
    }

    public List<UlaiEntry> LoadOrSeed()
    {
        if (!File.Exists(_lexiconPath))
        {
            var seed = SeedData();
            Save(seed);
            return seed;
        }
        return JsonSerializer.Deserialize<List<UlaiEntry>>(File.ReadAllText(_lexiconPath)) ?? new();
    }

    public void Save(List<UlaiEntry> entries)
    {
        File.WriteAllText(_lexiconPath, JsonSerializer.Serialize(entries, new JsonSerializerOptions { WriteIndented = true }));
    }

    public UlaiEntry UpdateEntry(UlaiEntry existing, UlaiEntry updated, List<UlaiEntry> all)
    {
        if (existing.Status == EntryStatus.accepted && (existing.Symbol != updated.Symbol || existing.BaseConcept != updated.BaseConcept))
        {
            var successor = updated;
            successor.Id = Guid.NewGuid().ToString("N");
            successor.Status = EntryStatus.proposal;
            successor.ReplacesId = existing.Id;
            successor.Version = existing.Version + 1;
            successor.CreatedAt = DateTime.UtcNow;
            successor.Metrics = _scorer.Score(successor);
            existing.ReplacedById = successor.Id;
            all.Add(successor);
            _ledger.Append(new() { Action = "create_successor", EntryId = successor.Id, Symbol = successor.Symbol, OldValue = existing.Id, NewValue = successor.Id });
            return successor;
        }

        existing.Description = updated.Description;
        existing.Notes = updated.Notes;
        existing.SpanishEquivalents = updated.SpanishEquivalents;
        existing.EnglishEquivalents = updated.EnglishEquivalents;
        existing.UsageExamples = updated.UsageExamples;
        if (existing.Status is EntryStatus.draft or EntryStatus.proposal)
        {
            existing.Symbol = updated.Symbol;
            existing.BaseConcept = updated.BaseConcept;
        }
        existing.Metrics = _scorer.Score(existing);
        _ledger.Append(new() { Action = "update_draft", EntryId = existing.Id, Symbol = existing.Symbol });
        return existing;
    }

    private List<UlaiEntry> SeedData() => new()
    {
        NewSeed("g", "Hola", "Hello", ConceptType.greeting),
        NewSeed("y", "Sí", "Yes", ConceptType.logic),
        NewSeed("n", "No", "No", ConceptType.logic),
        NewSeed("x", "Ejecutar", "Execute", ConceptType.command),
        NewSeed("e", "Error", "Error", ConceptType.system)
    };

    private UlaiEntry NewSeed(string symbol, string es, string en, ConceptType type)
    {
        var e = new UlaiEntry
        {
            Symbol = symbol,
            BaseConcept = es,
            SpanishEquivalents = new() { es },
            EnglishEquivalents = new() { en },
            ConceptType = type,
            Status = EntryStatus.accepted,
            AcceptedAt = DateTime.UtcNow
        };
        e.Metrics = _scorer.Score(e);
        return e;
    }
}
