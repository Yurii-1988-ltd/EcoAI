

namespace EcoAI.Knowledge.Application.Features.LegalRequirements;

/// <summary>
/// Represents a legal requirement extracted from a regulatory document.
/// </summary>
public sealed record ExtractedLegalRequirement(
    string Article,
    string Title,
    string Content,
    string RequirementType,
    string SourceDocument,
    string? RelatedArticle = null,
    string? LegalReference = null);