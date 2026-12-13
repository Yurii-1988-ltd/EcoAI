
using System.Runtime.CompilerServices;
using System.Text;

namespace EcoAI.Knowledge.Infrastrucre.Connectors.ZakonRada.Models;

internal sealed class ZakonRadaCatalogParser
{
    public async IAsyncEnumerable<ZakonRadaDocumentRecord> ParseAsync(Stream stream,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding = Encoding.GetEncoding(1251);

        using var reader = new StreamReader(stream,
            encoding,
            detectEncodingFromByteOrderMarks: true,
            bufferSize: 1024,
            leaveOpen: true);

        using var csv = new CsvHelper.CsvReader(reader, ZakonRadaCsvConfiguration.Create());
        csv.Context.RegisterClassMap<ZakonRadaCsvMap>();
        await foreach (var row in csv.GetRecordsAsync<ZakonRadaCsvRow>(cancellationToken))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (row.Dokid <= 0 || string.IsNullOrWhiteSpace(row.Nazva))
                continue;

            yield return new ZakonRadaDocumentRecord(
                row.Dokid,
                row.Nreg,
                row.Nazva);
        }

    }
}
