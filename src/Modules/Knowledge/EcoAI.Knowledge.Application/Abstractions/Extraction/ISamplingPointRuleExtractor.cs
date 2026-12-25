
namespace EcoAI.Knowledge.Application.Abstractions.Extraction;


using EcoAI.Knowledge.Application.Features.RegulatoryData;

public interface ISamplingPointRuleExtractor
{
    /// <summary>
    /// Extracts qualitative sampling point rules from the document content.
    /// </summary>
    /// <param name="documentContent">Normalized text content of the regulatory document.</param>
    /// <param name="cancellationToken">Token used to cancel the extraction operation.</param>
    /// <returns>A collection of extracted sampling point rules.</returns>
    Task<IReadOnlyCollection<ExtractedSamplingPointRule>> ExtractAsync(
        string documentContent,
        CancellationToken cancellationToken = default);
}
