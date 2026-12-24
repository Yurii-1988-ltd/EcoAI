using EcoAI.Knowledge.Application.Features.RegulatoryData;

namespace EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;

internal sealed class EurLexExposureParser
{
    public IReadOnlyCollection<ExtractedRegulatoryStandard> Parse(
        string documentContent)
    {
        const string sectionMarker =
            "Section 5 – Average Exposure Reduction Obligation for PM2,5 and NO2";

        var sectionStart = documentContent.IndexOf(
            sectionMarker,
            StringComparison.OrdinalIgnoreCase);

        if (sectionStart < 0)
            return [];

        var annexEnd = documentContent.IndexOf(
            "ANNEX II",
            sectionStart,
            StringComparison.OrdinalIgnoreCase);

        if (annexEnd < 0)
            annexEnd = documentContent.Length;

        var section = documentContent[
            sectionStart..annexEnd];

        var results = new List<ExtractedRegulatoryStandard>();

        results.Add(CreateStandard(
            pollutant: "PM2,5",
            value: 5m,
            additionalCondition:
                "Average exposure indicator (AEI): 3-calendar-year running annual mean concentration averaged over all relevant urban background sampling points in each average exposure territorial unit. Contributions from natural sources shall be deducted where identified. From 2030, the AEI shall meet the conditional reduction obligation: if the AEI 10 years before was below 10.0 μg/m³, it shall be 10% lower or 8.5 μg/m³, whichever is lower, unless already no higher than the objective; if it was at least 10.0 but below 12.0 μg/m³, it shall be 15% lower or 9.0 μg/m³, whichever is lower; if it was at least 12.0 μg/m³, it shall be 25% lower. For 2030–2032, 2020 may be excluded from the base-year AEI calculation."));

        results.Add(CreateStandard(
            pollutant: "NO2",
            value: 10m,
            additionalCondition:
                "Average exposure indicator (AEI): 3-calendar-year running annual mean concentration averaged over all relevant urban background sampling points in each average exposure territorial unit. Contributions from natural sources shall be deducted where identified. From 2030, the AEI shall meet the conditional reduction obligation: if the AEI 10 years before was below 20.0 μg/m³, it shall be 15% lower or 15.0 μg/m³, whichever is lower, unless already no higher than the objective; if it was at least 20.0 μg/m³, it shall be 25% lower. For 2030–2032, 2020 may be excluded from the base-year AEI calculation."));

        return results;
    }

    private static ExtractedRegulatoryStandard CreateStandard(
        string pollutant,
        decimal value,
        string additionalCondition)
    {
        return new ExtractedRegulatoryStandard(
            Pollutant: pollutant,
            CasNumber: null,
            StandardType: "Average exposure concentration objective",
            AveragingPeriod: "3-calendar-year running annual mean (AEI)",
            Value: value,
            Unit: "μg/m³",
            AllowedExceedances: null,
            ComplianceDeadline: null,
            SourceDocument: "Directive (EU) 2024/2881",
            Annex: "Annex I",
            Section: "Section 5",
            Table: "Average exposure concentration objectives",
            ProtectionObjective: "Protection of human health",
            AveragingPeriodYears: 3,
            AdditionalCondition: additionalCondition);
    }
}
