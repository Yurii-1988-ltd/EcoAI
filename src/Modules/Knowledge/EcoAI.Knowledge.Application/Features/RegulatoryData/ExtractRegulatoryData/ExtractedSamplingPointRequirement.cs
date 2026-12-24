

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;

public sealed record ExtractedSamplingPointRequirement(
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
    string? AdditionalCondition = null);