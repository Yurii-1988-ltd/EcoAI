
using EcoAI.Knowledge.Application.Abstractions.Extraction;
using EcoAI.Knowledge.Application.Features.LegalRequirements;

namespace EcoAI.Knowledge.Infrastrucre.Extraction.LegalRequirements;

/// <summary>
/// Extracts legal requirements from regulatory documents.
/// </summary>
internal sealed class LegalRequirementExtractor(
    UkrainianLegalRequirementParser parser)
    : ILegalRequirementExtractor
{
    public Task<IReadOnlyCollection<ExtractedLegalRequirement>> ExtractAsync(
        string documentContent,
        string sourceDocument,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var requirements = parser.Parse(
            documentContent,
            sourceDocument);

        return Task.FromResult(requirements);
    }
}
