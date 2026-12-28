namespace EcoAI.Knowledge.Application.Mapping;

/// <summary>
/// Maps extracted ultrafine particle sampling point requirements to domain entities.
/// </summary>
internal static class UltrafineParticleSamplingPointRequirementMapper
{
    private const string ExtractionVersion = "1.0";

    /// <summary>
    /// Maps extracted requirements to domain entities.
    /// </summary>
    /// <param name="requirements">The extracted requirements.</param>
    /// <param name="documentId">The source knowledge document identifier.</param>
    /// <returns>A result containing the mapped entities or an error.</returns>
    public static Result<IReadOnlyCollection<UltrafineParticleSamplingPointRequirement>> Map(
        IEnumerable<ExtractedUltrafineParticleSamplingPointRequirement> requirements,
        Guid documentId)
    {
        var entities = new List<UltrafineParticleSamplingPointRequirement>();

        foreach (var requirement in requirements)
        {
            var result = UltrafineParticleSamplingPointRequirement.Create(
                documentId: documentId,
                requirementType: requirement.RequirementType,
                pollutant: requirement.Pollutant,
                minimumSamplingPoints: requirement.MinimumSamplingPoints,
                populationPerSamplingPoint: requirement.PopulationPerSamplingPoint,
                minimumPopulationThreshold: requirement.MinimumPopulationThreshold,
                canCoincideWithParticulateMatterOrNitrogenDioxide:
                    requirement.CanCoincideWithParticulateMatterOrNitrogenDioxide,
                locationCondition: requirement.LocationCondition,
                exclusionCondition: requirement.ExclusionCondition,
                measurementCondition: requirement.MeasurementCondition,
                sitingCondition: requirement.SitingCondition,
                sourceDocument: requirement.SourceDocument,
                annex: requirement.Annex,
                section: requirement.Section,
                point: requirement.Point,
                extractionVersion: ExtractionVersion);

            if (result.IsFailure)
            {
                return Result.Failure<IReadOnlyCollection<UltrafineParticleSamplingPointRequirement>>(
                    result.Error);
            }

            entities.Add(result.Value);
        }

        return Result.Success<IReadOnlyCollection<UltrafineParticleSamplingPointRequirement>>(
            entities);
    }
}