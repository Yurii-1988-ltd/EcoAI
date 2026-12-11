using EcoAI.Knowledge.Infrastrucre.Connectors.ZakonRada.Models;


namespace EcoAI.Knowledge.Infrastrucre.Connectors.ZakonRada;

internal sealed class ZakonRadaCatalogService(
 ZakonRadaCatalogClient client,
 ZakonRadaCatalogParser parser)
{
    public async IAsyncEnumerable<ZakonRadaDocumentRecord> GetDocumentsAsync(
        [System.Runtime.CompilerServices.EnumeratorCancellation]
    CancellationToken cancellationToken = default)
    {
        await using var stream = await client.DownloadAsync(cancellationToken);

        await foreach (var document in parser.ParseAsync(stream, cancellationToken))
        {
            yield return document;
        }
    }
}
