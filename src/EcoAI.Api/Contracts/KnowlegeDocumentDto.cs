namespace EcoAI.Api.Contracts;

public record KnowledgeDocumentDto(Guid Id,
    string Title,
    string Source,
    string? ExternalDocumentId,
    string? Description,
    string? ExternalUrl,
    bool HasContent,
    DateTime CreatedAtUtc
);

