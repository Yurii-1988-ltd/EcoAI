
using EcoAI.Knowledge.Application.Features.LegalRequirements;

namespace EcoAI.Knowledge.Application.Abstractions.Extraction;

/// <summary>
/// Extracts legal requirements from regulatory documents.
/// </summary>
public interface ILegalRequirementExtractor
{
    Task<IReadOnlyCollection<ExtractedLegalRequirement>> ExtractAsync(
        string documentContent,
        string sourceDocument,
        CancellationToken cancellationToken = default);
}
