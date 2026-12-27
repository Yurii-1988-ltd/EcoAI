using EcoAI.Knowledge.Application.Features.RegulatoryData;

namespace EcoAI.Knowledge.Application.Abstractions.Extraction;

/// <summary>
/// Defines an extractor for Annex III, Section C sampling point requirements.
/// </summary>
public interface ISectionCSamplingPointsExtractor
{
    /// <summary>
    /// Extracts critical level and ozone sampling point requirements.
    /// </summary>
    Task<IReadOnlyCollection<ExtractedCriticalLevelSamplingPointRequirement>> ExtractAsync(
        string documentContent,
        CancellationToken cancellationToken = default);
}