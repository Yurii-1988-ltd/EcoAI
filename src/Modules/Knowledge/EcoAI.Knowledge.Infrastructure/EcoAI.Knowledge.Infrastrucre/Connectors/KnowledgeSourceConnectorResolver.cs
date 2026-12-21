using EcoAI.Knowledge.Application.Abstractions.Connectors;
using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Infrastrucre.Connectors;

internal sealed class KnowledgeSourceConnectorResolver(
    IEnumerable<IKnowledgeSourceConnector> connectors)
    : IKnowledgeSourceConnectorResolver
{
    public IKnowledgeSourceConnector GetConnector(KnowledgeSource source)
    {
        if (TryGetConnector(source, out var connector))
            return connector;

        throw new NotSupportedException(
            $"No connector found for source: {source.BaseUrl}");
    }

    public bool TryGetConnector(
        KnowledgeSource source,
        out IKnowledgeSourceConnector? connector)
    {
        connector = connectors.FirstOrDefault(
            x => x.CanHandle(source));

        return connector is not null;
    }
}