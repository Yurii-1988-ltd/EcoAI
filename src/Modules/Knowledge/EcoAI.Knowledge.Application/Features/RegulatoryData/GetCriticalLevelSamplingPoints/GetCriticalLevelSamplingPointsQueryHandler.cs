

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetCriticalLevelSamplingPoints;

/// <summary>
/// Handles retrieval of paginated critical level sampling point requirements.
/// </summary>
internal sealed class GetCriticalLevelSamplingPointsQueryHandler(
    ICriticalLevelSamplingPointRequirementRepository repository)
    : IQueryHandler<
        GetCriticalLevelSamplingPointsQuery,
        PagedResult<CriticalLevelSamplingPointRequirement>>
{
    /// <summary>
    /// Retrieves critical level sampling point requirements for the specified document.
    /// </summary>
    public async Task<Result<PagedResult<CriticalLevelSamplingPointRequirement>>> Handle(
        GetCriticalLevelSamplingPointsQuery request,
        CancellationToken cancellationToken)
    {
        if (request.DocumentId == Guid.Empty)
        {
            return Result.Failure<PagedResult<CriticalLevelSamplingPointRequirement>>(
                Error.EmptyGuid());
        }

        var pageRequest = new PageRequest(request.Page, request.PageSize);

        var result = await repository.GetPagedAsync(
            request.DocumentId,
            pageRequest,
            cancellationToken);

        return Result.Success(result);
    }
}