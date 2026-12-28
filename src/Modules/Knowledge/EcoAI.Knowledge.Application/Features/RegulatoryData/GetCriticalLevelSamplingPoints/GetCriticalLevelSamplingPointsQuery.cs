

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetCriticalLevelSamplingPoints;

/// <summary>
/// Represents a paginated query for critical level sampling point requirements.
/// </summary>
public sealed record GetCriticalLevelSamplingPointsQuery(
    Guid DocumentId,
    int Page = 1,
    int PageSize = 20)
    : PagedQuery<CriticalLevelSamplingPointRequirement>(Page, PageSize);