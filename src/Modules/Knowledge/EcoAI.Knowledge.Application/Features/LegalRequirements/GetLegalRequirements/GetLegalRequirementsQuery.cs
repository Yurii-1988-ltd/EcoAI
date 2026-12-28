

namespace EcoAI.Knowledge.Application.Features.LegalRequirements.GetLegalRequirements;


/// <summary>
/// Represents a request to retrieve paginated legal requirements for a document.
/// </summary>
public sealed record GetLegalRequirementsQuery(
    Guid DocumentId,
    int Page = 1,
    int PageSize = 20)
    : IQuery<PagedResult<LegalRequirementDto>>;
