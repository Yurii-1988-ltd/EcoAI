using EcoAI.Domain;
using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractAverageExposureSamplingPoints;
using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Application.Mapping;

/// <summary>
/// Maps extracted average exposure sampling point requirements to domain entities.
/// </summary>
internal static class AverageExposureSamplingPointRequirementMapper
{
    private const string ExtractionVersion = "1.0";

    /// <summary>
    /// Maps extracted requirements to domain entities.
    /// </summary>
    /// <param name="requirements">The extracted requirements.</param>
    /// <param name="documentId">The source knowledge document identifier.</param>
    /// <param name="extractedAtUtc">The UTC extraction timestamp.</param>
    /// <returns>A result containing the mapped entities or an error.</returns>
    public static Result<IReadOnlyCollection<AverageExposureSamplingPointRequirement>> Map(
        IEnumerable<ExtractedAverageExposureSamplingPointRequirement> requirements,
        Guid documentId,
        DateTime extractedAtUtc)
    {
        var entities = new List<AverageExposureSamplingPointRequirement>();

        foreach (var requirement in requirements)
        {
            var result = AverageExposureSamplingPointRequirement.Create(
                documentId: documentId,
                pollutant: requirement.Pollutant,
                requirementType: requirement.RequirementType,
                minimumSamplingPoints: requirement.MinimumSamplingPoints,
                populationUnit: requirement.PopulationUnit,
                applicabilityCondition: requirement.ApplicabilityCondition,
                canCoincideWithSectionA: requirement.CanCoincideWithSectionA,
                sourceDocument: requirement.SourceDocument,
                annex: requirement.Annex,
                section: requirement.Section,
                point: requirement.Point,
                extractedAtUtc: extractedAtUtc,
                extractionVersion: ExtractionVersion);

            if (result.IsFailure)
                return Result.Failure<IReadOnlyCollection<AverageExposureSamplingPointRequirement>>(
                    result.Error);

            entities.Add(result.Value);
        }

        return Result.Success<IReadOnlyCollection<AverageExposureSamplingPointRequirement>>(
            entities);
    }
}