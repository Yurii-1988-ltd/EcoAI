using EcoAI.Agent.Application.Abstractions.Agents;
using EcoAI.Agent.Application.Abstractions.LLM;
using EcoAI.Domain;

namespace EcoAI.Agent.Infrastructure.Agents;

internal sealed class EcoAIAgent(ILLMService llmService) : IEcoAIAgent
{
    public async Task<Result<string>> ExecuteAsync(
        string userMessage,
        CancellationToken cancellationToken = default)
    {
        var response = await llmService.GenerateAsync(
            userMessage,
            cancellationToken);

        return Result<string>.Success(response);
    }
}