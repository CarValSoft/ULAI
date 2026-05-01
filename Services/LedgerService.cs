using System.Text.Json;
using ULAI.Models;

namespace ULAI.Services;

public class LedgerService
{
    private readonly string _filePath;
    public LedgerService(string dataDir) => _filePath = Path.Combine(dataDir, "ledger.jsonl");

    public void EnsureFile() { if (!File.Exists(_filePath)) File.WriteAllText(_filePath, string.Empty); }

    public void Append(LedgerEvent evt)
    {
        var line = JsonSerializer.Serialize(evt);
        File.AppendAllText(_filePath, line + Environment.NewLine);
    }
}
