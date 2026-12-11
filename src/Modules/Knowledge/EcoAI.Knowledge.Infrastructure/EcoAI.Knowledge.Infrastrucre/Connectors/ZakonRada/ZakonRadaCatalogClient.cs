

namespace EcoAI.Knowledge.Infrastrucre.Connectors.ZakonRada;

internal sealed class ZakonRadaCatalogClient(HttpClient httpClient)
{
    private const string CatalogUrl =
        "https://data.rada.gov.ua/ogd/zak/laws/data/csv/doc.txt";

    public async Task<Stream> DownloadAsync(
        CancellationToken cancellationToken = default)
    {
        return await httpClient.GetStreamAsync(
            CatalogUrl,
            cancellationToken);
    }
}