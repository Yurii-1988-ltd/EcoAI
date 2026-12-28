namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetRegulatoryStandards;


/// <summary>
/// Handles retrieval of paginated regulatory standards.
/// </summary>
internal sealed class GetRegulatoryStandardsQueryHandler(
    IRegulatoryStandardRepository repository)
    : IQueryHandler<
        GetRegulatoryStandardsQuery,
        PagedResult<RegulatoryStandard>>
{
    /// <summary>
    /// Retrieves regulatory standards for the specified document.
    /// </summary>
    public async Task<Result<PagedResult<RegulatoryStandard>>> Handle(
        GetRegulatoryStandardsQuery request,
        CancellationToken cancellationToken)
    {
        if (request.DocumentId == Guid.Empty)
        {
            return Result.Failure<PagedResult<RegulatoryStandard>>(
                Error.EmptyGuid());
        }

        var pageRequest = new PageRequest(
            request.Page,
            request.PageSize);

        var result = await repository.GetPagedAsync(
            request.DocumentId,
            pageRequest,
            cancellationToken);

        return Result.Success(result);
    }
}
