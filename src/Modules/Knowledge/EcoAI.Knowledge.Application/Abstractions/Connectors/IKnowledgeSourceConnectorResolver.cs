
using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Application.Abstractions.Connectors;

public interface IKnowledgeSourceConnectorResolver
{
    IKnowledgeSourceConnector GetConnector(KnowledgeSource source);
}
