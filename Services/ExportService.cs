using System.Text;
using System.Text.Json;
using ULAI.Models;

namespace ULAI.Services;

public class ExportService
{
    public void ExportJson(string path, List<UlaiEntry> entries) => File.WriteAllText(path, JsonSerializer.Serialize(entries, new JsonSerializerOptions { WriteIndented = true }));

    public void ExportMarkdown(string path, List<UlaiEntry> entries)
    {
        var sb = new StringBuilder();
        sb.AppendLine("| Símbolo | Concepto | Español | Inglés | Estado | Versión | Score |");
        sb.AppendLine("|---|---|---|---|---|---:|---:|");
        foreach (var e in entries)
        {
            sb.AppendLine($"| {e.Symbol} | {e.BaseConcept} | {string.Join(",", e.SpanishEquivalents)} | {string.Join(",", e.EnglishEquivalents)} | {e.Status} | {e.Version} | {e.Metrics.TotalScore:F2} |");
        }
        File.WriteAllText(path, sb.ToString());
    }
}
