namespace ULAI.Models;

public class LedgerEvent
{
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string Action { get; set; } = string.Empty;
    public string EntryId { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string? UserNote { get; set; }
}
