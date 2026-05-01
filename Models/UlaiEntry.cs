namespace ULAI.Models;

public enum ConceptType { greeting, @object, action, state, relation, command, emotion, logic, system, unknown }
public enum EntryStatus { draft, proposal, accepted, deprecated, rejected }

public class UlaiEntry
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Symbol { get; set; } = string.Empty;
    public string BaseConcept { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public List<string> SpanishEquivalents { get; set; } = new();
    public List<string> EnglishEquivalents { get; set; } = new();
    public ConceptType ConceptType { get; set; } = ConceptType.unknown;
    public EntryStatus Status { get; set; } = EntryStatus.draft;
    public int Version { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? AcceptedAt { get; set; }
    public string? ReplacesId { get; set; }
    public string? ReplacedById { get; set; }
    public List<string> UsageExamples { get; set; } = new();
    public string Notes { get; set; } = string.Empty;
    public UlaiMetrics Metrics { get; set; } = new();

    // ULAI v2 extension hooks
    public string? AudioTokenPath { get; set; }
    public string? SpectrogramRef { get; set; }
    public int? AudioBytesCost { get; set; }
    public int? AudioMsCost { get; set; }
}
