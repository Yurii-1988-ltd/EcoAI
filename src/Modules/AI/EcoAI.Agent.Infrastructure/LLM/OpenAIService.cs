
using EcoAI.Agent.Application.Abstractions.LLM;
using OpenAI.Chat;

namespace EcoAI.Agent.Infrastructure.LLM;

internal sealed class OpenAIService(ChatClient client) : ILLMService
{
    public async Task<string> GenerateAsync(
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken = default)
    {
        var response = await client.CompleteChatAsync(
            [
                new SystemChatMessage(systemPrompt),
                new UserChatMessage(userPrompt)
            ],
            cancellationToken: cancellationToken);

        return response.Value.Content[0].Text;
    }
}
