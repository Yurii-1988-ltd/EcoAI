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
     $"{response.StatusCode}.{Environment.NewLine}" +
     $"Request method: {response.RequestMessage?.Method}.{Environment.NewLine}" +
     $"Request URL: {response.RequestMessage?.RequestUri}.{Environment.NewLine}" +
     $"Response URL: {response.RequestMessage?.RequestUri}.{Environment.NewLine}" +
     $"Content-Type: {response.Content.Headers.ContentType?.MediaType}.{Environment.NewLine}" +
   //  $"Allow: {string.Join(", ", response.Headers)}.{Environment.NewLine}" +
     $"Retry-After: {response.Headers.RetryAfter}.{Environment.NewLine}" +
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