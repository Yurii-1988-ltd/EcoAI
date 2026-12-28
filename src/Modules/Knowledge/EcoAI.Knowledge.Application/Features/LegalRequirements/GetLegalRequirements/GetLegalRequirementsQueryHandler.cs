

namespace EcoAI.Knowledge.Application.Features.LegalRequirements.GetLegalRequirements;

/// <summary>
/// Handles retrieval of paginated legal requirements for a document.
/// </summary>
internal sealed class GetLegalRequirementsQueryHandler(
    ILegalRequirementRepository legalRequirementRepository)
    : IQueryHandler<
        GetLegalRequirementsQuery,
        PagedResult<LegalRequirementDto>>
{
    public async Task<Result<PagedResult<LegalRequirementDto>>> Handle(
        GetLegalRequirementsQuery request,
        CancellationToken cancellationToken)
    {
        var pageRequest = new PageRequest(
            request.Page,
            request.PageSize);

        var requirements = await legalRequirementRepository.GetPagedAsync(
            request.DocumentId,
            pageRequest,
            cancellationToken);

        var items = requirements.Items
      .Select(x => x.ToDto())
      .ToList();

        var response = new PagedResult<LegalRequirementDto>
        {
            Items = items,
            TotalCount = requirements.TotalCount,
            Page = requirements.Page,
            PageSize = requirements.PageSize
        };

        return Result.Success(response);
    }
}
