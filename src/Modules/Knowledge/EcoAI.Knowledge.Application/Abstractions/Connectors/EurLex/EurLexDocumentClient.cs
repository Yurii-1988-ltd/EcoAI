

namespace EcoAI.Knowledge.Application.Abstractions.Connectors.EurLex;

internal sealed class EurLexDocumentClient(HttpClient httpClient)
    : IEurLexDocumentDownloader
{
    public async Task<DownloadedKnowledgeDocument> DownloadAsync(
        string url,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.GetAsync(
            url,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(
                cancellationToken);

            throw new HttpRequestException(
                $"EUR-Lex returned {(int)response.StatusCode} " +
                $"{response.StatusCode}. URL: {url}. " +
                $"Response: {errorContent[..Math.Min(errorContent.Length, 500)]}");
        }

        var content = await response.Content.ReadAsByteArrayAsync(
            cancellationToken);

        return new DownloadedKnowledgeDocument(
            content,
            response.Content.Headers.ContentType?.MediaType,
            response.RequestMessage?.RequestUri?.ToString() ?? url);
    }
}