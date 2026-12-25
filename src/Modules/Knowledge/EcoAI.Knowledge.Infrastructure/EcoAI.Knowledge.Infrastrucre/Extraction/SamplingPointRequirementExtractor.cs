using EcoAI.Knowledge.Application.Abstractions.Extraction;
using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;
using EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;
using EcoAI.Knowledge.Infrastructure.Extraction.Parsers;

namespace EcoAI.Knowledge.Infrastrucre.Extraction;

internal sealed class SamplingPointRequirementExtractor(
    EurLexSamplingPointsParser samplingPointsParser)
    : ISamplingPointRequirementExtractor
{
    public Task<IReadOnlyCollection<ExtractedSamplingPointRequirement>> ExtractAsync(
        string documentContent,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var results = samplingPointsParser.Parse(documentContent);

        return Task.FromResult<
            IReadOnlyCollection<ExtractedSamplingPointRequirement>>(results);
    }
}