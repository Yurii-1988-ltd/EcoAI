

using EcoAI.Shared.CQRS;

namespace EcoAI.Knowledge.Application.Features.Sources.ImportKnowledgeSource;

public sealed record ImportKnowledgeSourceCommand(
    Guid SourceId) : ICommand<int>;
