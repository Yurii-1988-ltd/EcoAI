using EcoAI.Knowledge.Application.Features.RegulatoryData;


namespace EcoAI.Knowledge.Application.Abstractions.Extraction;

/// <summary>
/// Defines an extractor for Annex III, Section D
/// ultrafine particle sampling point requirements.
/// </summary>
public interface IUltrafineParticleSamplingPointsExtractor
{
    Task<IReadOnlyCollection<ExtractedUltrafineParticleSamplingPointRequirement>> ExtractAsync(
        string documentContent,
        CancellationToken cancellationToken = default);
}
