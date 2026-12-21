using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.DownloadZakonRadaDocument;

public sealed record DownloadZakonRadaDocumentCommand(string Url, 
    string Source, 
    string ExternalDocumentId) : ICommand<string>;

