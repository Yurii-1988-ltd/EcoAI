

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetSamplingPointRules;

internal sealed class GetSamplingPointRulesQueryHandler(
    ISamplingPointRuleRepository repository)
    : IQueryHandler<
        GetSamplingPointRulesQuery,
        PagedResult<SamplingPointRule>>
{
    /// <summary>
    /// Retrieves sampling point rules for the specified document.
    /// </summary>
    public async Task<Result<PagedResult<SamplingPointRule>>> Handle(
        GetSamplingPointRulesQuery request,
        CancellationToken cancellationToken)
    {
        if (request.DocumentId == Guid.Empty)
        {
            return Result.Failure<PagedResult<SamplingPointRule>>(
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