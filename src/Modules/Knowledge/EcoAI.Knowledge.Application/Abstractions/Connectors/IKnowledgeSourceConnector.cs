using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Knowledge.Domain.Enums;


namespace EcoAI.Knowledge.Application.Abstractions.Connectors;

public interface IKnowledgeSourceConnector
{
    KnowledgeSourceType SourceType { get; }

    Task<IReadOnlyList<DiscoveredKnowledgeDocument>> DiscoverAsync(
        string baseUrl,
        CancellationToken cancellationToken = default);
    bool CanHandle(KnowledgeSource source);
}
