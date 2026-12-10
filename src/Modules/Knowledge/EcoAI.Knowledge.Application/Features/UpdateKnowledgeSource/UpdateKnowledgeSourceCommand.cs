

using EcoAI.Knowledge.Domain.Enums;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.UpdateKnowledgeSource;

public sealed record UpdateKnowledgeSourceCommand(
    Guid Id,
    string Name,
    string BaseUrl,
    KnowledgeSourceType Type
) : ICommand;