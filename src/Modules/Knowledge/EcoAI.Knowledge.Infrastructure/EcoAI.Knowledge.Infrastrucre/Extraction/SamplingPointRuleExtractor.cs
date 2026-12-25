
using EcoAI.Knowledge.Application.Abstractions.Extraction;
using EcoAI.Knowledge.Application.Features.RegulatoryData;
using EcoAI.Knowledge.Infrastrucre.Extraction.Parsers;

namespace EcoAI.Knowledge.Infrastrucre.Extraction;

/// <summary>
/// Extracts qualitative sampling point rules using the EUR-Lex parser.
/// </summary>
internal sealed class SamplingPointRuleExtractor(
    EurLexSamplingPointRulesParser samplingPointRulesParser)
    : ISamplingPointRuleExtractor
{
    /// <summary>
    /// Extracts sampling point rules from the supplied document content.
    /// </summary>
    public Task<IReadOnlyCollection<ExtractedSamplingPointRule>> ExtractAsync(
        string documentContent,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var rules = samplingPointRulesParser.Parse(documentContent);

        return Task.FromResult(rules);
    }
}
