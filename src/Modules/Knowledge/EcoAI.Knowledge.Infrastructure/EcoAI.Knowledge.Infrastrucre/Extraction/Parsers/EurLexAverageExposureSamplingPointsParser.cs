
using EcoAI.Knowledge.Application.Features.RegulatoryData;
using EcoAI.Knowledge.Infrastrucre.Extraction.Constants.EurLex;
using EcoAI.Knowledge.Infrastrucre.Extraction.Extensions;

namespace EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;

/// <summary>
/// Parses minimum sampling point requirements for assessing
/// average exposure reduction obligations under Annex III, Section B.
/// </summary>
internal sealed class EurLexAverageExposureSamplingPointsParser
{
    /// <summary>
    /// Extracts average exposure sampling point requirements
    /// from the normalized regulatory document content.
    /// </summary>
    public IReadOnlyCollection<ExtractedAverageExposureSamplingPointRequirement> Parse(
        string documentContent)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentContent);

        var sectionContent = documentContent.ExtractBetween(
            EurLexAnnexIIIConstants.SectionBHeading,
            EurLexAnnexIIIConstants.SectionCStartMarker);

        if (string.IsNullOrWhiteSpace(sectionContent))
        {
            return [];
        }

        // Validate the normative conditions before creating records.
        if (!sectionContent.ContainsPhrase(
                EurLexAnnexIIIConstants.AverageExposureTerritorialUnitRequirement)
            || !sectionContent.ContainsPhrase(
                EurLexAnnexIIIConstants.AverageExposureMillionInhabitantsRequirement)
            || !sectionContent.ContainsPhrase(
                EurLexAnnexIIIConstants.AverageExposureCoincidenceCondition))
        {
            return [];
        }

        var requirements =
            new List<ExtractedAverageExposureSamplingPointRequirement>();

        AddRequirement(
            requirements,
            pollutant: "PM2.5",
            requirementType: "PerAverageExposureTerritorialUnit",
            populationUnit: null,
            applicabilityCondition: null);

        AddRequirement(
            requirements,
            pollutant: "NO2",
            requirementType: "PerAverageExposureTerritorialUnit",
            populationUnit: null,
            applicabilityCondition: null);

        // The population requirement applies to urban areas exceeding 100,000 inhabitants.
        if (sectionContent.ContainsPhrase(
                EurLexAnnexIIIConstants.AverageExposureUrbanAreaCondition))
        {
            AddRequirement(
                requirements,
                pollutant: "PM2.5",
                requirementType: "PerMillionInhabitants",
                populationUnit: "1 million inhabitants",
                applicabilityCondition:
                    "Urban areas with more than 100,000 inhabitants");

            AddRequirement(
                requirements,
                pollutant: "NO2",
                requirementType: "PerMillionInhabitants",
                populationUnit: "1 million inhabitants",
                applicabilityCondition:
                    "Urban areas with more than 100,000 inhabitants");
        }

        return requirements;
    }

    /// <summary>
    /// Adds a single quantitative sampling point requirement.
    /// </summary>
    private static void AddRequirement(
        ICollection<ExtractedAverageExposureSamplingPointRequirement> requirements,
        string pollutant,
        string requirementType,
        string? populationUnit,
        string? applicabilityCondition)
    {
        requirements.Add(
            new ExtractedAverageExposureSamplingPointRequirement(
                Pollutant: pollutant,
                RequirementType: requirementType,
                MinimumSamplingPoints: 1,
                PopulationUnit: populationUnit,
                ApplicabilityCondition: applicabilityCondition,
                CanCoincideWithSectionA: true,
                SourceDocument: EurLexAnnexIIIConstants.SourceDocument,
                Annex: EurLexAnnexIIIConstants.Annex,
                Section: EurLexAnnexIIIConstants.SectionB,
                Point: "1"));
    }
}
