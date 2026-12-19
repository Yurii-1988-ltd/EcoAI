namespace EcoAI.Admin.Contracts;

public sealed record KnowledgeSourceDto(
    Guid Id,
    string Name,
    string BaseUrl,
    int Type,
    bool IsActive,
    DateTime CreatedAtUtc);
