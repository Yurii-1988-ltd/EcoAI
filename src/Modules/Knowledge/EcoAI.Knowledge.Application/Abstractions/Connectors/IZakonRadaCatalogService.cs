

namespace EcoAI.Knowledge.Application.Abstractions.Connectors;


public interface IZakonRadaCatalogService
{
    IAsyncEnumerable<ZakonRadaDocumentRecord> GetDocumentsAsync(
        CancellationToken cancellationToken = default);
}

public sealed record ZakonRadaDocumentRecord(
    int DocumentId,
    string RegistrationNumber,
    string Title);
