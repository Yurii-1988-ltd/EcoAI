

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetSamplingPointRequirements;

/// <summary>
/// Represents a paginated query for sampling point requirements.
/// </summary>
public sealed record GetSamplingPointRequirementsQuery(
    Guid DocumentId,
    int Page = 1,
    int PageSize = 20)
    : PagedQuery<SamplingPointRequirement>(Page, PageSize);
