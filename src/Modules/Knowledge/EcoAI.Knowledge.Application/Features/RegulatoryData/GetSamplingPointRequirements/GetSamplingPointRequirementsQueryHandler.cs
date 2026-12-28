
namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetSamplingPointRequirements;

/// <summary>
/// Handles retrieval of paginated sampling point requirements.
/// </summary>
internal sealed class GetSamplingPointRequirementsQueryHandler(
    ISamplingPointRequirementRepository repository)
    : IQueryHandler<GetSamplingPointRequirementsQuery, PagedResult<SamplingPointRequirement>>
{
    /// <summary>
    /// Retrieves sampling point requirements for the specified document.
    /// </summary>
    public async Task<Result<PagedResult<SamplingPointRequirement>>> Handle(
        GetSamplingPointRequirementsQuery request,
        CancellationToken cancellationToken)
    {
        if (request.DocumentId == Guid.Empty)
        {
            return Result.Failure<PagedResult<SamplingPointRequirement>>(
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
