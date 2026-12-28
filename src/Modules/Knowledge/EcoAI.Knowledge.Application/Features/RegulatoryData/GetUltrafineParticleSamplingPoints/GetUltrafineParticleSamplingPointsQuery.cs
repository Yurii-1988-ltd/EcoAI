namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetUltrafineParticleSamplingPoints;

/// <summary>
/// Represents a paged query for ultrafine particle sampling point requirements.
/// </summary>
public sealed record GetUltrafineParticleSamplingPointsQuery(
    Guid DocumentId,
    int Page = 1,
    int PageSize = 20)
    : PagedQuery<UltrafineParticleSamplingPointRequirement>(Page, PageSize);