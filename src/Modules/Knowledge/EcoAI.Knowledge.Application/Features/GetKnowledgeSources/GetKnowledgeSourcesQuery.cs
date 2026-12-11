

using EcoAI.Knowledge.Contracts.DTOs.Source;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.GetKnowledgeSources;

public record GetKnowledgeSourcesQuery : IQuery<IReadOnlyList<KnowledgeSourceResponse>>;

