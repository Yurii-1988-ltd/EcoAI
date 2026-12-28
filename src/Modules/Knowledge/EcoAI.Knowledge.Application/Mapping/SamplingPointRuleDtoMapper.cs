

using EcoAI.Knowledge.Application.Features.RegulatoryData.GetSamplingPointRules;

namespace EcoAI.Knowledge.Application.Mapping;
// <summary>
/// Maps sampling point rules to DTOs.
/// </summary>
public static class SamplingPointRuleDtoMapper
{
    /// <summary>
    /// Maps a sampling point rule to its DTO representation.
    /// </summary>
    public static SamplingPointRuleDto ToDto(
        this SamplingPointRule rule)
    {
        return new SamplingPointRuleDto(
            rule.Id,
            rule.DocumentId,
            rule.RuleType,
            rule.Description,
            rule.PollutantGroup,
            rule.LocationType,
            rule.SourceDocument,
            rule.Annex,
            rule.Section,
            rule.Point,
            rule.AdditionalCondition,
            rule.ExtractedAtUtc,
            rule.ExtractionVersion);
    }

    /// <summary>
    /// Maps a collection of sampling point rules to DTOs.
    /// </summary>
    public static IReadOnlyCollection<SamplingPointRuleDto> ToDto(
        this IReadOnlyCollection<SamplingPointRule> rules)
    {
        return rules.Select(ToDto).ToList();
    }

    /// <summary>
    /// Maps a paginated collection of sampling point rules to DTOs.
    /// </summary>
    public static PagedResult<SamplingPointRuleDto> ToDto(
        this PagedResult<SamplingPointRule> result)
    {
        return new PagedResult<SamplingPointRuleDto>
        {
            Items = result.Items.ToDto().ToList(),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
    }
}
