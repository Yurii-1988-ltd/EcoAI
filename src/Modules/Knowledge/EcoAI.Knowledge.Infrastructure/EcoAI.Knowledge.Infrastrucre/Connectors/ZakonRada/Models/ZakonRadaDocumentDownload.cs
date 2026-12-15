
namespace EcoAI.Knowledge.Infrastrucre.Connectors.ZakonRada.Models;

internal sealed record ZakonRadaDocumentDownload(
    byte[] Content,
    string? ContentType,
    string FinalUrl);
