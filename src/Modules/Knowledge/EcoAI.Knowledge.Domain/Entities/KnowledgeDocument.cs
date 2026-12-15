
using EcoAI.Domain;
using EcoAI.Knowledge.Domain.Errors;
using EcoAI.Knowledge.Domain.Events;

namespace EcoAI.Knowledge.Domain.Entities;

public sealed class KnowledgeDocument : Entity
{
    #region Properties

    public string Title { get; private set; } = string.Empty;
    public string? Content { get; private set; } 

    public string? Description { get; private set; }

    public string Source { get; private set; } = string.Empty;
    public string? ExternalDocumentId  { get; private set; }

    public string? ExternalUrl { get; private set; }

    public DateTime? PublishedAt { get; private set; }

    public DateTime? EffectiveFrom { get; private set; }

    public DateTime? EffectiveTo { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    #endregion

    #region Constructors

    private KnowledgeDocument()
    {
    }

    private KnowledgeDocument(
     string title,
     string source, 
     string? externalDocumentId,
     string? description,
     string? externalUrl,
     DateTime? publishedAt,
     DateTime? effectiveFrom,
     DateTime? effectiveTo)
    {
        Title = title;
        Source = source;
        ExternalDocumentId = externalDocumentId;
        Description = description;
        ExternalUrl = externalUrl;
        PublishedAt = publishedAt;
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        CreatedAtUtc = DateTime.UtcNow;
    }

    #endregion

    #region Factory Methods

    public static Result<KnowledgeDocument> Create(
        string title,
        string source,
        string? externalDocumentId = null,
        string? description = null,
        string? externalUrl = null,
        DateTime? publishedAt = null,
        DateTime? effectiveFrom = null,
        DateTime? effectiveTo = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            return KnowledgeErrors.Documents.InvalidTitle;

        if (string.IsNullOrWhiteSpace(source))
            return KnowledgeErrors.Documents.InvalidSource;

        if (effectiveFrom.HasValue &&
            effectiveTo.HasValue &&
            effectiveTo < effectiveFrom)
        {
            return KnowledgeErrors.Documents.InvalidEffectivePeriod;
        }

        var document = new KnowledgeDocument(
            title.Trim(),
            source.Trim(),
            externalDocumentId,
            description?.Trim(),
            externalUrl?.Trim(),
            publishedAt,
            effectiveFrom,
            effectiveTo);
        document.AddDomainEvent(new DocumentCreatedDomainEvent(document.Id, document.Title));

        return Result<KnowledgeDocument>.Success(document);
    }

    #endregion
    #region Update Methods
    public Result UpdateMetaData(
        string title,
        string source,
        string? externalDocumentId = null,
        string? description = null,
        string? externalUrl = null  )
    {
        if (string.IsNullOrWhiteSpace(title))
            return KnowledgeErrors.Documents.InvalidTitle;
        if (string.IsNullOrWhiteSpace(source))
            return KnowledgeErrors.Documents.InvalidSource;
        Title = title.Trim();
        Source = source.Trim();
        ExternalDocumentId = externalDocumentId;
        Description = description?.Trim();
        ExternalUrl = externalUrl?.Trim();
        return Result.Success();
    }
    public Result UpdateContent(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return KnowledgeErrors.Documents.EmptyDocumentContent;
        Content = content.Trim();
        return Result.Success();
    }
    public Result UpdateEffectivePeriod(DateTime? effectiveFrom, DateTime? effectiveTo)
    {
        if (effectiveFrom.HasValue &&
            effectiveTo.HasValue &&
            effectiveTo < effectiveFrom)
        {
            return KnowledgeErrors.Documents.InvalidEffectivePeriod;
        }
        EffectiveFrom = effectiveFrom;
        EffectiveTo = effectiveTo;
        return Result.Success();
    }
    public Result UpdateCatalogMetadata(
       string title,
       string externalDocumentId,
       string? externalUrl = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            return KnowledgeErrors.Documents.InvalidTitle;

        if (string.IsNullOrWhiteSpace(externalDocumentId))
            return KnowledgeErrors.Documents.InvalidExternalDocumentId;

        Title = title.Trim();
        ExternalDocumentId = externalDocumentId.Trim();
        ExternalUrl = externalUrl?.Trim();

        return Result.Success();
    }
    #endregion
}
