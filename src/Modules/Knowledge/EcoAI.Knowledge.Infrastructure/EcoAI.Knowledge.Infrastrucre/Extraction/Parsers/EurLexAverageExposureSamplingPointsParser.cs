
using EcoAI.Knowledge.Application.Features.RegulatoryData;
using EcoAI.Knowledge.Infrastrucre.Extraction.Constants.EurLex;
using EcoAI.Knowledge.Infrastrucre.Extraction.Extensions;
using System.Text.RegularExpressions;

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

        var normalizedContent = Regex.Replace(
            documentContent
                .Replace('\u00A0', ' ')
                .Replace('\u2009', ' ')
                .Replace('\u202F', ' '),
            @"\s+",
            " ");

        var sectionContent = FindSectionContent(normalizedContent);

        if (string.IsNullOrWhiteSpace(sectionContent))
        {
            return [];
        }

        var hasPollutantScope =
            (sectionContent.ContainsPhrase("PM2,5") ||
             sectionContent.ContainsPhrase("PM2.5")) &&
            (sectionContent.ContainsPhrase("NO2") ||
             sectionContent.ContainsPhrase("nitrogen dioxide"));

        if (!hasPollutantScope ||
            !sectionContent.ContainsPhrase("average exposure"))
        {
            return [];
        }

        var canCoincideWithSectionA =
            sectionContent.ContainsPhrase("coincide") &&
            (sectionContent.ContainsPhrase("Point A") ||
             sectionContent.ContainsPhrase("Section A"));

        var requirements =
            new List<ExtractedAverageExposureSamplingPointRequirement>();

        AddRequirement(
            requirements,
            pollutant: "PM2.5",
            requirementType: "PerAverageExposureTerritorialUnit",
            populationUnit: null,
            applicabilityCondition: null,
            canCoincideWithSectionA: canCoincideWithSectionA);

        AddRequirement(
            requirements,
            pollutant: "NO2",
            requirementType: "PerAverageExposureTerritorialUnit",
            populationUnit: null,
            applicabilityCondition: null,
            canCoincideWithSectionA: canCoincideWithSectionA);

        var hasMillionInhabitantsRequirement =
            sectionContent.ContainsPhrase("million inhabitants") &&
            Regex.IsMatch(sectionContent, @"100(?:\s|,)*000");

        if (hasMillionInhabitantsRequirement)
        {
            AddRequirement(
                requirements,
                pollutant: "PM2.5",
                requirementType: "PerMillionInhabitants",
                populationUnit: "1 million inhabitants",
                applicabilityCondition:
                    "Urban areas with more than 100,000 inhabitants",
                canCoincideWithSectionA);

            AddRequirement(
                requirements,
                pollutant: "NO2",
                requirementType: "PerMillionInhabitants",
                populationUnit: "1 million inhabitants",
                applicabilityCondition:
                    "Urban areas with more than 100,000 inhabitants",
                canCoincideWithSectionA);
        }

        return requirements;
    }

    private static string? FindSectionContent(string content)
    {
        var startPattern = Regex.Escape(
            EurLexAnnexIIIConstants.SectionBHeading);
        var endPattern = Regex.Escape(
            EurLexAnnexIIIConstants.SectionCStartMarker);
        var startMatches = Regex.Matches(
            content,
            startPattern,
            RegexOptions.IgnoreCase);

        foreach (Match startMatch in startMatches)
        {
            var contentStart = startMatch.Index + startMatch.Length;
            var endMatch = Regex.Match(
                content[contentStart..],
                endPattern,
                RegexOptions.IgnoreCase);

            if (!endMatch.Success)
                continue;

            var candidate = content[
                contentStart..(contentStart + endMatch.Index)];
            var hasPollutantScope =
                (candidate.ContainsPhrase("PM2,5") ||
                 candidate.ContainsPhrase("PM2.5")) &&
                (candidate.ContainsPhrase("NO2") ||
                 candidate.ContainsPhrase("nitrogen dioxide"));

            if (hasPollutantScope &&
                candidate.ContainsPhrase("average exposure"))
            {
                return candidate;
            }
        }

        return null;
    }

    /// <summary>
    /// Adds a single quantitative sampling point requirement.
    /// </summary>
    private static void AddRequirement(
        ICollection<ExtractedAverageExposureSamplingPointRequirement> requirements,
        string pollutant,
        string requirementType,
        string? populationUnit,
        string? applicabilityCondition,
        bool canCoincideWithSectionA)
    {
        requirements.Add(
            new ExtractedAverageExposureSamplingPointRequirement(
                Pollutant: pollutant,
                RequirementType: requirementType,
                MinimumSamplingPoints: 1,
                PopulationUnit: populationUnit,
                ApplicabilityCondition: applicabilityCondition,
                CanCoincideWithSectionA: canCoincideWithSectionA,
                SourceDocument: EurLexAnnexIIIConstants.SourceDocument,
                Annex: EurLexAnnexIIIConstants.Annex,
                Section: EurLexAnnexIIIConstants.SectionB,
                Point: "1"));
    }
}
