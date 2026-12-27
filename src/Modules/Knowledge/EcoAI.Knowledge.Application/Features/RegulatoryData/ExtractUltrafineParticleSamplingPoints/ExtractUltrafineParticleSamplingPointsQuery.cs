

using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractUltrafineParticleSamplingPoints;
/// <summary>
/// Represents a request to extract Annex III, Section D
/// ultrafine particle sampling point requirements.
/// </summary>
public sealed record ExtractUltrafineParticleSamplingPointsQuery(Guid DocumentId)
    : IQuery<IReadOnlyCollection<ExtractedUltrafineParticleSamplingPointRequirement>>;
