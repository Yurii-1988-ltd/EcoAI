
namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetAverageExposureSamplingPoints;

/// <summary>
/// Handles retrieval of paginated average exposure sampling point requirements.
/// </summary>
internal sealed class GetAverageExposureSamplingPointsQueryHandler(
    IAverageExposureSamplingPointRequirementRepository repository)
    : IQueryHandler<
        GetAverageExposureSamplingPointsQuery,
        PagedResult<AverageExposureSamplingPointRequirement>>
{
    /// <summary>
    /// Retrieves average exposure sampling point requirements for the specified document.
    /// </summary>
    public async Task<Result<PagedResult<AverageExposureSamplingPointRequirement>>> Handle(
        GetAverageExposureSamplingPointsQuery request,
        CancellationToken cancellationToken)
    {
        if (request.DocumentId == Guid.Empty)
        {
            return Result.Failure<PagedResult<AverageExposureSamplingPointRequirement>>(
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