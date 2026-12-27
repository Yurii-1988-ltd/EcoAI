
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