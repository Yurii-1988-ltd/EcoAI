using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractSamplingPointRules;
using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Application.Mapping;

/// <summary>
/// Maps extracted sampling point rules to domain entities.
/// </summary>
internal static class SamplingPointRuleMapper
{
    private const string ExtractionVersion = "1.0";

    /// <summary>
    /// Maps extracted sampling point rules to domain entities.
    /// </summary>
    /// <param name="rules">The extracted rules.</param>
    /// <param name="documentId">The source document identifier.</param>
    /// <param name="extractedAtUtc">The UTC extraction timestamp.</param>
    /// <returns>A collection of sampling point rule entities.</returns>
    public static IReadOnlyCollection<SamplingPointRule> Map(
        IEnumerable<ExtractedSamplingPointRule> rules,
        Guid documentId,
        DateTime extractedAtUtc)
    {
        return rules
            .Select(rule => SamplingPointRule.Create(
                documentId: documentId,
                ruleType: rule.RuleType,
                description: rule.Description,
                pollutantGroup: rule.PollutantGroup,
                locationType: rule.LocationType,
                sourceDocument: rule.SourceDocument,
                annex: rule.Annex,
                section: rule.Section,
                point: rule.Point,
                additionalCondition: rule.AdditionalCondition,
                extractedAtUtc: extractedAtUtc,
                extractionVersion: ExtractionVersion))
            .ToList();
    }
}