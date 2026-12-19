

namespace EcoAI.Knowledge.Domain.Services.Classification;

public sealed record EnvironmentalKeyword(
    string Value,
    EnvironmentalCategory Category,
    bool IsBroad = false);
