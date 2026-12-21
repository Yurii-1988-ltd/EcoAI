
using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.CQRS;
using EcoAI.Shared.Pagination;
using MediatR;

namespace EcoAI.Knowledge.Application.Features.GetKnowledgeDocuments;

internal sealed class GetKnowledgeDocumentsQueryHandler(
    IKnowledgeDocumentRepository repository)
    : IQueryHandler<
        GetKnowledgeDocumentsQuery,
        PagedResult<KnowledgeDocument>>
{
    public async Task<Result<PagedResult<KnowledgeDocument>>> Handle(
        GetKnowledgeDocumentsQuery request,
        CancellationToken cancellationToken)
    {
        var pageRequest = new PageRequest(
            request.Page,
            request.PageSize);

        var pagedResult = await repository.GetPagedAsync(
            pageRequest,
            cancellationToken);

        return Result<PagedResult<KnowledgeDocument>>.Success(pagedResult);
    }
}