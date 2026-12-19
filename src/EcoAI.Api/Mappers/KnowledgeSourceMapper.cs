using EcoAI.Api.Contracts;
using EcoAI.Knowledge.Contracts.DTOs.Source;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Shared.Pagination;

namespace EcoAI.Api.Mappers;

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
    public static KnowledgeDocumentDto ToDto(
        this KnowledgeDocument document)
    {
        return new KnowledgeDocumentDto(
            document.Id,
            document.Title,
            document.Source,
            document.ExternalDocumentId,
            document.Description,
            document.ExternalUrl,
            !string.IsNullOrWhiteSpace(document.Content),
            document.CreatedAtUtc);
    }
   

        public static PagedResult<KnowledgeDocumentDto> ToDto(
            this PagedResult<KnowledgeDocument> result)
        {
            return new PagedResult<KnowledgeDocumentDto>
            {
                Items = result.Items.Select(x => x.ToDto()).ToList(),
                Page = result.Page,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };
        }
}
