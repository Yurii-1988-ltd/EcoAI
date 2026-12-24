
using EcoAI.Knowledge.Application.Features.RegulatoryData;
using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;
using System.Globalization;
using System.Text.RegularExpressions;

namespace EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;

internal sealed class EurLexSamplingPointsParser
{
    private const string SourceDocument = "Directive (EU) 2024/2881";

    private static readonly string[] PollutantGroups =
    [
        "NO2, SO2, CO, benzene",
        "PM10",
        "PM2,5",
        "Pb, Cd, As, Ni in PM10",
        "Benzo(a)pyrene in PM10"
    ];

    private static readonly Regex PopulationRowRegex = new(
        @"^\s*(?<min>\d+(?:[ ,]\d{3})*)[ \t]*[–-][ \t]*(?<max>\d+(?:[ ,]\d{3})*)[ \t]*\|?[ \t]*(?<values>\d+(?:[ \t]+\d+){4})[ \t]*$",
        RegexOptions.Compiled | RegexOptions.Multiline);
    private static readonly Regex OzoneRowRegex = new(
        @"<\s*(?<population>[\d\s,]+)\s+(?<points>\d+)",
        RegexOptions.Compiled);

    public IReadOnlyCollection<ExtractedSamplingPointRequirement> Parse(
        string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);

        var results = new List<ExtractedSamplingPointRequirement>();

        ParsePopulationTable(
            content,
            "Table 1",
            "Table 2",
            reductionPercentage: null,
            results);

        ParseOzoneTable(
            content,
            "Table 2",
            "Table 3",
            reductionPercentage: null,
            additionalSamplingPointRule: "1 additional sampling point per 2 million inhabitants",
            results);

        ParsePopulationTable(
            content,
            "Table 3",
            "Table 4",
            reductionPercentage: 50,
            results);

        ParseOzoneTable(
            content,
            "Table 4",
            "For each zone",
            reductionPercentage: 50,
            additionalSamplingPointRule: "1 additional sampling point per 4 million inhabitants",
            results);

        return results;
    }

    private static void ParsePopulationTable(
        string content,
        string startMarker,
        string endMarker,
        int? reductionPercentage,
        List<ExtractedSamplingPointRequirement> results)
    {
        var tableContent = ExtractSection(content, startMarker, endMarker);

        if (tableContent is null)
            return;

        foreach (Match match in PopulationRowRegex.Matches(tableContent))
        {
            var min = ParseNumber(match.Groups["min"].Value);
            var max = ParseNumber(match.Groups["max"].Value);

            var values = Regex.Matches(
                match.Groups["values"].Value,
                @"\d+");

            if (values.Count != 5)
                continue;

            var numbers = values
                .Select(x => int.Parse(x.Value, CultureInfo.InvariantCulture))
                .ToArray();

            for (var i = 0; i < PollutantGroups.Length; i++)
            {
                results.Add(new ExtractedSamplingPointRequirement(
                    MeasurementType: "Fixed measurement",
                    PollutantGroup: PollutantGroups[i],
                    PopulationRange: $"{min}–{max} thousand",
                    MinimumPopulationThousands: min,
                    MaximumPopulationThousands: max,
                    MinimumSamplingPoints: numbers[i],
                    ReductionPercentage: reductionPercentage,
                    AdditionalSamplingPointRule: null,
                    SourceDocument: SourceDocument,
                    Annex: "Annex III",
                    Section: "Section A",
                    Point: "A.1",
                    Table: startMarker,
                    AdditionalCondition: null));
            }
        }
    }

    private static void ParseOzoneTable(
        string content,
        string startMarker,
        string endMarker,
        int? reductionPercentage,
        string additionalSamplingPointRule,
        List<ExtractedSamplingPointRequirement> results)
    {
        var tableContent = ExtractSection(content, startMarker, endMarker);

        if (tableContent is null)
            return;

        foreach (Match match in OzoneRowRegex.Matches(tableContent))
        {
            var population = ParseNumber(match.Groups["population"].Value);
            var points = int.Parse(
                match.Groups["points"].Value,
                CultureInfo.InvariantCulture);

            results.Add(new ExtractedSamplingPointRequirement(
                MeasurementType: "Fixed measurement",
                PollutantGroup: "Ozone (O3)",
                PopulationRange: $"Less than {population} thousand",
                MinimumPopulationThousands: null,
                MaximumPopulationThousands: population,
                MinimumSamplingPoints: points,
                ReductionPercentage: reductionPercentage,
                AdditionalSamplingPointRule: null,
                SourceDocument: SourceDocument,
                Annex: "Annex III",
                Section: "Section A",
                Point: "A.1",
                Table: startMarker,
                AdditionalCondition:
                    "At least one sampling point in areas where population exposure to the highest ozone concentrations is likely. In agglomerations, at least 50% of sampling points shall be in suburban areas."));
        }

        var additionalRuleMatch = Regex.Match(
            tableContent,
            @"≥\s*3\s*750\s+(?<rule>1 additional sampling point per [\d\s]+ million inhabitants)",
            RegexOptions.IgnoreCase);

        if (additionalRuleMatch.Success)
        {
            results.Add(new ExtractedSamplingPointRequirement(
                MeasurementType: "Fixed measurement",
                PollutantGroup: "Ozone (O3)",
                PopulationRange: "3,750 thousand and above",
                MinimumPopulationThousands: 3750,
                MaximumPopulationThousands: null,
                MinimumSamplingPoints: null,
                ReductionPercentage: reductionPercentage,
                AdditionalSamplingPointRule: additionalSamplingPointRule,
                SourceDocument: SourceDocument,
                Annex: "Annex III",
                Section: "Section A",
                Point: "A.1",
                Table: startMarker,
                AdditionalCondition:
                    "At least one sampling point in areas where population exposure to the highest ozone concentrations is likely. In agglomerations, at least 50% of sampling points shall be in suburban areas."));
        }
    }

    private static string? ExtractSection(
        string content,
        string startMarker,
        string endMarker)
    {
        var start = content.IndexOf(
            startMarker,
            StringComparison.OrdinalIgnoreCase);

        if (start < 0)
            return null;

        start += startMarker.Length;

        var end = content.IndexOf(
            endMarker,
            start,
            StringComparison.OrdinalIgnoreCase);

        return end < 0
            ? content[start..]
            : content[start..end];
    }

    private static int ParseNumber(string value)
    {
        return int.Parse(
            Regex.Replace(value, @"[\s,]", ""),
            CultureInfo.InvariantCulture);
    }
}
