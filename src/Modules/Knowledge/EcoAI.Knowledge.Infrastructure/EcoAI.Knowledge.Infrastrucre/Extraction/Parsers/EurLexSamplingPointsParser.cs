using EcoAI.Knowledge.Application.Features.RegulatoryData;
using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Globalization;
using System.Text.RegularExpressions;

namespace EcoAI.Knowledge.Infrastructure.Extraction.Parsers;

internal sealed class EurLexSamplingPointsParser
{
    private const string SourceDocument = "Directive (EU) 2024/2881";
    private const string MeasurementType = "Fixed measurement";
    private const string Annex = "Annex III";
    private const string Section = "Section A";
    private const string Point = "A.1";

    private const string OzonePollutantGroup = "Ozone (O3)";

    private const string OzoneCondition =
        "At least one sampling point in areas where population exposure to the highest ozone concentrations is likely. " +
        "In agglomerations, at least 50% of sampling points shall be in suburban areas.";

    private static readonly string[] PollutantGroups =
    [
        "NO2, SO2, CO, benzene",
        "PM10",
        "PM2,5",
        "Pb, Cd, As, Ni in PM10",
        "Benzo(a)pyrene in PM10"
    ];

    private static readonly Regex PopulationRangeRegex = new(
        @"(?<!\d)(?<min>\d{1,3}(?: \d{3})*|\d+)\s*[-–]\s*(?<max>\d{1,3}(?: \d{3})*|\d+)(?!\d)|(?<!\d)(?<minOpen>\d{1,3}(?: \d{3})*|\d+)\s*\+",
        RegexOptions.Compiled);

    private static readonly Regex OzonePopulationRegex = new(
     @"(?<!\d)<\s*(?<population>\d{1,3}(?: \d{3})*|\d+)(?!\d)",
     RegexOptions.Compiled);

    private static readonly Regex NumberRegex = new(
        @"\d+",
        RegexOptions.Compiled);

    private static readonly Regex OzoneAdditionalRuleRegex = new(
        @"(?:≥|>=|\?|⩾)\s*3\s*750\s+1\s+additional\s+sampling\s+point\s+per\s+[\d\s]+\s+million\s+inhabitants",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private readonly ILogger<EurLexSamplingPointsParser> _logger;

    public EurLexSamplingPointsParser(
        ILogger<EurLexSamplingPointsParser>? logger = null)
    {
        _logger = logger ?? NullLogger<EurLexSamplingPointsParser>.Instance;
    }

    private sealed record PopulationTableSpec(
        string TableName,
        string StartMarker,
        string? EndMarker,
        int? ReductionPercentage);

    private sealed record OzoneTableSpec(
        string TableName,
        string StartMarker,
        string? EndMarker,
        int? ReductionPercentage,
        string AdditionalRule);

    private static readonly PopulationTableSpec[] PopulationTables =
    [
        new("Table 1", "Table 1", "Table 2", null),
        new("Table 3", "Table 3", "Table 4", 50)
    ];

    private static readonly OzoneTableSpec[] OzoneTables =
    [
        new(
            "Table 2",
            "Table 2",
            "Table 3",
            null,
            "1 additional sampling point per 2 million inhabitants"),

        new(
            "Table 4",
            "Table 4",
            "For each zone",
            50,
            "1 additional sampling point per 4 million inhabitants")
    ];

    public IReadOnlyCollection<ExtractedSamplingPointRequirement> Parse(
        string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);

        var results = new List<ExtractedSamplingPointRequirement>();

        var normalizedContent = NormalizeContent(content);
        var annexContent = ExtractAnnex(normalizedContent);

        if (string.IsNullOrWhiteSpace(annexContent))
        {
            _logger.LogWarning(
                "Annex III Section A (A.1) marker was not found in {SourceDocument} content.",
                SourceDocument);
            return results;
        }

        foreach (var spec in PopulationTables)
        {
            ParsePopulationTable(annexContent, spec, results);
        }

        foreach (var spec in OzoneTables)
        {
            ParseOzoneTable(annexContent, spec, results);
        }

        return results;
    }

    private void ParsePopulationTable(
        string content,
        PopulationTableSpec spec,
        List<ExtractedSamplingPointRequirement> results)
    {
        var tableContent = ExtractSection(
            content,
            spec.TableName,
            spec.StartMarker,
            spec.EndMarker);

        if (string.IsNullOrWhiteSpace(tableContent))
        {
            _logger.LogWarning(
                "Section for {TableName} was not found or is empty.",
                spec.TableName);
            return;
        }

        var matches = PopulationRangeRegex.Matches(tableContent);
        var skippedRows = 0;

        for (var i = 0; i < matches.Count; i++)
        {
            var match = matches[i];
            var isOpenEnded = match.Groups["minOpen"].Success;

            var min = isOpenEnded
                ? ParseNumber(match.Groups["minOpen"].ValueSpan)
                : ParseNumber(match.Groups["min"].ValueSpan);

            int? max = isOpenEnded
                ? null
                : ParseNumber(match.Groups["max"].ValueSpan);

            var rowStart = match.Index + match.Length;
            var rowEnd = i + 1 < matches.Count
                ? matches[i + 1].Index
                : tableContent.Length;

            var rowContent = tableContent[rowStart..rowEnd];
            var values = ExtractRowValues(rowContent, PollutantGroups.Length);

            if (values.Length != PollutantGroups.Length)
            {
                skippedRows++;
                _logger.LogWarning(
                    "Skipped {TableName} row {Min}-{Max} thousand: expected {Expected} values, found {Actual}.",
                    spec.TableName,
                    min,
                    max?.ToString(CultureInfo.InvariantCulture) ?? "+",
                    PollutantGroups.Length,
                    values.Length);
                continue;
            }

            var populationRange = isOpenEnded
                ? $"{min} thousand and above"
                : $"{min}–{max} thousand";

            for (var j = 0; j < PollutantGroups.Length; j++)
            {
                results.Add(CreateRequirement(
                    pollutantGroup: PollutantGroups[j],
                    populationRange: populationRange,
                    minPopulation: min,
                    maxPopulation: max,
                    minPoints: values[j],
                    reductionPercentage: spec.ReductionPercentage,
                    table: spec.TableName));
            }
        }

        if (skippedRows > 0)
        {
            _logger.LogInformation(
                "{TableName} finished with {SkippedRows} skipped rows.",
                spec.TableName,
                skippedRows);
        }
    }

    private void ParseOzoneTable(
        string content,
        OzoneTableSpec spec,
        List<ExtractedSamplingPointRequirement> results)
    {
        var tableContent = ExtractSection(
            content,
            spec.TableName,
            spec.StartMarker,
            spec.EndMarker);

        if (string.IsNullOrWhiteSpace(tableContent))
        {
            _logger.LogWarning(
                "Section for {TableName} was not found or is empty.",
                spec.TableName);
            return;
        }

        // Single pass O(N) instead of re-running Matches() on every iteration.
        var matches = OzonePopulationRegex.Matches(tableContent);
        var skippedRows = 0;

        for (var i = 0; i < matches.Count; i++)
        {
            var match = matches[i];
            var population = ParseNumber(match.Groups["population"].ValueSpan);

            var rowStart = match.Index + match.Length;
            var rowEnd = i + 1 < matches.Count
                ? matches[i + 1].Index
                : tableContent.Length;

            var rowContent = tableContent[rowStart..rowEnd];
            var pointsMatch = NumberRegex.Match(rowContent);

            if (!pointsMatch.Success)
            {
                skippedRows++;
                _logger.LogWarning(
                    "Skipped {TableName} ozone row <{Population} thousand: no sampling point count found.",
                    spec.TableName,
                    population);
                continue;
            }

            var points = int.Parse(
                pointsMatch.Value,
                CultureInfo.InvariantCulture);

            results.Add(CreateRequirement(
                pollutantGroup: OzonePollutantGroup,
                populationRange: $"Less than {population} thousand",
                minPopulation: null,
                maxPopulation: population,
                minPoints: points,
                reductionPercentage: spec.ReductionPercentage,
                table: spec.TableName,
                additionalCondition: OzoneCondition));
        }

        if (OzoneAdditionalRuleRegex.IsMatch(tableContent))
        {
            results.Add(CreateRequirement(
                pollutantGroup: OzonePollutantGroup,
                populationRange: "3,750 thousand and above",
                minPopulation: 3750,
                maxPopulation: null,
                minPoints: null,
                reductionPercentage: spec.ReductionPercentage,
                table: spec.TableName,
                additionalRule: spec.AdditionalRule,
                additionalCondition: OzoneCondition));
        }
        else
        {
            _logger.LogWarning(
                "{TableName} additional rule (>= 3 750) did not match; open-ended ozone row was not emitted.",
                spec.TableName);
        }

        if (skippedRows > 0)
        {
            _logger.LogInformation(
                "{TableName} ozone finished with {SkippedRows} skipped rows.",
                spec.TableName,
                skippedRows);
        }
    }

    private static int[] ExtractRowValues(
    string rowContent,
    int expectedCount)
    {
        var matches = NumberRegex.Matches(rowContent);

        if (matches.Count < expectedCount)
            return [];

        var values = new List<int>(expectedCount);

        foreach (Match match in matches)
        {
            if (!int.TryParse(
                    match.Value,
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out var value))
            {
                continue;
            }

            values.Add(value);

            if (values.Count == expectedCount)
                break;
        }

        return values.Count == expectedCount
            ? values.ToArray()
            : [];
    }

    private static ExtractedSamplingPointRequirement CreateRequirement(
        string pollutantGroup,
        string populationRange,
        int? minPopulation,
        int? maxPopulation,
        int? minPoints,
        int? reductionPercentage,
        string table,
        string? additionalRule = null,
        string? additionalCondition = null)
    {
        return new ExtractedSamplingPointRequirement(
            MeasurementType: MeasurementType,
            PollutantGroup: pollutantGroup,
            PopulationRange: populationRange,
            MinimumPopulationThousands: minPopulation,
            MaximumPopulationThousands: maxPopulation,
            MinimumSamplingPoints: minPoints,
            ReductionPercentage: reductionPercentage,
            AdditionalSamplingPointRule: additionalRule,
            SourceDocument: SourceDocument,
            Annex: Annex,
            Section: Section,
            Point: Point,
            Table: table,
            AdditionalCondition: additionalCondition);
    }

    private static string ExtractAnnex(string content)
    {
        const string startPattern =
            @"ANNEX\s+III\s+Minimum\s+numbers\s+of\s+sampling\s+points\s+for\s+fixed\s+measurement";

        var startMatch = Regex.Match(
            content,
            startPattern,
            RegexOptions.IgnoreCase);

        if (!startMatch.Success)
            return string.Empty;

        var endIndex = FindMarkerIndex(
            content,
            "ANNEX IV",
            startMatch.Index);

        return endIndex < 0
            ? content[startMatch.Index..]
            : content[startMatch.Index..endIndex];
    }

    private string? ExtractSection(
     string content,
     string tableName,
     string startMarker,
     string? endMarker)
    {
        var start = FindMarkerIndex(content, startMarker, 0);

        if (start < 0)
        {
            _logger.LogWarning(
                "Start marker '{StartMarker}' for {TableName} was not found.",
                startMarker,
                tableName);

            return null;
        }

        var sectionStart = start + startMarker.Length;

        if (string.IsNullOrWhiteSpace(endMarker))
            return content[sectionStart..];

        var end = FindMarkerIndex(content, endMarker, sectionStart);

        if (end < 0)
        {
            _logger.LogWarning(
                "End marker '{EndMarker}' for {TableName} was not found.",
                endMarker,
                tableName);

            return content[sectionStart..];
        }

        return content[sectionStart..end];
    }

    private static int FindMarkerIndex(
      string content,
      string marker,
      int startFrom)
    {
        if (startFrom < 0 || startFrom >= content.Length)
            return -1;

        var parts = Regex.Split(marker.Trim(), @"\s+");

        var pattern = $@"(?<![\p{{L}}\p{{N}}]){string.Join(@"\s+", parts.Select(Regex.Escape))}(?![\p{{L}}\p{{N}}])";

        var regex = new Regex(
            pattern,
            RegexOptions.IgnoreCase | RegexOptions.Compiled,
            TimeSpan.FromSeconds(2));

        var match = regex.Match(
            content,
            startFrom,
            content.Length - startFrom);

        return match.Success ? match.Index : -1;
    }

    private static string NormalizeContent(string content)
    {
        return content
            .Replace('\u00A0', ' ')
            .Replace('\u2009', ' ')
            .Replace('\u202F', ' ')
            .Replace("\r\n", "\n")
            .Replace('\r', '\n');
    }

    private static int ParseNumber(ReadOnlySpan<char> value)
    {
        Span<char> buffer = stackalloc char[value.Length];
        var length = 0;

        foreach (var ch in value)
        {
            if (char.IsAsciiDigit(ch))
                buffer[length++] = ch;
        }

        return int.Parse(
            buffer[..length],
            CultureInfo.InvariantCulture);
    }
}