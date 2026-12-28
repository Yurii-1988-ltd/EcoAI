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
        this KnowledgeDocument document,
        IReadOnlyCollection<KnowledgeSource> sources)
    {
        var sourceUrl = document.Source.TrimEnd('/');

        var source = sources
            .OrderByDescending(x => x.BaseUrl.Length)
            .FirstOrDefault(x =>
            {
                var baseUrl = x.BaseUrl.TrimEnd('/');

                return sourceUrl.Equals(
                           baseUrl,
                           StringComparison.OrdinalIgnoreCase)
                       || sourceUrl.StartsWith(
                           baseUrl + "/",
                           StringComparison.OrdinalIgnoreCase);
            });

        return document.ToDto() with
        {
            Source = source?.Name ?? document.Source
        };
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
        this PagedResult<KnowledgeDocument> result,
        IReadOnlyCollection<KnowledgeSource> sources)
    {
        return new PagedResult<KnowledgeDocumentDto>
        {
            Items = result.Items
                .Select(x => x.ToDto(sources))
                .ToList(),
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };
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