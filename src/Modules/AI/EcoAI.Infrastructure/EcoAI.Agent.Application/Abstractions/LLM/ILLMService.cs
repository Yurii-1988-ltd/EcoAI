

namespace EcoAI.Agent.Application.Abstractions.LLM;

public interface ILLMService
{
    Task<string> GenerateAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default);
}
