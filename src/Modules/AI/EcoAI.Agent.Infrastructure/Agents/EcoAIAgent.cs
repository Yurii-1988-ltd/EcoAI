using System.Text;
using EcoAI.Agent.Application.Abstractions.Agents;
using EcoAI.Agent.Application.Abstractions.Knowledge;
using EcoAI.Agent.Application.Abstractions.LLM;
using EcoAI.Agent.Application.Prompts;
using EcoAI.Domain;

namespace EcoAI.Agent.Infrastructure.Agents;

internal sealed class EcoAIAgent(
    ILLMService llmService,
    IKnowledgeSearchService knowledgeSearchService) : IEcoAIAgent
{
    public async Task<Result<string>> ExecuteAsync(
        string userMessage,
        CancellationToken cancellationToken = default)
    {
        var documents = await knowledgeSearchService.SearchAsync(
            userMessage,
            take: 10,
            cancellationToken);

        if (documents.Count == 0)
        {
            return Result<string>.Success(
                """
                У локальній базі знань не знайдено документів,
                релевантних до запиту.

                Це не означає, що відповідного нормативного акта
                не існує. Для підготовки достовірної відповіді
                необхідно отримати документ з офіційного джерела.
                """);
        }

        var context = BuildKnowledgeContext(documents);

        var prompt = $"""
            ЗАПИТ КОРИСТУВАЧА:
            {userMessage}

            МАТЕРІАЛИ БАЗИ ЗНАНЬ:
            {context}
            """;

        var response = await llmService.GenerateAsync(
            AgentSystemPrompt.Content,
            prompt,
            cancellationToken);

        return Result<string>.Success(response);
    }

    private static string BuildKnowledgeContext(
        IReadOnlyList<KnowledgeSearchResult> documents)
    {
        var builder = new StringBuilder();

        foreach (var document in documents)
        {
            builder.AppendLine($"Документ: {document.Title}");
            builder.AppendLine($"Джерело: {document.Source}");
            builder.AppendLine($"Посилання: {document.ExternalUrl ?? "відсутнє"}");
            builder.AppendLine();

            if (!string.IsNullOrWhiteSpace(document.Content))
                builder.AppendLine(document.Content);
            else
                builder.AppendLine(document.Description ?? "Текст документа відсутній.");

            builder.AppendLine();
            builder.AppendLine("----------------------------------------");
            builder.AppendLine();
        }

        return builder.ToString();
    }
}