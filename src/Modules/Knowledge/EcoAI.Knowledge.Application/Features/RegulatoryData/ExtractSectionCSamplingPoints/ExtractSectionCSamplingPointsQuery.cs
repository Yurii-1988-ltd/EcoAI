using EcoAI.Shared.CQRS;


namespace EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractSectionCSamplingPoints;

/// <summary>
/// Represents a request to extract Annex III, Section C sampling point requirements.
/// </summary>
public sealed record ExtractSectionCSamplingPointsQuery(Guid DocumentId)
    : IQuery<IReadOnlyCollection<ExtractedCriticalLevelSamplingPointRequirement>>;