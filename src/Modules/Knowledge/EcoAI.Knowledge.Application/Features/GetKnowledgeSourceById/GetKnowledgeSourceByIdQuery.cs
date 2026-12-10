
using EcoAI.Knowledge.Contracts.DTOs.Source;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.GetKnowledgeSourceById;

public sealed record GetKnowledgeSourceByIdQuery(Guid Id)
    : IQuery<KnowledgeSourceResponse>;
