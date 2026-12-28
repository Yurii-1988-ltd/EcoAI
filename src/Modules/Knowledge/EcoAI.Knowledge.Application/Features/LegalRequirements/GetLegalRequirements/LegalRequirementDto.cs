
namespace EcoAI.Knowledge.Application.Features.LegalRequirements.GetLegalRequirements;

/// <summary>
/// Represents a legal requirement retrieved from a regulatory document.
/// </summary>
public sealed record LegalRequirementDto(
    Guid Id,
    Guid DocumentId,
    string Article,
    string Title,
    string Content,
    string RequirementType,
    string SourceDocument,
    string? RelatedArticle,
    string? LegalReference,
    DateTime ExtractedAtUtc,
    string ExtractionVersion);