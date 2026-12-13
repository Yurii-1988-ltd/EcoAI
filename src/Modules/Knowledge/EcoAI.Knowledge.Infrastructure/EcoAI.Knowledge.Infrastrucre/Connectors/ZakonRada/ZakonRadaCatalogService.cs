
using EcoAI.Knowledge.Infrastrucre.Connectors.ZakonRada.Models;
using System.Runtime.CompilerServices;

namespace EcoAI.Knowledge.Infrastrucre.Connectors.ZakonRada;

internal sealed class ZakonRadaCatalogService(
    ZakonRadaCatalogClient client,
    ZakonRadaCatalogParser parser)
    : IZakonRadaCatalogService
{
    public async IAsyncEnumerable<ZakonRadaDocumentRecord> GetDocumentsAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var response = await client.DownloadAsync(cancellationToken);

        await using var stream = await response.Content.ReadAsStreamAsync(
            cancellationToken);

        await foreach (var record in parser.ParseAsync(
            stream, cancellationToken))
        {
            yield return record;
        }
    }
}
