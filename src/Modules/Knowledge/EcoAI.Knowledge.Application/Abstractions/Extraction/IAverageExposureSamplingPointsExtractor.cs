using EcoAI.Knowledge.Application.Features.RegulatoryData;

namespace EcoAI.Knowledge.Application.Abstractions.Extraction;

/// <summary>
/// Defines an extractor for average exposure sampling point requirements.
/// </summary>
public interface IAverageExposureSamplingPointsExtractor
{
    /// <summary>
    /// Extracts average exposure sampling point requirements
    /// from regulatory document content.
    /// </summary>
    Task<IReadOnlyCollection<ExtractedAverageExposureSamplingPointRequirement>> ExtractAsync(
        string documentContent,
        CancellationToken cancellationToken = default);
}