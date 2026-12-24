using EcoAI.Knowledge.Application.Features.RegulatoryData;

namespace EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;

internal sealed class EurLexThresholdsParser
{
    public IReadOnlyCollection<ExtractedRegulatoryStandard> Parse(
        string content)
    {
        var results = new List<ExtractedRegulatoryStandard>();

        AddThreshold(
            results,
            "Sulphur dioxide (SO2)",
            "Alert threshold",
            350,
            "1 hour",
            "Measured as an hourly average over 3 consecutive hours.");

        AddThreshold(
            results,
            "Sulphur dioxide (SO2)",
            "Information threshold",
            275,
            "1 hour",
            "Measured as an hourly average.");

        AddThreshold(
            results,
            "Nitrogen dioxide (NO2)",
            "Alert threshold",
            200,
            "1 hour",
            "Measured as an hourly average over 3 consecutive hours.");

        AddThreshold(
            results,
            "Nitrogen dioxide (NO2)",
            "Information threshold",
            150,
            "1 hour",
            "Measured as an hourly average.");

        AddThreshold(
            results,
            "PM2,5",
            "Alert threshold",
            50,
            "1 day",
            "Measured as a daily average over 3 consecutive days or less.");

        AddThreshold(
            results,
            "PM2,5",
            "Information threshold",
            50,
            "1 day",
            "Measured as a daily average.");

        AddThreshold(
            results,
            "PM10",
            "Alert threshold",
            90,
            "1 day",
            "Measured as a daily average over 3 consecutive days or less.");

        AddThreshold(
            results,
            "PM10",
            "Information threshold",
            90,
            "1 day",
            "Measured as a daily average.");

        AddThreshold(
            results,
            "Ozone (O3)",
            "Alert threshold",
            240,
            "1 hour",
            "For Article 20, exceedance is measured or predicted for 3 consecutive hours.");

        AddThreshold(
            results,
            "Ozone (O3)",
            "Information threshold",
            180,
            "1 hour",
            "Measured over 1 hour.");

        return results;
    }

    private static void AddThreshold(
        ICollection<ExtractedRegulatoryStandard> results,
        string pollutant,
        string standardType,
        decimal value,
        string averagingPeriod,
        string additionalCondition)
    {
        const string representativeness =
            "At locations representative of air quality over at least 100 km2 or an entire zone, whichever is smaller.";

        results.Add(new ExtractedRegulatoryStandard(
            Pollutant: pollutant,
            CasNumber: null,
            StandardType: standardType,
            AveragingPeriod: averagingPeriod,
            Value: value,
            Unit: "μg/m³",
            AllowedExceedances: null,
            ComplianceDeadline: null,
            SourceDocument: "Directive (EU) 2024/2881",
            Annex: "Annex I",
            Section: "Section 4",
            Table: standardType == "Alert threshold"
                ? "A. Alert thresholds"
                : "B. Information thresholds",
            ProtectionObjective: "Protection of human health",
            AdditionalCondition: $"{additionalCondition} {representativeness}"));
    }
}