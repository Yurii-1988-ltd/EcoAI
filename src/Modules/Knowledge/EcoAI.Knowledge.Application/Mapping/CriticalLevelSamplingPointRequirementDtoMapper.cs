using EcoAI.Knowledge.Application.Features.RegulatoryData.GetCriticalLevelSamplingPoints;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.Pagination;

namespace EcoAI.Knowledge.Application.Mapping;

/// <summary>
/// Provides mapping methods for critical level sampling point requirement DTOs.
/// </summary>
public static class CriticalLevelSamplingPointRequirementDtoMapper
{
    /// <summary>
    /// Maps an entity to its DTO representation.
    /// </summary>
    public static CriticalLevelSamplingPointRequirementDto ToDto(
        this CriticalLevelSamplingPointRequirement requirement)
    {
        return new CriticalLevelSamplingPointRequirementDto(
            requirement.Id,
            requirement.DocumentId,
            requirement.RequirementType,
            requirement.PollutantGroup,
            requirement.AreaPerSamplingPointKm2,
            requirement.ApplicabilityCondition,
            requirement.AssessmentCondition,
            requirement.SpecialCondition,
            requirement.SourceDocument,
            requirement.Annex,
            requirement.Section,
            requirement.Point,
            requirement.ExtractedAtUtc,
            requirement.ExtractionVersion);
    }

    /// <summary>
    /// Maps a collection of entities to DTOs.
    /// </summary>
    public static IReadOnlyList<CriticalLevelSamplingPointRequirementDto> ToDto(
        this IEnumerable<CriticalLevelSamplingPointRequirement> requirements)
    {
        return requirements.Select(requirement => requirement.ToDto()).ToArray();
    }

    /// <summary>
    /// Maps a paginated result of entities to a paginated result of DTOs.
    /// </summary>
    public static PagedResult<CriticalLevelSamplingPointRequirementDto> ToDto(
        this PagedResult<CriticalLevelSamplingPointRequirement> result)
    {
        return new PagedResult<CriticalLevelSamplingPointRequirementDto>
        {
            Items = result.Items.ToDto(),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }
}