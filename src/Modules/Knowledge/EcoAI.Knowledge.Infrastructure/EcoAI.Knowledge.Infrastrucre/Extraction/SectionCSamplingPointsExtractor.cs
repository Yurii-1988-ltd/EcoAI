using EcoAI.Knowledge.Application.Features.RegulatoryData;

namespace EcoAI.Knowledge.Infrastrucre.Extraction;

/// <summary>
/// Extracts Annex III, Section C sampling point requirements
/// using the EUR-Lex parser.
/// </summary>
internal sealed class SectionCSamplingPointsExtractor(
    EurLexSectionCSamplingPointsParser parser)
    : ISectionCSamplingPointsExtractor
{
    /// <summary>
    /// Extracts requirements from the supplied document content.
    /// </summary>
    public Task<IReadOnlyCollection<ExtractedCriticalLevelSamplingPointRequirement>> ExtractAsync(
        string documentContent,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var requirements = parser.Parse(documentContent);

        return Task.FromResult(requirements);
    }
}
