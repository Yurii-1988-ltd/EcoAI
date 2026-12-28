

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetSamplingPointRequirements;



/// <summary>
/// Represents a quantitative sampling point requirement returned by the knowledge API.
/// </summary>
public sealed record SamplingPointRequirementDto(
    Guid Id,
    Guid DocumentId,
    string MeasurementType,
    string PollutantGroup,
    string PopulationRange,
    int? MinimumPopulationThousands,
    int? MaximumPopulationThousands,
    int? MinimumSamplingPoints,
    int? ReductionPercentage,
    string? AdditionalSamplingPointRule,
    string SourceDocument,
    string Annex,
    string Section,
    string Point,
    string Table,
    string? AdditionalCondition,
    DateTime ExtractedAtUtc,
    string ExtractionVersion);