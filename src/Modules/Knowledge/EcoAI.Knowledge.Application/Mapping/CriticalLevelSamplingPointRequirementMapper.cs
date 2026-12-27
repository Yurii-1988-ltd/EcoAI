

namespace EcoAI.Knowledge.Application.Mapping;

/// <summary>
/// Maps extracted critical level sampling point requirements to domain entities.
/// </summary>
internal static class CriticalLevelSamplingPointRequirementMapper
{
    private const string ExtractionVersion = "1.0";

    /// <summary>
    /// Maps extracted requirements to domain entities.
    /// </summary>
    /// <param name="requirements">The extracted requirements.</param>
    /// <param name="documentId">The source knowledge document identifier.</param>
    /// <param name="extractedAtUtc">The UTC extraction timestamp.</param>
    /// <returns>A collection of critical level sampling point requirement entities.</returns>
    public static IReadOnlyCollection<CriticalLevelSamplingPointRequirement> Map(
        IEnumerable<ExtractedCriticalLevelSamplingPointRequirement> requirements,
        Guid documentId,
        DateTime extractedAtUtc)
    {
        return requirements
            .Select(requirement => CriticalLevelSamplingPointRequirement.Create(
                documentId: documentId,
                requirementType: requirement.RequirementType,
                pollutantGroup: requirement.PollutantGroup,
                areaPerSamplingPointKm2: requirement.AreaPerSamplingPointKm2,
                applicabilityCondition: requirement.ApplicabilityCondition,
                assessmentCondition: requirement.AssessmentCondition,
                specialCondition: requirement.SpecialCondition,
                sourceDocument: requirement.SourceDocument,
                annex: requirement.Annex,
                section: requirement.Section,
                point: requirement.Point,
                extractedAtUtc: extractedAtUtc,
                extractionVersion: ExtractionVersion))
            .ToList();
    }
}