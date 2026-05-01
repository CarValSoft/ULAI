using System.Text;
using ULAI.Models;

namespace ULAI.Services;

public class EconomyScorer
{
    public UlaiMetrics Score(UlaiEntry entry)
    {
        var symbol = entry.Symbol ?? string.Empty;
        var characterCost = symbol.Length;
        var byteCost = Encoding.UTF8.GetByteCount(symbol);
        var estimatedTokenCost = Math.Ceiling(characterCost / 3.0);
        var ambiguityScore = entry.BaseConcept.Contains(' ') ? 2 : 1;
        var collisionRisk = symbol.Length == 1 ? 5 : 2;
        var simplicityScore = Math.Max(1, 8 - symbol.Length);

        return new UlaiMetrics
        {
            CharacterCost = characterCost,
            ByteCost = byteCost,
            EstimatedTokenCost = estimatedTokenCost,
            AmbiguityScore = ambiguityScore,
            CollisionRisk = collisionRisk,
            SimplicityScore = simplicityScore,
            TotalScore = characterCost + byteCost + estimatedTokenCost + ambiguityScore + collisionRisk - simplicityScore
        };
    }
}
