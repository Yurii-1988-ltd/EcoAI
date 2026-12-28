namespace EcoAI.Admin.Contracts;


public record RegulatoryStandardDto(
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
    string? Table,
    string? ProtectionObjective,
    int? AveragingPeriodYears,
    string? AdditionalCondition,
    DateTime ExtractedAtUtc,
    string ExtractionVersion
);
