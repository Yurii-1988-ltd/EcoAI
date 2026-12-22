
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.Documents.DownloadKnowledgeDocument;

public sealed record DownloadKnowledgeDocumentCommand(Guid DocumentId) : ICommand;

