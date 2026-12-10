
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.DeactivateKnowledgeSource;

public record DeactivateKnowledgeSourceCommand(Guid Id) : ICommand;


