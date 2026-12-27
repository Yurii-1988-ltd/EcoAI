

namespace EcoAI.Knowledge.Application.Features.RegulatoryData;

/// <summary>
/// Represents a quantitative sampling point requirement
/// for critical levels and ozone long-term objectives.
/// </summary>
public sealed record ExtractedCriticalLevelSamplingPointRequirement(
    string RequirementType,
    string? PollutantGroup,
    decimal? AreaPerSamplingPointKm2,
    string? ApplicabilityCondition,
    string? AssessmentCondition,
    string? SpecialCondition,
    string SourceDocument,
    string Annex,
    string Section,
    string Point);
