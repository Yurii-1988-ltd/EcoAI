using EcoAI.Knowledge.Infrastrucre.Connectors.ZakonRada.Models;

namespace EcoAI.Knowledge.Infrastrucre.Connectors;

internal sealed class ZakonRadaDocumentClient(HttpClient httpClient) : IZakonRadaDocumentDownloader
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
                $"Zakon.Rada returned {(int)response.StatusCode} " +
                $"{response.StatusCode}. " +
                $"Content-Type: {response.Content.Headers.ContentType?.MediaType}. " +
                $"Retry-After: {response.Headers.RetryAfter}. " +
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