using EcoAI.Knowledge.Application.Abstractions.Extraction;
using EcoAI.Knowledge.Application.Features.RegulatoryData;
using EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;

namespace EcoAI.Knowledge.Infrastrucre.Extraction;

/// <summary>
/// Extracts average exposure sampling point requirements
/// using the EUR-Lex parser.
/// </summary>
internal sealed class AverageExposureSamplingPointsExtractor(
    EurLexAverageExposureSamplingPointsParser parser)
    : IAverageExposureSamplingPointsExtractor
{
    /// <summary>
    /// Extracts requirements from the supplied document content.
    /// </summary>
    public Task<IReadOnlyCollection<ExtractedAverageExposureSamplingPointRequirement>> ExtractAsync(
        string documentContent,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var requirements = parser.Parse(documentContent);

        return Task.FromResult(requirements);
    }
}