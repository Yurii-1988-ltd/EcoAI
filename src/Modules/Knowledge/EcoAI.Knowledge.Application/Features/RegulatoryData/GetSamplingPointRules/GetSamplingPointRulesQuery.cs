
namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetSamplingPointRules;

/// <summary>
/// Represents a query for retrieving paginated sampling point rules.
/// </summary>
public sealed record GetSamplingPointRulesQuery(
    Guid DocumentId,
    int Page = 1,
    int PageSize = 20)
    : PagedQuery<SamplingPointRule>(Page, PageSize);