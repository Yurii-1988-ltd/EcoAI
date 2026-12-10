

using EcoAI.Knowledge.Domain.Enums;

namespace EcoAI.Knowledge.Contracts.DTOs.Source;

public sealed record KnowledgeSourceResponse(
    Guid Id,
    string Name,
    string BaseUrl,
    KnowledgeSourceType Type,
    bool IsActive,
    DateTime CreatedAtUtc);
