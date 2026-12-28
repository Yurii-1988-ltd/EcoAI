using EcoAI.Knowledge.Application.Features.RegulatoryData.GetUltrafineParticleSamplingPoints;


namespace EcoAI.Knowledge.Application.Mapping;

/// <summary>
/// Maps ultrafine particle sampling point requirements to DTOs.
/// </summary>
public static class UltrafineParticleSamplingPointRequirementDtoMapper
{
    /// <summary>
    /// Maps an entity to a DTO.
    /// </summary>
    public static UltrafineParticleSamplingPointRequirementDto ToDto(
        this UltrafineParticleSamplingPointRequirement entity)
        => new(
            entity.Id,
            entity.DocumentId,
            entity.RequirementType,
            entity.Pollutant,
            entity.MinimumSamplingPoints,
            entity.PopulationPerSamplingPoint,
            entity.MinimumPopulationThreshold,
            entity.CanCoincideWithParticulateMatterOrNitrogenDioxide,
            entity.LocationCondition,
            entity.ExclusionCondition,
            entity.MeasurementCondition,
            entity.SitingCondition,
            entity.SourceDocument,
            entity.Annex,
            entity.Section,
            entity.Point,
            entity.ExtractedAtUtc,
            entity.ExtractionVersion);

    /// <summary>
    /// Maps a collection of entities to DTOs.
    /// </summary>
    public static IReadOnlyList<UltrafineParticleSamplingPointRequirementDto> ToDto(
        this IEnumerable<UltrafineParticleSamplingPointRequirement> entities)
        => entities.Select(x => x.ToDto()).ToArray();

    /// <summary>
    /// Maps a paged result of entities to a paged result of DTOs.
    /// </summary>
    public static PagedResult<UltrafineParticleSamplingPointRequirementDto> ToDto(
        this PagedResult<UltrafineParticleSamplingPointRequirement> result)
        => new()
        {
            Items = result.Items.ToDto(),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
}