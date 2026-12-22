
using EcoAI.Knowledge.Application.Abstractions.Connectors;
using System.Net.Http.Headers;

namespace EcoAI.Knowledge.Infrastrucre.Connectors.Http;

internal sealed class KnowledgeDocumentDownloader(HttpClient httpClient)
    : IKnowledgeDocumentDownloader
{
    public async Task<DownloadedKnowledgeDocument> DownloadAsync(
        string url,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, url);

        request.Headers.Accept.Clear();
        request.Headers.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/xhtml+xml"));

        request.Headers.AcceptLanguage.Clear();
        request.Headers.AcceptLanguage.ParseAdd("eng");

        using var response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        var finalUrl =
            response.RequestMessage?.RequestUri?.ToString() ?? url;

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(
                cancellationToken);

            throw new HttpRequestException(
                $"Document source returned {(int)response.StatusCode} " +
                $"{response.StatusCode}.{Environment.NewLine}" +
                $"Request URL: {url}.{Environment.NewLine}" +
                $"Response URL: {finalUrl}.{Environment.NewLine}" +
                $"Response: {errorContent[..Math.Min(errorContent.Length, 500)]}");
        }

        var content = await response.Content.ReadAsByteArrayAsync(
            cancellationToken);

        if (content.Length == 0)
        {
            throw new HttpRequestException(
                $"Document source returned an empty response.{Environment.NewLine}" +
                $"Status: {(int)response.StatusCode} {response.StatusCode}.{Environment.NewLine}" +
                $"Request URL: {url}.{Environment.NewLine}" +
                $"Final URL: {finalUrl}.{Environment.NewLine}" +
                $"Response headers: {response.Headers}{Environment.NewLine}" +
                $"Content headers: {response.Content.Headers}");
        }

        return new DownloadedKnowledgeDocument(
            content,
            response.Content.Headers.ContentType?.MediaType,
            finalUrl);
    }
}
