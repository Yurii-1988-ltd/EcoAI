namespace EcoAI.Knowledge.Application.Features.RegulatoryData;

/// <summary>
/// Represents a quantitative requirement for the minimum number
/// of sampling points used to assess average exposure reduction obligations.
/// </summary>
public sealed record ExtractedAverageExposureSamplingPointRequirement(
    string Pollutant,
    string RequirementType,
    int MinimumSamplingPoints,
    string? PopulationUnit,
    string? ApplicabilityCondition,
    bool CanCoincideWithSectionA,
    string SourceDocument,
    string Annex,
    string Section,
    string Point);