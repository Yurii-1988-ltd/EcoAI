using EcoAI.Domain;
using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Application.Mapping;

/// <summary>
/// Maps extracted regulatory standards to domain entities.
/// </summary>
internal static class RegulatoryStandardMapper
{
    private const string ExtractionVersion = "1.0";

    /// <summary>
    /// Maps extracted regulatory standards to domain entities.
    /// </summary>
    /// <param name="standards">The extracted regulatory standards.</param>
    /// <param name="documentId">The source document identifier.</param>
    /// <param name="extractedAtUtc">The UTC extraction timestamp.</param>
    /// <returns>A result containing the mapped entities or an error.</returns>
    public static Result<IReadOnlyCollection<RegulatoryStandard>> Map(
        IEnumerable<ExtractedRegulatoryStandard> standards,
        Guid documentId,
        DateTime extractedAtUtc)
    {
        var entities = new List<RegulatoryStandard>();

        foreach (var standard in standards)
        {
            var result = RegulatoryStandard.Create(
                documentId: documentId,
                pollutant: standard.Pollutant,
                casNumber: standard.CasNumber,
                standardType: standard.StandardType,
                averagingPeriod: standard.AveragingPeriod,
                value: standard.Value,
                unit: standard.Unit,
                allowedExceedances: standard.AllowedExceedances,
                complianceDeadline: standard.ComplianceDeadline,
                sourceDocument: standard.SourceDocument,
                annex: standard.Annex,
                section: standard.Section,
                table: standard.Table,
                protectionObjective: standard.ProtectionObjective,
                averagingPeriodYears: standard.AveragingPeriodYears,
                additionalCondition: standard.AdditionalCondition,
                extractedAtUtc: extractedAtUtc,
                extractionVersion: ExtractionVersion);

            if (result.IsFailure)
            {
                return Result.Failure<IReadOnlyCollection<RegulatoryStandard>>(
                    result.Error);
            }

            entities.Add(result.Value);
        }

        return Result.Success<IReadOnlyCollection<RegulatoryStandard>>(
            entities);
    }
}