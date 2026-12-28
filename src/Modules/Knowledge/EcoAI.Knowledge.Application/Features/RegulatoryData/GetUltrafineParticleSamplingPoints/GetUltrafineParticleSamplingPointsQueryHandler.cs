

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetUltrafineParticleSamplingPoints;

/// <summary>
/// Handles retrieval of paged ultrafine particle sampling point requirements.
/// </summary>
internal sealed class GetUltrafineParticleSamplingPointsQueryHandler(
    IUltrafineParticleSamplingPointRequirementRepository repository)
    : IQueryHandler<GetUltrafineParticleSamplingPointsQuery,
        PagedResult<UltrafineParticleSamplingPointRequirement>>
{
    public async Task<Result<PagedResult<UltrafineParticleSamplingPointRequirement>>> Handle(
        GetUltrafineParticleSamplingPointsQuery request,
        CancellationToken cancellationToken)
    {
        if (request.DocumentId == Guid.Empty)
            return Result.Failure<PagedResult<UltrafineParticleSamplingPointRequirement>>(
                Error.EmptyGuid());

        var pageRequest = new PageRequest(request.Page, request.PageSize);

        var result = await repository.GetPagedAsync(
            request.DocumentId,
            pageRequest,
            cancellationToken);

        return Result.Success(result);
    }
}