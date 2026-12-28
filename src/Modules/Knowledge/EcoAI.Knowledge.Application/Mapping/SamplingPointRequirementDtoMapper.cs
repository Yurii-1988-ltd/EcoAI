

using EcoAI.Knowledge.Application.Features.RegulatoryData.GetSamplingPointRequirements;

namespace EcoAI.Knowledge.Application.Mapping;

/// <summary>
/// Maps sampling point requirements to their corresponding data transfer objects.
/// </summary>
public static class SamplingPointRequirementDtoMapper
{
    /// <summary>
    /// Maps a sampling point requirement to its DTO.
    /// </summary>
    public static SamplingPointRequirementDto ToDto(
        this SamplingPointRequirement requirement)
    {
        return new SamplingPointRequirementDto(
            requirement.Id,
            requirement.DocumentId,
            requirement.MeasurementType,
            requirement.PollutantGroup,
            requirement.PopulationRange,
            requirement.MinimumPopulationThousands,
            requirement.MaximumPopulationThousands,
            requirement.MinimumSamplingPoints,
            requirement.ReductionPercentage,
            requirement.AdditionalSamplingPointRule,
            requirement.SourceDocument,
            requirement.Annex,
            requirement.Section,
            requirement.Point,
            requirement.Table,
            requirement.AdditionalCondition,
            requirement.ExtractedAtUtc,
            requirement.ExtractionVersion);
    }

    /// <summary>
    /// Maps a collection of sampling point requirements to DTOs.
    /// </summary>
    public static IReadOnlyCollection<SamplingPointRequirementDto> ToDto(
        this IReadOnlyCollection<SamplingPointRequirement> requirements)
    {
        return requirements
            .Select(requirement => requirement.ToDto())
            .ToArray();
    }

    /// <summary>
    /// Maps a paginated collection of sampling point requirements to a paginated DTO result.
    /// </summary>
    public static PagedResult<SamplingPointRequirementDto> ToDto(
        this PagedResult<SamplingPointRequirement> requirements)
    {
        return new PagedResult<SamplingPointRequirementDto>
        {
            Items = requirements.Items
                .Select(requirement => requirement.ToDto())
                .ToList(),
            Page = requirements.Page,
            PageSize = requirements.PageSize,
            TotalCount = requirements.TotalCount
        };
    }
}
