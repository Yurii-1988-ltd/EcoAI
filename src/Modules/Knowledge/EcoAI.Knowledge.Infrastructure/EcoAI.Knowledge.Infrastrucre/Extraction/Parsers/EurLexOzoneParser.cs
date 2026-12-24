using EcoAI.Knowledge.Application.Features.RegulatoryData;
using System.Globalization;
using System.Text.RegularExpressions;

namespace EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;

public sealed class EurLexOzoneParser
{
    private const string SourceDocument = "Directive (EU) 2024/2881";

    private const RegexOptions Options =
        RegexOptions.IgnoreCase |
        RegexOptions.CultureInvariant |
        RegexOptions.Singleline;

    public IReadOnlyCollection<ExtractedRegulatoryStandard> Parse(
        string documentContent)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentContent);

        var section = ExtractSection(documentContent);

        if (string.IsNullOrWhiteSpace(section))
            return [];

        var normalized = NormalizeText(section);

        var results = new List<ExtractedRegulatoryStandard>();

        ParseHumanHealthTarget(normalized, results);
        ParseVegetationTarget(normalized, results);
        ParseHumanHealthLongTermObjective(normalized, results);
        ParseVegetationLongTermObjective(normalized, results);

        return results;
    }

    private static string ExtractSection(string content)
    {
        var start = Regex.Match(
            content,
            @"Section\s+2\s*[–-]\s*Ozone\s+target\s+values",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        if (!start.Success)
            return string.Empty;

        var end = Regex.Match(
            content[(start.Index + start.Length)..],
            @"Section\s+3\s*[–-]",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        var sectionStart = start.Index;

        var sectionEnd = end.Success
            ? sectionStart + start.Length + end.Index
            : content.Length;

        return content[sectionStart..sectionEnd];
    }

    private static string NormalizeText(string content)
    {
        return Regex.Replace(
            content.Replace("|", " "),
            @"\s+",
            " ").Trim();
    }

    private static void ParseHumanHealthTarget(
        string content,
        ICollection<ExtractedRegulatoryStandard> results)
    {
        var match = Regex.Match(
            content,
            @"Protection of human health\s+" +
            @"Maximum daily 8-hour mean(?:\s*\(\d+\))?\s+" +
            @"(?<value>\d+(?:[.,]\d+)?)\s*(?:μg|µg)/m[³3]\s+" +
            @"not to be exceeded on more than\s+" +
            @"(?<exceedances>\d+)\s+days per calendar year\s+" +
            @"averaged over\s+(?<years>\d+)\s+years",
            Options);

        if (!match.Success)
            return;

        results.Add(CreateStandard(
            standardType: "Target value",
            averagingPeriod: "Maximum daily 8-hour mean",
            value: ParseValue(match.Groups["value"].Value),
            unit: "μg/m³",
            protectionObjective: "Protection of human health",
            averagingPeriodYears: ParseInt(match.Groups["years"].Value),
            allowedExceedances: ParseInt(match.Groups["exceedances"].Value),
            additionalCondition: null,
            deadline: null,
            table: "B. Ozone target values"));
    }

    private static void ParseVegetationTarget(
        string content,
        ICollection<ExtractedRegulatoryStandard> results)
    {
        var match = Regex.Match(
            content,
            @"Protection of vegetation\s+" +
            @"May to July\s+" +
            @"AOT40\s*\(calculated from 1-hour values\)\s+" +
            @"(?<value>[\d\s]+)\s*(?:μg|µg)/m[³3]\s*[×x]\s*h\s+" +
            @"averaged over\s+(?<years>\d+)\s+years",
            Options);

        if (!match.Success)
            return;

        results.Add(CreateStandard(
            standardType: "Target value",
            averagingPeriod: "May to July; AOT40",
            value: ParseValue(match.Groups["value"].Value),
            unit: "μg/m³ × h",
            protectionObjective: "Protection of vegetation",
            averagingPeriodYears: ParseInt(match.Groups["years"].Value),
            allowedExceedances: null,
            additionalCondition: "Calculated from 1-hour values",
            deadline: null,
            table: "B. Ozone target values"));
    }

    private static void ParseHumanHealthLongTermObjective(
        string content,
        ICollection<ExtractedRegulatoryStandard> results)
    {
        var match = Regex.Match(
            content,
            @"Protection of human health\s+" +
            @"Maximum daily 8-hour mean within a calendar year\s+" +
            @"(?<value>\d+(?:[.,]\d+)?)\s*(?:μg|µg)/m[³3]\s+" +
            @"not to be exceeded on more than\s+" +
            @"(?<exceedances>\d+)\s+days per calendar year\s+" +
            @"\((?<condition>99th percentile)\)",
            Options);

        if (!match.Success)
            return;

        results.Add(CreateStandard(
            standardType: "Long-term objective",
            averagingPeriod: "Maximum daily 8-hour mean within a calendar year",
            value: ParseValue(match.Groups["value"].Value),
            unit: "μg/m³",
            protectionObjective: "Protection of human health",
            averagingPeriodYears: null,
            allowedExceedances: ParseInt(match.Groups["exceedances"].Value),
            additionalCondition: match.Groups["condition"].Value,
            deadline: "1 January 2050",
            table: "C. Long-term objectives"));
    }

    private static void ParseVegetationLongTermObjective(
        string content,
        ICollection<ExtractedRegulatoryStandard> results)
    {
        var match = Regex.Match(
            content,
            @"Protection of vegetation\s+" +
            @"May to July\s+" +
            @"AOT40\s*\(calculated from 1\s*h values\)\s+" +
            @"(?<value>[\d\s]+)\s*(?:μg|µg)/m[³3]\s*[×x]\s*h",
            Options);

        if (!match.Success)
            return;

        results.Add(CreateStandard(
            standardType: "Long-term objective",
            averagingPeriod: "May to July; AOT40",
            value: ParseValue(match.Groups["value"].Value),
            unit: "μg/m³ × h",
            protectionObjective: "Protection of vegetation",
            averagingPeriodYears: null,
            allowedExceedances: null,
            additionalCondition: "Calculated from 1-hour values",
            deadline: "1 January 2050",
            table: "C. Long-term objectives"));
    }

    private static ExtractedRegulatoryStandard CreateStandard(
        string standardType,
        string averagingPeriod,
        decimal value,
        string unit,
        string protectionObjective,
        int? averagingPeriodYears,
        int? allowedExceedances,
        string? additionalCondition,
        string? deadline,
        string table)
    {
        return new ExtractedRegulatoryStandard(
            Pollutant: "Ozone (O3)",
            CasNumber: null,
            StandardType: standardType,
            AveragingPeriod: averagingPeriod,
            Value: value,
            Unit: unit,
            AllowedExceedances: allowedExceedances,
            ComplianceDeadline: deadline,
            SourceDocument: SourceDocument,
            Annex: "Annex I",
            Section: "Section 2",
            Table: table,
            ProtectionObjective: protectionObjective,
            AveragingPeriodYears: averagingPeriodYears,
            AdditionalCondition: additionalCondition);
    }

    private static decimal ParseValue(string value)
    {
        return decimal.Parse(
            value.Replace(" ", "").Replace(',', '.'),
            CultureInfo.InvariantCulture);
    }

    private static int ParseInt(string value)
    {
        return int.Parse(value, CultureInfo.InvariantCulture);
    }
}
