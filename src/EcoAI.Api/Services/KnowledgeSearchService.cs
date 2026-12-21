using EcoAI.Agent.Application.Abstractions.Knowledge;
using EcoAI.Knowledge.Application.Features.Documents.SearchDocuments;

namespace EcoAI.Api.Services;

internal sealed class KnowledgeSearchService(
    ISender sender) : IKnowledgeSearchService
{
    public async Task<IReadOnlyList<KnowledgeSearchResult>> SearchAsync(
        string searchText,
        int take = 10,
        CancellationToken cancellationToken = default)
    {
        var result = await sender.Send(
            new SearchKnowledgeDocumentsQuery(searchText, take),
            cancellationToken);

        if (result.IsFailure)
        {
            throw new InvalidOperationException(
                $"Knowledge search failed: {result.Error}");
        }

        return result.Value
            .Select(document => new KnowledgeSearchResult(
                document.Id,
                document.Title,
                document.Content,
                document.Description,
                document.Source,
                document.ExternalUrl))
            .ToList();
    }
}