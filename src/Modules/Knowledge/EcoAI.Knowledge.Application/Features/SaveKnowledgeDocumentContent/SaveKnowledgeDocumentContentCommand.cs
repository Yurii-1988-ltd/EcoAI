
using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.SaveKnowledgeDocumentContent;

public record SaveKnowledgeDocumentContentCommand(string Source, string ExternalDocumentId, string Content) : ICommand;

