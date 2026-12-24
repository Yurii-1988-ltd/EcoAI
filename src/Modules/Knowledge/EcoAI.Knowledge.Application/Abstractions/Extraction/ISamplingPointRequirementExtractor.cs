

using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;

namespace EcoAI.Knowledge.Application.Abstractions.Extraction;

public interface ISamplingPointRequirementExtractor
{
    Task<IReadOnlyCollection<ExtractedSamplingPointRequirement>> ExtractAsync(
        string documentContent,
        CancellationToken cancellationToken = default);
}
