namespace ULAI.Models;

public class AppSettings
{
    public string DataDirectory { get; set; } = "data";
    public string Language { get; set; } = "es";
    public bool AutoScoreOnSave { get; set; } = true;
}
