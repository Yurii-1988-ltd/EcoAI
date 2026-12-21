
using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.Documents.SearchDocuments;

internal sealed class SearchKnowledgeDocumentsQueryHandler(IKnowledgeDocumentRepository repository) : IQueryHandler<SearchKnowledgeDocumentsQuery, IReadOnlyList<KnowledgeDocument>>
{
    public async Task<Result<IReadOnlyList<KnowledgeDocument>>> Handle(SearchKnowledgeDocumentsQuery request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.SearchText))
        {
            return Error.Validation(
                "Knowledge.EmptySearchText",
                "Search text cannot be empty.");
        }

        var documents = await repository.SearchAsync(
            request.SearchText,
            request.Take,
            cancellationToken);

        return Result<IReadOnlyList<KnowledgeDocument>>.Success(documents);
    }
}
