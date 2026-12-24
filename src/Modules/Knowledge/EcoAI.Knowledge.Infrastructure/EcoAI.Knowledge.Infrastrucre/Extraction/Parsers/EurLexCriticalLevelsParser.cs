
using EcoAI.Knowledge.Application.Features.RegulatoryData;
using System.Globalization;
using System.Text.RegularExpressions;

namespace EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;

internal sealed class EurLexCriticalLevelsParser
{
    private const string SourceDocument = "Directive (EU) 2024/2881";

    private const string ProtectionObjective =
        "Protection of vegetation and natural ecosystems";

    private static readonly Regex SectionRegex = new(
        @"Section\s+3\s*[–-]\s*Critical\s+levels\s+for\s+the\s+protection\s+of\s+vegetation\s+and\s+natural\s+ecosystems(?<content>.*?)Section\s+4\s*[–-]",
        RegexOptions.IgnoreCase |
        RegexOptions.Singleline |
        RegexOptions.CultureInvariant);

    private static readonly Regex SulphurDioxideRegex = new(
        @"Sulphur dioxide\s*\(SO2\)\s+" +
        @"Calendar year and winter\s*" +
        @"\(1 October to 31 March\)\s+" +
        @"(?<value>\d+(?:[.,]\d+)?)\s*(?:μg|µg)/m[³3]",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Regex NitrogenOxidesRegex = new(
        @"Oxides of nitrogen\s*\(NOx\)\s+" +
        @"Calendar year\s+" +
        @"(?<value>\d+(?:[.,]\d+)?)\s*(?:μg|µg)/m[³3]",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public IReadOnlyCollection<ExtractedRegulatoryStandard> Parse(
        string documentContent)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(documentContent);

        var sectionMatch = SectionRegex.Match(documentContent);

        if (!sectionMatch.Success)
            return [];

        var sectionContent = Regex.Replace(
            sectionMatch.Groups["content"].Value.Replace("|", " "),
            @"\s+",
            " ").Trim();

        var results = new List<ExtractedRegulatoryStandard>();

        AddStandard(
            sectionContent,
            SulphurDioxideRegex,
            "Sulphur dioxide (SO2)",
            "Calendar year and winter (1 October to 31 March)",
            results);

        AddStandard(
            sectionContent,
            NitrogenOxidesRegex,
            "Oxides of nitrogen (NOx)",
            "Calendar year",
            results);

        return results;
    }

    private static void AddStandard(
        string content,
        Regex regex,
        string pollutant,
        string averagingPeriod,
        ICollection<ExtractedRegulatoryStandard> results)
    {
        var match = regex.Match(content);

        if (!match.Success)
            return;

        var value = decimal.Parse(
            match.Groups["value"].Value.Replace(',', '.'),
            CultureInfo.InvariantCulture);

        results.Add(new ExtractedRegulatoryStandard(
            Pollutant: pollutant,
            CasNumber: null,
            StandardType: "Critical level",
            AveragingPeriod: averagingPeriod,
            Value: value,
            Unit: "μg/m³",
            AllowedExceedances: null,
            ComplianceDeadline: null,
            SourceDocument: SourceDocument,
            Annex: "Annex I",
            Section: "Section 3",
            Table: "Critical levels",
            ProtectionObjective: ProtectionObjective,
            AveragingPeriodYears: null,
            AdditionalCondition: null));
    }
}