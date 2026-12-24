using System.Globalization;
using System.Text.RegularExpressions;
using EcoAI.Knowledge.Application.Features.RegulatoryData;

namespace EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;

internal sealed class EurLexAssessmentThresholdsParser
{
    private const string SourceDocument = "Directive (EU) 2024/2881";

    public IReadOnlyCollection<ExtractedRegulatoryStandard> Parse(
        string content)
    {
        var annexMatch = Regex.Match(
            content,
            @"ANNEX II\s+Assessment thresholds",
            RegexOptions.IgnoreCase);

        if (!annexMatch.Success)
            return [];

        var annexStart = annexMatch.Index;

        var annexEnd = content.IndexOf(
            "ANNEX III",
            annexStart,
            StringComparison.OrdinalIgnoreCase);

        if (annexEnd < 0)
            annexEnd = content.Length;

        var annex = content[annexStart..annexEnd];

        var section1Start = annex.IndexOf(
            "Section 1",
            StringComparison.OrdinalIgnoreCase);

        var section2Start = annex.IndexOf(
            "Section 2",
            StringComparison.OrdinalIgnoreCase);

        if (section1Start < 0 || section2Start < 0)
            return [];

        var section1 = annex[section1Start..section2Start];
        var section2 = annex[section2Start..];

        var results = new List<ExtractedRegulatoryStandard>();

        Add(
            results, section1, "PM2,5",
            "Annual mean", "μg/m³",
            "Protection of human health");

        Add(
            results, section1, "PM10",
            "Annual mean", "μg/m³",
            "Protection of human health");

        Add(
            results, section1, "Nitrogen dioxide (NO2)",
            "Annual mean", "μg/m³",
            "Protection of human health");

        Add(
            results, section1, "Sulphur dioxide (SO2)",
            "24-hour mean (99th percentile; 3 exceedance days per year)",
            "μg/m³",
            "Protection of human health",
            "99th percentile, i.e. 3 exceedance days per year.");

        Add(
            results, section1, "Benzene",
            "Annual mean", "μg/m³",
            "Protection of human health");

        Add(
            results, section1, "Carbon monoxide (CO)",
            "24-hour mean (99th percentile; 3 exceedance days per year)",
            "mg/m³",
            "Protection of human health",
            "99th percentile, i.e. 3 exceedance days per year.");

        Add(
            results, section1, "Lead (Pb)",
            "Annual mean", "μg/m³",
            "Protection of human health");

        Add(
            results, section1, "Arsenic (As)",
            "Annual mean", "ng/m³",
            "Protection of human health");

        Add(
            results, section1, "Cadmium (Cd)",
            "Annual mean", "ng/m³",
            "Protection of human health");

        Add(
            results, section1, "Nickel (Ni)",
            "Annual mean", "ng/m³",
            "Protection of human health");

        Add(
            results, section1, "Benzo(a)pyrene",
            "Annual mean", "ng/m³",
            "Protection of human health");

        Add(
            results, section1, "Ozone (O3)",
            "Maximum 8-hour mean", "μg/m³",
            "Protection of human health");

        Add(
            results, section2, "Sulphur dioxide (SO2)",
            "Average between 1 October and 31 March",
            "μg/m³",
            "Protection of vegetation and natural ecosystems");

        Add(
            results, section2, "Oxides of nitrogen (NOx)",
            "Annual mean", "μg/m³",
            "Protection of vegetation and natural ecosystems");

        return results;
    }

    private static void Add(
        ICollection<ExtractedRegulatoryStandard> results,
        string sectionContent,
        string pollutant,
        string averagingPeriod,
        string normalizedUnit,
        string protectionObjective,
        string? additionalCondition = null)
    {
        var match = Regex.Match(
            sectionContent,
            $@"{Regex.Escape(pollutant)}\s+(?<value>\d+(?:[.,]\d+)?)\s*(?<unit>[μµ]g/m3|mg/m3|ng/m3)",
            RegexOptions.IgnoreCase);

        if (!match.Success)
        {
            throw new InvalidOperationException(
                $"Assessment threshold not found for pollutant: {pollutant}");
        }

        var value = decimal.Parse(
            match.Groups["value"].Value.Replace(',', '.'),
            CultureInfo.InvariantCulture);

        var sectionNumber = sectionContent.Contains(
            "Section 1",
            StringComparison.OrdinalIgnoreCase)
            ? "Section 1"
            : "Section 2";

        var table = sectionNumber == "Section 1"
            ? "Assessment thresholds for health protection"
            : "Assessment thresholds for vegetation and natural ecosystems";

        results.Add(new ExtractedRegulatoryStandard(
            Pollutant: pollutant,
            CasNumber: null,
            StandardType: "Assessment threshold",
            AveragingPeriod: averagingPeriod,
            Value: value,
            Unit: normalizedUnit,
            AllowedExceedances: null,
            ComplianceDeadline: null,
            SourceDocument: SourceDocument,
            Annex: "Annex II",
            Section: sectionNumber,
            Table: table,
            ProtectionObjective: protectionObjective,
            AdditionalCondition: additionalCondition));
    }
}