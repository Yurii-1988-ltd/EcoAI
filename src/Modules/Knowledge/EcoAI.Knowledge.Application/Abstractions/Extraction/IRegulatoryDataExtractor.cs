

using EcoAI.Knowledge.Application.Features.RegulatoryData;

namespace EcoAI.Knowledge.Application.Abstractions.Extraction;

public interface IRegulatoryDataExtractor
{
    Task<IReadOnlyCollection<ExtractedRegulatoryStandard>> ExtractAsync(
        string documentContent,
        CancellationToken cancellationToken = default);
}