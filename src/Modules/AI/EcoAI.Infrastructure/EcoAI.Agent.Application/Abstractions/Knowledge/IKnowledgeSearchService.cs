

namespace EcoAI.Agent.Application.Abstractions.Knowledge;

public interface IKnowledgeSearchService
{
    Task<IReadOnlyList<KnowledgeSearchResult>> SearchAsync(
        string searchText,
        int take = 10,
        CancellationToken cancellationToken = default);
}
public sealed record KnowledgeSearchResult(
    Guid Id,
    string Title,
    string? Content,
    string? Description,
    string Source,
    string? ExternalUrl);
