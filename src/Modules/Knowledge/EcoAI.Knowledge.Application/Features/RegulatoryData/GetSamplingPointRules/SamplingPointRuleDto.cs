
namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetSamplingPointRules;
/// <summary>
/// Represents a sampling point rule.
/// </summary>
public sealed record SamplingPointRuleDto(
    Guid Id,
    Guid DocumentId,
    string RuleType,
    string Description,
    string? PollutantGroup,
    string? LocationType,
    string SourceDocument,
    string Annex,
    string Section,
    string Point,
    string? AdditionalCondition,
    DateTime ExtractedAtUtc,
    string ExtractionVersion);
