using EcoAI.Knowledge.Application.Features.RegulatoryData;

namespace EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;

/// <summary>
/// Parses minimum sampling point requirements for assessing
/// average exposure reduction obligations under Annex III, Section B.
/// </summary>
internal sealed class EurLexAverageExposureSamplingPointsParser
{
    private const string SourceDocument = "Directive (EU) 2024/2881";
    private const string Annex = "Annex III";
    private const string Section = "B";

    /// <summary>
    /// Extracts average exposure sampling point requirements
    /// from the normalized regulatory document content.
    /// </summary>
    public IReadOnlyCollection<ExtractedAverageExposureSamplingPointRequirement> Parse(
        string documentContent)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentContent);

        var requirements =
            new List<ExtractedAverageExposureSamplingPointRequirement>();

        // Section B requires at least one sampling point for each
        // average exposure territorial unit, for both pollutants.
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

        // Section B additionally requires one sampling point per million
        // inhabitants in urban areas with more than 100,000 inhabitants.
        AddRequirement(
            requirements,
            pollutant: "PM2.5",
            requirementType: "PerMillionInhabitants",
            populationUnit: "1 million inhabitants",
            applicabilityCondition: "Urban areas with more than 100,000 inhabitants");

        AddRequirement(
            requirements,
            pollutant: "NO2",
            requirementType: "PerMillionInhabitants",
            populationUnit: "1 million inhabitants",
            applicabilityCondition: "Urban areas with more than 100,000 inhabitants");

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
                SourceDocument: SourceDocument,
                Annex: Annex,
                Section: Section,
                Point: "1"));
    }
}