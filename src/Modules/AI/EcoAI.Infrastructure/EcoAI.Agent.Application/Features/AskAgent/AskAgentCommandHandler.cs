

using EcoAI.Agent.Application.Abstractions.Agents;
using EcoAI.Domain;
using EcoAI.Shared.CQRS;

namespace EcoAI.Agent.Application.Features.AskAgent;

internal sealed class AskAgentCommandHandler(IEcoAIAgent ecoAIAgent) : ICommandHandler<AskAgentCommand, string>
{
    public async Task<Result<string>> Handle(AskAgentCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.UserMessage))
        {
            return Error.Validation(
                "Agent.EmptyMessage",
                "User message cannot be empty.");
        }

        return await ecoAIAgent.ExecuteAsync(
            request.UserMessage,
            cancellationToken);
    }
}


