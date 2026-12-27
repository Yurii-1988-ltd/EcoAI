using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;

namespace EcoAI.Knowledge.Application.Mapping;

/// <summary>
/// Maps extracted sampling point requirements to domain entities.
/// </summary>
internal static class SamplingPointRequirementMapper
{
    private const string ExtractionVersion = "1.0";

    /// <summary>
    /// Maps extracted sampling point requirements to domain entities.
    /// </summary>
    /// <param name="requirements">The extracted requirements.</param>
    /// <param name="documentId">The source document identifier.</param>
    /// <param name="extractedAtUtc">The UTC extraction timestamp.</param>
    /// <returns>A collection of sampling point requirement entities.</returns>
    public static IReadOnlyCollection<SamplingPointRequirement> Map(
        IEnumerable<ExtractedSamplingPointRequirement> requirements,
        Guid documentId,
        DateTime extractedAtUtc)
    {
        return requirements
            .Select(requirement => SamplingPointRequirement.Create(
                documentId: documentId,
                measurementType: requirement.MeasurementType,
                pollutantGroup: requirement.PollutantGroup,
                populationRange: requirement.PopulationRange,
                minimumPopulationThousands: requirement.MinimumPopulationThousands,
                maximumPopulationThousands: requirement.MaximumPopulationThousands,
                minimumSamplingPoints: requirement.MinimumSamplingPoints,
                reductionPercentage: requirement.ReductionPercentage,
                additionalSamplingPointRule: requirement.AdditionalSamplingPointRule,
                sourceDocument: requirement.SourceDocument,
                annex: requirement.Annex,
                section: requirement.Section,
                point: requirement.Point,
                table: requirement.Table,
                additionalCondition: requirement.AdditionalCondition,
                extractedAtUtc: extractedAtUtc,
                extractionVersion: ExtractionVersion))
            .ToList();
    }
}