

using EcoAI.Knowledge.Contracts.DTOs.Source;
using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Application.Mapping;

public static class KnowledgeSourceMapper
{
    public static KnowledgeSourceResponse ToResponse(
        this KnowledgeSource source)
    {
        return new KnowledgeSourceResponse(
            source.Id,
            source.Name,
            source.BaseUrl,
            source.Type,
            source.IsActive,
            source.CreatedAtUtc);
    }
}


