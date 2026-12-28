namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetUltrafineParticleSamplingPoints;

/// <summary>
/// Represents an ultrafine particle sampling point requirement.
/// </summary>
public sealed record UltrafineParticleSamplingPointRequirementDto(
    Guid Id,
    Guid DocumentId,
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
    string? Point,
    DateTime ExtractedAtUtc,
    string ExtractionVersion);