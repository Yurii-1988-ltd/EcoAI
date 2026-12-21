
namespace EcoAI.Knowledge.Application.Abstractions.Connectors;

public sealed record DiscoveredKnowledgeDocument(
    string Title,
    string Url,
    DateTime? PublishedAt,
    DateTime? EffectiveFrom,
    DateTime? EffectiveTo,
    string? ExternalDocumentId = null);
