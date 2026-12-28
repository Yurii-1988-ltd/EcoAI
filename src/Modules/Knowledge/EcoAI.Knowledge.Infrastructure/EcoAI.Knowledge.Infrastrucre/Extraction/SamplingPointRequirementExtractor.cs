using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;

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