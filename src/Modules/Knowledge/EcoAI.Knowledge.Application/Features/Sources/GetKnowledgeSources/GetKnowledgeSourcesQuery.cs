using EcoAI.Knowledge.Contracts.DTOs.Source;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.Sources.GetKnowledgeSources;

public record GetKnowledgeSourcesQuery : IQuery<IReadOnlyList<KnowledgeSourceResponse>>;

