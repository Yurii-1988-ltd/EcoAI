
using System.Globalization;
using System.Text.RegularExpressions;
using EcoAI.Knowledge.Application.Features.RegulatoryData;

namespace EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;

internal sealed class EurLexAirQualityParser
{
    private const string SourceDocument = "Directive (EU) 2024/2881";

    private static readonly Regex PollutantRegex = new(
        @"PM2,5|PM10|Nitrogen dioxide\s*\(NO2\)|Sulphur dioxide\s*\(SO2\)|Carbon monoxide\s*\(CO\)|Lead\s*\(Pb\)|Arsenic\s*\(As\)|Cadmium\s*\(Cd\)|Nickel\s*\(Ni\)|Benzene|Benzo\(a\)pyrene",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Regex MeasurementRegex = new(
        @"(?<period>Maximum daily 8-hour mean(?:\s*\(\d+\))?|Calendar year|1 day|1 hour)\s+" +
        @"(?<value>\d+(?:[.,]\d+)?)\s+" +
        @"(?<unit>μg|µg|mg|ng)/m[³3]" +
        @"(?:\s+not to be exceeded more than\s+(?<exceedances>\d+)\s+times per calendar year)?",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public IReadOnlyCollection<ExtractedRegulatoryStandard> Parse(
        string documentContent)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentContent);

        var annexMatch = Regex.Match(
            documentContent,
            @"ANNEX\s+I\s+Air\s+quality\s+standards",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        if (!annexMatch.Success)
            return [];

        var annexContent = documentContent[annexMatch.Index..];

        var table1 = ExtractTable(
            annexContent,
            "Table 1",
            "Table 2");

        var table2 = ExtractTable(
            annexContent,
            "Table 2",
            "Table 3");

        var table3 = ExtractTable(
            annexContent,
            "Table 3",
            "Section 2");

        var results = new List<ExtractedRegulatoryStandard>();

        results.AddRange(ParseTable(
            table1,
            "Table 1",
            "Limit value",
            "1 January 2030"));

        results.AddRange(ParseTable(
            table2,
            "Table 2",
            "Limit value",
            "11 December 2026"));

        results.AddRange(ParseTable(
            table3,
            "Table 3",
            "Target value",
            "11 December 2026"));

        return results;
    }

    private static string ExtractTable(
        string content,
        string startMarker,
        string endMarker)
    {
        var start = content.IndexOf(
            startMarker,
            StringComparison.OrdinalIgnoreCase);

        if (start < 0)
            return string.Empty;

        var end = content.IndexOf(
            endMarker,
            start + startMarker.Length,
            StringComparison.OrdinalIgnoreCase);

        return end < 0
            ? content[start..]
            : content[start..end];
    }

    private static IEnumerable<ExtractedRegulatoryStandard> ParseTable(
        string tableContent,
        string tableName,
        string standardType,
        string deadline)
    {
        if (string.IsNullOrWhiteSpace(tableContent))
            yield break;

        var pollutantMatches = PollutantRegex.Matches(tableContent);

        for (var i = 0; i < pollutantMatches.Count; i++)
        {
            var pollutantMatch = pollutantMatches[i];

            var blockStart = pollutantMatch.Index + pollutantMatch.Length;

            var blockEnd = i + 1 < pollutantMatches.Count
                ? pollutantMatches[i + 1].Index
                : tableContent.Length;

            var pollutantBlock = tableContent[blockStart..blockEnd];

            var pollutant = NormalizePollutant(pollutantMatch.Value);

            foreach (Match measurement in MeasurementRegex.Matches(pollutantBlock))
            {
                var value = decimal.Parse(
                    measurement.Groups["value"].Value.Replace(',', '.'),
                    CultureInfo.InvariantCulture);

                var unit = NormalizeUnit(
                    measurement.Groups["unit"].Value);

                int? exceedances = measurement.Groups["exceedances"].Success
                    ? int.Parse(
                        measurement.Groups["exceedances"].Value,
                        CultureInfo.InvariantCulture)
                    : null;

                yield return new ExtractedRegulatoryStandard(
                    Pollutant: pollutant,
                    CasNumber: null,
                    StandardType: standardType,
                    AveragingPeriod: NormalizeAveragingPeriod(
                        measurement.Groups["period"].Value),
                    Value: value,
                    Unit: unit,
                    AllowedExceedances: exceedances,
                    ComplianceDeadline: deadline,
                    SourceDocument: SourceDocument,
                    Annex: "Annex I",
                    Section: "Section 1",
                    Table: tableName);
            }
        }
    }

    private static string NormalizePollutant(string value)
    {
        return value.Trim().ToUpperInvariant() switch
        {
            "PM2,5" => "PM2,5",
            "PM10" => "PM10",
            "NITROGEN DIOXIDE (NO2)" => "Nitrogen dioxide (NO2)",
            "SULPHUR DIOXIDE (SO2)" => "Sulphur dioxide (SO2)",
            "BENZENE" => "Benzene",
            "CARBON MONOXIDE (CO)" => "Carbon monoxide (CO)",
            "LEAD (PB)" => "Lead (Pb)",
            "ARSENIC (AS)" => "Arsenic (As)",
            "CADMIUM (CD)" => "Cadmium (Cd)",
            "NICKEL (NI)" => "Nickel (Ni)",
            "BENZO(A)PYRENE" => "Benzo(a)pyrene",
            _ => value.Trim()
        };
    }

    private static string NormalizeAveragingPeriod(string value)
    {
        var normalized = Regex.Replace(value.Trim(), @"\s+", " ");

        return Regex.Replace(
            normalized,
            @"\s*\(\d+\)$",
            string.Empty);
    }

    private static string NormalizeUnit(string value)
    {
        return value.ToLowerInvariant() switch
        {
            "μg" or "µg" => "μg/m³",
            "mg" => "mg/m³",
            "ng" => "ng/m³",
            _ => value
        };
    }
}
