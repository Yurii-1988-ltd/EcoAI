

using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Knowledge.Domain.Enums;
using EcoAI.Shared.CQRS;


namespace EcoAI.Knowledge.Application.Features.CreateKnowledgeSource;

public sealed record CreateKnowledgeSourceCommand(
    string Name,
    string BaseUrl,
    KnowledgeSourceType Type
) : ICommand<Guid>;