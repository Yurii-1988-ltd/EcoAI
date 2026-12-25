
using EcoAI.Knowledge.Application.Features.RegulatoryData;

namespace EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;

/// <summary>
/// Extracts qualitative sampling point rules from Annex III
/// of Directive (EU) 2024/2881.
/// </summary>
internal sealed class EurLexSamplingPointRulesParser
{
    private const string SourceDocument = "Directive (EU) 2024/2881";
    private const string Annex = "III";
    private const string Section = "A";

    /// <summary>
    /// Extracts qualitative sampling point rules from normalized document text.
    /// </summary>
    public IReadOnlyCollection<ExtractedSamplingPointRule> Parse(
        string documentContent)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentContent);

        var rules = new List<ExtractedSamplingPointRule>();

        // Rule 1: Each zone must include background and hotspot locations.
        if (documentContent.Contains(
                "For each zone, the minimum number of sampling points",
                StringComparison.OrdinalIgnoreCase))
        {
            rules.Add(CreateRule(
                "MinimumLocations",
                "Each zone shall include at least one background location sampling point and one sampling point at an air pollution hotspot, provided this does not increase the required number of sampling points.",
                null,
                "Background; Hotspot",
                "1"));
        }

        // Rule 2: Transport emissions must be represented in monitoring.
        if (documentContent.Contains(
                "sampling point focused on measuring contribution from transport emissions",
                StringComparison.OrdinalIgnoreCase))
        {
            rules.Add(CreateRule(
                "TrafficEmissions",
                "For nitrogen dioxide, particulate matter, benzene and carbon monoxide, at least one sampling point shall focus on measuring the contribution from transport emissions.",
                "NO2, particulate matter, benzene and carbon monoxide",
                "Traffic",
                "1"));
        }

        // Rule 3: If only one sampling point is required, it must be at a hotspot.
        if (documentContent.Contains(
                "where there is only one sampling point required",
                StringComparison.OrdinalIgnoreCase))
        {
            rules.Add(CreateRule(
                "SingleSamplingPoint",
                "Where only one sampling point is required, it shall be located at an air pollution hotspot.",
                null,
                "Hotspot",
                "1"));
        }

        // Rule 4: Limits the ratio between urban background and hotspot points.
        if (documentContent.Contains(
                "shall not differ by more than a factor of 2",
                StringComparison.OrdinalIgnoreCase))
        {
            rules.Add(CreateRule(
                "HotspotRatio",
                "For each zone, the total number of urban background location sampling points and the total number of sampling points required at air pollution hotspots shall not differ by more than a factor of 2.",
                "NO2, particulate matter, benzene and carbon monoxide",
                "UrbanBackground; Hotspot",
                "1"));
        }

        // Rule 5: PM2.5 and NO2 background points must meet Annex III, Point B.
        if (documentContent.Contains(
                "The number of PM2,5 and nitrogen dioxide sampling points",
                StringComparison.OrdinalIgnoreCase))
        {
            rules.Add(CreateRule(
                "BackgroundRequirements",
                "The number of PM2.5 and nitrogen dioxide sampling points at urban background locations shall meet the requirements set out in Point B of Annex III.",
                "PM2.5 and NO2",
                "UrbanBackground",
                "1"));
        }

        // Rule 6: Requirements for monitoring pollution near point sources.
        if (documentContent.Contains(
                "For the assessment of pollution in the vicinity of point sources",
                StringComparison.OrdinalIgnoreCase))
        {
            rules.Add(CreateRule(
                "PointSourceAssessment",
                "The number of sampling points for fixed measurement near point sources shall be calculated taking into account emission densities, likely distribution patterns of ambient-air pollution and potential population exposure. Sampling points may also be sited to monitor the application of BAT as defined in Directive 2010/75/EU.",
                null,
                "PointSource",
                "2",
                "BAT monitoring according to Directive 2010/75/EU."));
        }

        return rules;
    }

    /// <summary>
    /// Creates a sampling point rule with common regulatory source information.
    /// </summary>
    private static ExtractedSamplingPointRule CreateRule(
        string ruleType,
        string description,
        string? pollutantGroup,
        string? locationType,
        string point,
        string? additionalCondition = null)
    {
        return new ExtractedSamplingPointRule(
            RuleType: ruleType,
            Description: description,
            PollutantGroup: pollutantGroup,
            LocationType: locationType,
            SourceDocument: SourceDocument,
            Annex: Annex,
            Section: Section,
            Point: point,
            AdditionalCondition: additionalCondition);
    }
}
