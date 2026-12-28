namespace EcoAI.Knowledge.Application.DTOs;

/// <summary>
/// Represents all regulatory data extracted from a knowledge document.
/// </summary>
public sealed record DocumentRegulatoryDataDto(
    Guid DocumentId,
    IReadOnlyList<RegulatoryStandardDto> RegulatoryStandards,
    IReadOnlyList<SamplingPointRequirementDto> SamplingPointRequirements,
    IReadOnlyList<SamplingPointRuleDto> SamplingPointRules,
    IReadOnlyList<AverageExposureSamplingPointRequirementDto> AverageExposureSamplingPoints,
    IReadOnlyList<CriticalLevelSamplingPointRequirementDto> CriticalLevelSamplingPoints,
    IReadOnlyList<UltrafineParticleSamplingPointRequirementDto> UltrafineParticleSamplingPoints);