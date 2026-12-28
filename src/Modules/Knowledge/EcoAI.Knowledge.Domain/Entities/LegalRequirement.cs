
using EcoAI.Domain;

namespace EcoAI.Knowledge.Domain.Entities;

/// <summary>
/// Represents a legal requirement extracted from a regulatory document.
/// </summary>
public sealed class LegalRequirement : Entity
{
    private LegalRequirement()
    {
    }

    /// <summary>
    /// Gets the identifier of the source knowledge document.
    /// </summary>
    public Guid DocumentId { get; private set; }

    /// <summary>
    /// Gets the article identifier containing the legal requirement.
    /// </summary>
    public string Article { get; private set; } = null!;

    /// <summary>
    /// Gets the title of the article.
    /// </summary>
    public string Title { get; private set; } = null!;

    /// <summary>
    /// Gets the content of the legal requirement.
    /// </summary>
    public string Content { get; private set; } = null!;

    /// <summary>
    /// Gets the classification of the legal requirement.
    /// </summary>
    public string RequirementType { get; private set; } = null!;

    /// <summary>
    /// Gets the title or identifier of the source regulatory document.
    /// </summary>
    public string SourceDocument { get; private set; } = null!;

    /// <summary>
    /// Gets the related article, if specified.
    /// </summary>
    public string? RelatedArticle { get; private set; }

    /// <summary>
    /// Gets the related legal reference, if specified.
    /// </summary>
    public string? LegalReference { get; private set; }

    /// <summary>
    /// Gets the UTC date and time when the requirement was extracted.
    /// </summary>
    public DateTime ExtractedAtUtc { get; private set; }

    /// <summary>
    /// Gets the version of the extraction logic.
    /// </summary>
    public string ExtractionVersion { get; private set; } = null!;

    /// <summary>
    /// Creates a legal requirement extracted from a knowledge document.
    /// </summary>
    public static Result<LegalRequirement> Create(
        Guid documentId,
        string article,
        string title,
        string content,
        string requirementType,
        string sourceDocument,
        string? relatedArticle,
        string? legalReference,
        DateTime extractedAtUtc,
        string extractionVersion)
    {
        if (documentId == Guid.Empty)
            return Result.Failure<LegalRequirement>(
                Error.EmptyGuid());

        return Result.Success(new LegalRequirement
        {
            DocumentId = documentId,
            Article = article,
            Title = title,
            Content = content,
            RequirementType = requirementType,
            SourceDocument = sourceDocument,
            RelatedArticle = relatedArticle,
            LegalReference = legalReference,
            ExtractedAtUtc = extractedAtUtc,
            ExtractionVersion = extractionVersion
        });
    }
}
