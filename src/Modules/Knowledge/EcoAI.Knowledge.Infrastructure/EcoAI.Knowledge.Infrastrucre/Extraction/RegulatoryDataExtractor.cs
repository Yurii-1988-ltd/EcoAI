
using EcoAI.Knowledge.Application.Abstractions.Extraction;
using EcoAI.Knowledge.Application.Features.RegulatoryData;
using EcoAI.Knowledge.Application.Features.RegulatoryData.ExtractRegulatoryData;
using EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;
using EcoAI.Knowledge.Infrastructure.Extraction.Parsers;

namespace EcoAI.Knowledge.Infrastrucre.Extraction;

internal sealed class RegulatoryDataExtractor(
    EurLexAirQualityParser eurLexAirQualityParser,
    EurLexOzoneParser eurLexOzoneParser,
    EurLexCriticalLevelsParser eurLexCriticalLevelsParser,
    EurLexThresholdsParser eurLexThresholdsParser,
    EurLexExposureParser eurLexExposureParser,
    EurLexAssessmentThresholdsParser eurLexAssessmentThresholdsParser,
    EurLexSamplingPointsParser eurLexSamplingPointsParser)
    : IRegulatoryDataExtractor
{
    public Task<IReadOnlyCollection<ExtractedRegulatoryStandard>> ExtractAsync(
        string documentContent,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var results = new List<ExtractedRegulatoryStandard>();

        results.AddRange(eurLexAirQualityParser.Parse(documentContent));
        results.AddRange(eurLexOzoneParser.Parse(documentContent));
        results.AddRange(eurLexCriticalLevelsParser.Parse(documentContent));
        results.AddRange(eurLexThresholdsParser.Parse(documentContent));
        results.AddRange(eurLexExposureParser.Parse(documentContent));
        results.AddRange(eurLexAssessmentThresholdsParser.Parse(documentContent));

        return Task.FromResult<IReadOnlyCollection<ExtractedRegulatoryStandard>>(
            results);
    }

    public IReadOnlyCollection<ExtractedSamplingPointRequirement> ExtractSamplingPoints(
        string documentContent,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return eurLexSamplingPointsParser.Parse(documentContent);
    }
}
