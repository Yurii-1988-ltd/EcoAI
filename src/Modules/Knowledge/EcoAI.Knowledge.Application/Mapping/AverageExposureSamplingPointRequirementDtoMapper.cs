

using EcoAI.Knowledge.Application.Features.RegulatoryData.GetAverageExposureSamplingPoints;


namespace EcoAI.Knowledge.Application.Mapping;

/// <summary>
/// Provides mapping methods for average exposure sampling point requirement DTOs.
/// </summary>
public static class AverageExposureSamplingPointRequirementDtoMapper
{
    /// <summary>
    /// Maps an entity to its DTO representation.
    /// </summary>
    public static AverageExposureSamplingPointRequirementDto ToDto(
        this AverageExposureSamplingPointRequirement requirement)
    {
        return new AverageExposureSamplingPointRequirementDto(
            requirement.Id,
            requirement.DocumentId,
            requirement.Pollutant,
            requirement.RequirementType,
            requirement.MinimumSamplingPoints,
            requirement.PopulationUnit,
            requirement.ApplicabilityCondition,
            requirement.CanCoincideWithSectionA,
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
    /// <summary>
    /// Maps a collection of entities to DTOs.
    /// </summary>
    public static IReadOnlyList<AverageExposureSamplingPointRequirementDto> ToDto(
        this IEnumerable<AverageExposureSamplingPointRequirement> requirements)
    {
        return requirements.Select(requirement => requirement.ToDto()).ToArray();
    }

    /// <summary>
    /// Maps a paginated result of entities to a paginated result of DTOs.
    /// </summary>
    public static PagedResult<AverageExposureSamplingPointRequirementDto> ToDto(
        this PagedResult<AverageExposureSamplingPointRequirement> result)
    {
        return new PagedResult<AverageExposureSamplingPointRequirementDto>
        {
            Items = result.Items.ToDto(),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }
}