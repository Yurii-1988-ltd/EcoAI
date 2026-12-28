

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetRegulatoryStandards;
/// <summary>
/// Represents a regulatory standard returned by the knowledge API.
/// </summary>
public sealed record RegulatoryStandardDto(
    Guid Id,
    Guid DocumentId,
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
    string? ProtectionObjective,
    int? AveragingPeriodYears,
    string? AdditionalCondition,
    DateTime ExtractedAtUtc,
    string ExtractionVersion);
