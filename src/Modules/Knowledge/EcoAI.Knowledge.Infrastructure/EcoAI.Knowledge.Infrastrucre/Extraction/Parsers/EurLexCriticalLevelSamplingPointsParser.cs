
using EcoAI.Knowledge.Application.Features.RegulatoryData;
using EcoAI.Knowledge.Infrastrucre.Extraction.Constants.EurLex;
using EcoAI.Knowledge.Infrastrucre.Extraction.Extensions;

namespace EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;

/// <summary>
/// Parses sampling point requirements from Annex III, Section C
/// of Directive (EU) 2024/2881.
/// </summary>
internal sealed class EurLexSectionCSamplingPointsParser
{
    /// <summary>
    /// Extracts sampling point requirements from Annex III, Section C.
    /// </summary>
    public IReadOnlyCollection<ExtractedCriticalLevelSamplingPointRequirement> Parse(
        string documentContent)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentContent);

        var sectionContent = documentContent.ExtractBetween(
            EurLexAnnexIIIConstants.SectionCHeading,
            EurLexAnnexIIIConstants.SectionDHeading);

        if (string.IsNullOrWhiteSpace(sectionContent))
        {
            return [];
        }

        var requirements =
            new List<ExtractedCriticalLevelSamplingPointRequirement>();

        ParsePoint1(sectionContent, requirements);
        ParsePoint2(sectionContent, requirements);

        return requirements;
    }

    /// <summary>
    /// Parses critical level and assessment threshold requirements.
    /// </summary>
    private static void ParsePoint1(
        string sectionContent,
        ICollection<ExtractedCriticalLevelSamplingPointRequirement> requirements)
    {
        var point1Content = sectionContent.ExtractBetween(
            EurLexAnnexIIIConstants.PointC1Heading,
            EurLexAnnexIIIConstants.PointC2Heading);

        if (string.IsNullOrWhiteSpace(point1Content))
        {
            return;
        }

        var hasCriticalLevelRequirement =
            point1Content.ContainsPhrase(
                EurLexAnnexIIIConstants.CriticalLevelCondition)
            && point1Content.ContainsPhrase(
                EurLexAnnexIIIConstants.CriticalLevelArea);

        var hasAssessmentThresholdRequirement =
            point1Content.ContainsPhrase(
                EurLexAnnexIIIConstants.AssessmentThresholdCondition)
            && point1Content.ContainsPhrase(
                EurLexAnnexIIIConstants.AssessmentThresholdArea);

        var hasIslandZoneCondition = point1Content.ContainsPhrase(
            EurLexAnnexIIIConstants.IslandZoneConditionMarker);

        // Add each requirement independently when its normative conditions are present.
        if (hasCriticalLevelRequirement && hasIslandZoneCondition)
        {
            AddRequirement(
                requirements,
                "CriticalLevelExceedance",
                "SO2 and NOx",
                20_000m,
                "Maximum concentrations exceed critical levels",
                null,
                EurLexAnnexIIIConstants.IslandZoneCondition,
                "1");
        }

        if (hasAssessmentThresholdRequirement && hasIslandZoneCondition)
        {
            AddRequirement(
                requirements,
                "AssessmentThresholdExceedance",
                "SO2 and NOx",
                40_000m,
                "Maximum concentrations exceed the assessment threshold",
                null,
                EurLexAnnexIIIConstants.IslandZoneCondition,
                "1");
        }
    }

    /// <summary>
    /// Parses ozone rural background and complex terrain requirements.
    /// </summary>
    private static void ParsePoint2(
        string sectionContent,
        ICollection<ExtractedCriticalLevelSamplingPointRequirement> requirements)
    {
        var point2Start = sectionContent.IndexOf(
            EurLexAnnexIIIConstants.PointC2Heading,
            StringComparison.OrdinalIgnoreCase);

        if (point2Start < 0)
        {
            return;
        }

        var point2Content = sectionContent[point2Start..];

        if (point2Content.ContainsPhrase(
                EurLexAnnexIIIConstants.OzoneRuralBackgroundCondition))
        {
            AddRequirement(
                requirements,
                "OzoneRuralBackground",
                "Ozone (O3)",
                50_000m,
                "Rural background locations; average density across all zones in the country",
                null,
                null,
                "2");
        }

        if (point2Content.ContainsPhrase(
                EurLexAnnexIIIConstants.OzoneComplexTerrainCondition))
        {
            AddRequirement(
                requirements,
                "OzoneComplexTerrainRecommendation",
                "Ozone (O3)",
                25_000m,
                "Complex terrain",
                "Recommended",
                null,
                "2");
        }
    }

    /// <summary>
    /// Adds a single critical level sampling point requirement.
    /// </summary>
    private static void AddRequirement(
        ICollection<ExtractedCriticalLevelSamplingPointRequirement> requirements,
        string requirementType,
        string? pollutantGroup,
        decimal? areaPerSamplingPointKm2,
        string? applicabilityCondition,
        string? assessmentCondition,
        string? specialCondition,
        string point)
    {
        requirements.Add(
            new ExtractedCriticalLevelSamplingPointRequirement(
                RequirementType: requirementType,
                PollutantGroup: pollutantGroup,
                AreaPerSamplingPointKm2: areaPerSamplingPointKm2,
                ApplicabilityCondition: applicabilityCondition,
                AssessmentCondition: assessmentCondition,
                SpecialCondition: specialCondition,
                SourceDocument: EurLexAnnexIIIConstants.SourceDocument,
                Annex: EurLexAnnexIIIConstants.Annex,
                Section: EurLexAnnexIIIConstants.SectionC,
                Point: point));
    }
}
