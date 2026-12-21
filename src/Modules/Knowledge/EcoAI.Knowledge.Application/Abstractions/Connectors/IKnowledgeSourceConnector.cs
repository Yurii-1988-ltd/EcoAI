
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Knowledge.Domain.Enums;

namespace EcoAI.Knowledge.Application.Abstractions.Connectors;

public interface IKnowledgeSourceConnector
{
    KnowledgeSourceType SourceType { get; }

    bool CanHandle(KnowledgeSource source);

    Task<IReadOnlyList<DiscoveredKnowledgeDocument>> DiscoverAsync(
        string baseUrl,
        CancellationToken cancellationToken = default);
}
