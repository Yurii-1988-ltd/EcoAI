
using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Infrastrucre.Connectors;

internal sealed class KnowledgeSourceConnectorResolver(
    IEnumerable<IKnowledgeSourceConnector> connectors)
    : IKnowledgeSourceConnectorResolver
{
    public IKnowledgeSourceConnector GetConnector(KnowledgeSource source)
    {
        var connector = connectors.FirstOrDefault(
            connector => connector.CanHandle(source));

        return connector ?? throw new NotSupportedException(
            $"No connector found for source: {source.BaseUrl}");
    }
}