using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.Sources.DeactivateKnowledgeSource;

public record DeactivateKnowledgeSourceCommand(Guid Id) : ICommand;


