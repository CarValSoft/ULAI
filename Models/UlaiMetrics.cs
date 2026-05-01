namespace ULAI.Models;

public class UlaiMetrics
{
    public double CharacterCost { get; set; }
    public double ByteCost { get; set; }
    public double EstimatedTokenCost { get; set; }
    public double AmbiguityScore { get; set; }
    public double CollisionRisk { get; set; }
    public double SimplicityScore { get; set; }
    public double TotalScore { get; set; }
}
