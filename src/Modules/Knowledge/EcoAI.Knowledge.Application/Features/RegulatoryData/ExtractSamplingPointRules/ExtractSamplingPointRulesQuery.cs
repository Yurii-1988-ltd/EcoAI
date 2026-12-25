
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractSamplingPointRules;

/// <summary>
/// Represents a request to extract qualitative sampling point rules
/// from a regulatory document.
/// </summary>
public sealed record ExtractSamplingPointRulesQuery(Guid DocumentId)
    : IQuery<IReadOnlyCollection<ExtractedSamplingPointRule>>;

