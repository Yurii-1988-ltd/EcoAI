

using EcoAI.Domain;

namespace EcoAI.Agent.Application.Abstractions.Agents;

public interface IEcoAIAgent
{
    Task<Result<string>> ExecuteAsync(
        string userMessage,
        CancellationToken cancellationToken = default);
}
