using EcoAI.Knowledge.Application.Features.RegulatoryData.GetRegulatoryStandards;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.Pagination;
namespace EcoAI.Knowledge.Application.Mapping;


/// <summary>
/// Maps regulatory standards to their corresponding data transfer objects.
/// </summary>
public static class RegulatoryStandardDtoMapper
{
    /// <summary>
    /// Maps a regulatory standard to its DTO.
    /// </summary>
    public static RegulatoryStandardDto ToDto(this RegulatoryStandard standard)
    {
        return new RegulatoryStandardDto(
            standard.Id,
            standard.DocumentId,
            standard.Pollutant,
            standard.CasNumber,
            standard.StandardType,
            standard.AveragingPeriod,
            standard.Value,
            standard.Unit,
            standard.AllowedExceedances,
            standard.ComplianceDeadline,
            standard.SourceDocument,
            standard.Annex,
            standard.Section,
            standard.Table,
            standard.ProtectionObjective,
            standard.AveragingPeriodYears,
            standard.AdditionalCondition,
            standard.ExtractedAtUtc,
            standard.ExtractionVersion);
    }

    /// <summary>
    /// Maps a collection of regulatory standards to DTOs.
    /// </summary>
    public static IReadOnlyCollection<RegulatoryStandardDto> ToDto(
        this IReadOnlyCollection<RegulatoryStandard> standards)
    {
        return standards.Select(standard => standard.ToDto()).ToArray();
    }

    /// <summary>
    /// Maps a paginated collection of regulatory standards to a paginated DTO result.
    /// </summary>
    public static PagedResult<RegulatoryStandardDto> ToDto(
        this PagedResult<RegulatoryStandard> standards)
    {
        return new PagedResult<RegulatoryStandardDto>
        {
            Items = standards.Items.Select(standard => standard.ToDto()).ToList(),
            Page = standards.Page,
            PageSize = standards.PageSize,
            TotalCount = standards.TotalCount
        };
    }
}