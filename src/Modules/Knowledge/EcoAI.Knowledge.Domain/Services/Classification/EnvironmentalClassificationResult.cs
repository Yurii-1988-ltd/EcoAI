
namespace EcoAI.Knowledge.Domain.Services.Classification;

public sealed record EnvironmentalClassificationResult(
    bool IsEnvironmental,
    IReadOnlyCollection<EnvironmentalCategory> Categories,
    IReadOnlyCollection<string> MatchedKeywords);
