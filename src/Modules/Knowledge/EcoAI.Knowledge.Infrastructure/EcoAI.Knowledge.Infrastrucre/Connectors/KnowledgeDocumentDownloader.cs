

namespace EcoAI.Knowledge.Infrastrucre.Connectors.Http;

internal sealed class KnowledgeDocumentDownloader(HttpClient httpClient)
    : IKnowledgeDocumentDownloader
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

            var responseUrl = response.RequestMessage?.RequestUri?.ToString();

            throw new HttpRequestException(
                $"Document source returned {(int)response.StatusCode} " +
                $"{response.StatusCode}.{Environment.NewLine}" +
                $"Request URL: {url}.{Environment.NewLine}" +
                $"Response URL: {responseUrl}.{Environment.NewLine}" +
                $"Content-Type: {response.Content.Headers.ContentType?.MediaType}.{Environment.NewLine}" +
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