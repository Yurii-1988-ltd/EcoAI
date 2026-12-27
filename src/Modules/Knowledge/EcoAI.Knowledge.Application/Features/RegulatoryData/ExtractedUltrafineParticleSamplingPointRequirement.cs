
namespace EcoAI.Knowledge.Application.Features.RegulatoryData;

/// <summary>
/// Represents sampling point requirements for ultrafine particles (UFP)
/// under Annex III, Section D and Annex VII, Section 4
/// of Directive (EU) 2024/2881.
/// </summary>
public sealed record ExtractedUltrafineParticleSamplingPointRequirement(
    string RequirementType,
    string Pollutant,
    int MinimumSamplingPoints,
    int PopulationPerSamplingPoint,
    int MinimumPopulationThreshold,
    bool CanCoincideWithParticulateMatterOrNitrogenDioxide,
    string LocationCondition,
    string? ExclusionCondition,
    string MeasurementCondition,
    string SitingCondition,
    string SourceDocument,
    string Annex,
    string Section,
    string? Point);
