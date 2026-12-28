namespace EcoAI.Admin.Contracts;

public record DocumentRegulatoryDataDto(
    Guid DocumentId,
    IReadOnlyList<RegulatoryStandardDto> RegulatoryStandards,
    IReadOnlyList<SamplingPointRequirementDto> SamplingPointRequirements,
    IReadOnlyList<SamplingPointRuleDto> SamplingPointRules,
    IReadOnlyList<AverageExposureSamplingPointRequirementDto> AverageExposureSamplingPoints,
    IReadOnlyList<CriticalLevelSamplingPointRequirementDto> CriticalLevelSamplingPoints,
    IReadOnlyList<UltrafineParticleSamplingPointRequirementDto> UltrafineParticleSamplingPoints
);

public record SamplingPointRequirementDto(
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

public record SamplingPointRuleDto(
    Guid Id,
    Guid DocumentId,
    string RuleType,
    string Description,
    string? PollutantGroup,
    string? LocationType,
    string SourceDocument,
    string Annex,
    string Section,
    string Point,
    string? AdditionalCondition,
    DateTime ExtractedAtUtc,
    string ExtractionVersion);

public record AverageExposureSamplingPointRequirementDto(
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

public record CriticalLevelSamplingPointRequirementDto(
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

public record UltrafineParticleSamplingPointRequirementDto(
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