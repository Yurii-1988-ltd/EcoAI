
namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetAverageExposureSamplingPoints;

/// <summary>
/// Represents an average exposure sampling point requirement returned by the API.
/// </summary>
public sealed record AverageExposureSamplingPointRequirementDto(
    Guid Id,
    Guid DocumentId,
    string Pollutant,
    string RequirementType,
    int MinimumSamplingPoints,
    string? PopulationUnit,
    string? ApplicabilityCondition,
    bool CanCoincideWithSectionA,
    string SourceDocument,
    string Annex,
    string Section,
    string Point,
    DateTime ExtractedAtUtc,
    string ExtractionVersion);
