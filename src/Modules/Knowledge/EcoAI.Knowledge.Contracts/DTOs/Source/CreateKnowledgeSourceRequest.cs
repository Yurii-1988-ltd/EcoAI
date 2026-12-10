using EcoAI.Knowledge.Domain.Enums;

namespace EcoAI.Knowledge.Contracts.DTOs.Source;

public sealed record CreateKnowledgeSourceRequest(
    string Name,
    string BaseUrl,
    KnowledgeSourceType Type);
