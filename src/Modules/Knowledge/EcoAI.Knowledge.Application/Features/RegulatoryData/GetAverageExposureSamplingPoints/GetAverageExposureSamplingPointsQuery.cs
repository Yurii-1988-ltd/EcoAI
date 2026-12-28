
namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetAverageExposureSamplingPoints;

/// <summary>
/// Represents a paginated query for average exposure sampling point requirements.
/// </summary>
public sealed record GetAverageExposureSamplingPointsQuery(
    Guid DocumentId,
    int Page = 1,
    int PageSize = 20)
    : PagedQuery<AverageExposureSamplingPointRequirement>(Page, PageSize);