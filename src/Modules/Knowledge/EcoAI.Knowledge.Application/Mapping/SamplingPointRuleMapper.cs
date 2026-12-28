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
    /// <returns>A result containing the mapped entities or an error.</returns>
    public static Result<IReadOnlyCollection<SamplingPointRule>> Map(
        IEnumerable<ExtractedSamplingPointRule> rules,
        Guid documentId,
        DateTime extractedAtUtc)
    {
        var entities = new List<SamplingPointRule>();

        foreach (var rule in rules)
        {
            var result = SamplingPointRule.Create(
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
                extractionVersion: ExtractionVersion);

            if (result.IsFailure)
            {
                return Result.Failure<IReadOnlyCollection<SamplingPointRule>>(
                    result.Error);
            }

            entities.Add(result.Value);
        }

        return Result.Success<IReadOnlyCollection<SamplingPointRule>>(entities);
    }
}