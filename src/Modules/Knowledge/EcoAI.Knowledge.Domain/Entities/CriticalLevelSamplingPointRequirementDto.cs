namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetCriticalLevelSamplingPoints;

/// <summary>
/// Represents a critical level sampling point requirement returned by the API.
/// </summary>
public sealed record CriticalLevelSamplingPointRequirementDto(
    Guid Id,
    Guid DocumentId,
    string RequirementType,
    string? PollutantGroup,
    decimal? AreaPerSamplingPointKm2,
    string? ApplicabilityCondition,
    string? AssessmentCondition,
    string? SpecialCondition,
    string SourceDocument,
    string Annex,
    string Section,
    string Point,
    DateTime ExtractedAtUtc,
    string ExtractionVersion);