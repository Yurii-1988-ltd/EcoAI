

using EcoAI.Domain;
using EcoAI.Knowledge.Domain.Enums;

namespace EcoAI.Knowledge.Domain.Entities;

public sealed class KnowledgeSource: Entity
{
    public string Name { get; private set; } = string.Empty;

    public string BaseUrl { get; private set; } = string.Empty;

    public KnowledgeSourceType Type { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private KnowledgeSource()
    {
    }
}
