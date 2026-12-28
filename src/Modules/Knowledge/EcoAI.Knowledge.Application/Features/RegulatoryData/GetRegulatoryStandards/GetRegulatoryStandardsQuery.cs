
namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetRegulatoryStandards;

/// <summary>
/// Represents a query for retrieving paginated regulatory standards.
/// </summary>
public sealed record GetRegulatoryStandardsQuery(
    Guid DocumentId,
    int Page = 1,
    int PageSize = 20)
    : PagedQuery<RegulatoryStandard>(Page, PageSize);
