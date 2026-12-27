

namespace EcoAI.Knowledge.Application.Features.RegulatoryData
    .ExtractAverageExposureSamplingPoints;

/// <summary>
/// Requests extraction of average exposure sampling point requirements.
/// </summary>
public sealed record ExtractAverageExposureSamplingPointsQuery(Guid DocumentId)
    : IQuery<IReadOnlyCollection<ExtractedAverageExposureSamplingPointRequirement>>;