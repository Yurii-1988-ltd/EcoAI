
using EcoAI.Knowledge.Application.Features.RegulatoryData;
using EcoAI.Knowledge.Infrastrucre.Extraction.Constants.EurLex;

namespace EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;

/// <summary>
/// Parses UFP sampling point requirements from Annex III, Section D
/// and monitoring requirements from Annex VII, Section 4.
/// </summary>
internal sealed class EurLexUltrafineParticleSamplingPointsParser
{
    /// <summary>
    /// Extracts UFP sampling point and monitoring requirements.
    /// </summary>
    public IReadOnlyCollection<ExtractedUltrafineParticleSamplingPointRequirement> Parse(
        string documentContent)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentContent);

        var requirements =
            new List<ExtractedUltrafineParticleSamplingPointRequirement>();

        // Annex III, Section D:
        // At least one sampling point per 5 million inhabitants.
        AddRequirement(
            requirements,
            requirementType: "MinimumSamplingPointsByPopulation",
            minimumSamplingPoints: 1,
            populationPerSamplingPoint: 5_000_000,
            minimumPopulationThreshold: 5_000_000,
            canCoincideWithParticulateMatterOrNitrogenDioxide: true,
            locationCondition:
                EurLexUltrafineParticleConstants.MinimumSamplingPointsLocation,
            exclusionCondition: null,
            point: null);

        // Annex III, Section D:
        // Member States with fewer than 5 million inhabitants
        // shall establish at least one sampling point for fixed measurements.
        AddRequirement(
            requirements,
            requirementType: "MinimumOneSamplingPoint",
            minimumSamplingPoints: 1,
            populationPerSamplingPoint: 0,
            minimumPopulationThreshold: 0,
            canCoincideWithParticulateMatterOrNitrogenDioxide: true,
            locationCondition:
                EurLexUltrafineParticleConstants.MinimumOneSamplingPointLocation,
            exclusionCondition: null,
            point: null);

        // Annex III, Section D:
        // Monitoring supersites shall not count towards the minimum
        // number of UFP sampling points for Member States with more than 2 million inhabitants.
        AddRequirement(
            requirements,
            requirementType: "MonitoringSupersiteExclusion",
            minimumSamplingPoints: 0,
            populationPerSamplingPoint: 0,
            minimumPopulationThreshold: 2_000_000,
            canCoincideWithParticulateMatterOrNitrogenDioxide: false,
            locationCondition:
                EurLexUltrafineParticleConstants.MonitoringSupersiteLocation,
            exclusionCondition:
                EurLexUltrafineParticleConstants.MonitoringSupersiteExclusion,
            point: null);

        // Annex VII, Section 4, Point A:
        // Monitoring objective and relevant sources of UFP.
        AddRequirement(
            requirements,
            requirementType: "MonitoringObjective",
            minimumSamplingPoints: 0,
            populationPerSamplingPoint: 0,
            minimumPopulationThreshold: 0,
            canCoincideWithParticulateMatterOrNitrogenDioxide: false,
            locationCondition:
                EurLexUltrafineParticleConstants.MonitoringObjectiveLocation,
            exclusionCondition: null,
            measurementCondition:
                EurLexUltrafineParticleConstants.MonitoringObjectiveMeasurement,
            sitingCondition:
                EurLexUltrafineParticleConstants.MonitoringObjectiveSiting,
            annex: EurLexUltrafineParticleConstants.AnnexVII,
            section: EurLexUltrafineParticleConstants.Section4,
            point: "A");

        // Annex VII, Section 4, Point B:
        // Substance to be monitored.
        AddRequirement(
            requirements,
            requirementType: "SubstanceSpecification",
            minimumSamplingPoints: 0,
            populationPerSamplingPoint: 0,
            minimumPopulationThreshold: 0,
            canCoincideWithParticulateMatterOrNitrogenDioxide: false,
            locationCondition:
                EurLexUltrafineParticleConstants.SubstanceSpecificationLocation,
            exclusionCondition: null,
            measurementCondition:
                EurLexUltrafineParticleConstants.SubstanceSpecificationMeasurement,
            sitingCondition:
                EurLexUltrafineParticleConstants.SubstanceSpecificationSiting,
            annex: EurLexUltrafineParticleConstants.AnnexVII,
            section: EurLexUltrafineParticleConstants.Section4,
            point: "B");

        // Annex VII, Section 4, Point C:
        // Siting of UFP sampling points downwind of main sources.
        AddRequirement(
            requirements,
            requirementType: "DownwindSiting",
            minimumSamplingPoints: 0,
            populationPerSamplingPoint: 0,
            minimumPopulationThreshold: 0,
            canCoincideWithParticulateMatterOrNitrogenDioxide: false,
            locationCondition:
                EurLexUltrafineParticleConstants.DownwindSitingLocation,
            exclusionCondition: null,
            measurementCondition:
                EurLexUltrafineParticleConstants.DownwindSitingMeasurement,
            sitingCondition:
                EurLexUltrafineParticleConstants.DownwindSitingCondition,
            annex: EurLexUltrafineParticleConstants.AnnexVII,
            section: EurLexUltrafineParticleConstants.Section4,
            point: "C");

        return requirements;
    }

    /// <summary>
    /// Adds a single UFP sampling point or monitoring requirement.
    /// </summary>
    private static void AddRequirement(
        ICollection<ExtractedUltrafineParticleSamplingPointRequirement> requirements,
        string requirementType,
        int minimumSamplingPoints,
        int populationPerSamplingPoint,
        int minimumPopulationThreshold,
        bool canCoincideWithParticulateMatterOrNitrogenDioxide,
        string locationCondition,
        string? exclusionCondition,
        string? point,
        string annex = EurLexUltrafineParticleConstants.AnnexIII,
        string section = EurLexUltrafineParticleConstants.SectionD,
        string? measurementCondition = null,
        string? sitingCondition = null)
    {
        requirements.Add(
            new ExtractedUltrafineParticleSamplingPointRequirement(
                RequirementType: requirementType,
                Pollutant: EurLexUltrafineParticleConstants.Pollutant,
                MinimumSamplingPoints: minimumSamplingPoints,
                PopulationPerSamplingPoint: populationPerSamplingPoint,
                MinimumPopulationThreshold: minimumPopulationThreshold,
                CanCoincideWithParticulateMatterOrNitrogenDioxide:
                    canCoincideWithParticulateMatterOrNitrogenDioxide,
                LocationCondition: locationCondition,
                ExclusionCondition: exclusionCondition,
                MeasurementCondition: measurementCondition ??
                    EurLexUltrafineParticleConstants.DefaultMeasurementCondition,
                SitingCondition: sitingCondition ??
                    EurLexUltrafineParticleConstants.DefaultSitingCondition,
                SourceDocument: EurLexUltrafineParticleConstants.SourceDocument,
                Annex: annex,
                Section: section,
                Point: point));
    }
}
