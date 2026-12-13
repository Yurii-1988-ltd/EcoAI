
namespace EcoAI.Knowledge.Infrastrucre.Connectors.ZakonRada;

internal sealed class ZakonRadaCatalogClient(HttpClient httpClient)
{
    private const string CatalogUrl =
        "https://data.rada.gov.ua/ogd/zak/laws/data/csv/doc.txt";

    public async Task<HttpResponseMessage> DownloadAsync(
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get, CatalogUrl);

        var response = await httpClient.SendAsync(
            request,
            HttpCompletionOption.ResponseHeadersRead,
            cancellationToken);

        try
        {
            response.EnsureSuccessStatusCode();
            return response;
        }
        catch
        {
            response.Dispose();
            throw;
        }
    }
}
