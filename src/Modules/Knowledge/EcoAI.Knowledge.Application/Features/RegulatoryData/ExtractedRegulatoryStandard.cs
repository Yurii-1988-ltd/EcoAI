
namespace EcoAI.Knowledge.Application.Features.RegulatoryData;

public sealed record ExtractedRegulatoryStandard(
    string Pollutant,
    string? CasNumber,
    string StandardType,
    string AveragingPeriod,
    decimal Value,
    string Unit,
    int? AllowedExceedances,
    string? ComplianceDeadline,
    string SourceDocument,
    string Annex,
    string Section,
    string Table,
    string? ProtectionObjective = null,
    int? AveragingPeriodYears = null,
    string? AdditionalCondition = null);
