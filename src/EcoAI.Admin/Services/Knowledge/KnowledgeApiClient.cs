using EcoAI.Admin.Constants;
using EcoAI.Admin.Contracts;
using EcoAI.Shared.Pagination;

namespace EcoAI.Admin.Services.Knowledge;

internal sealed class KnowledgeApiClient(HttpClient httpClient) : IKnowledgeApiClient
{
    public async Task<PagedResult<KnowledgeDocumentDto>> GetDocumentsAsync(
    int page = 1,
    int pageSize = 20,
    CancellationToken cancellationToken = default)
    {
        var url = $"{ApiEndpoints.Knowledge.Documents}?page={page}&pageSize={pageSize}";

        var result = await httpClient.GetFromJsonAsync<PagedResult<KnowledgeDocumentDto>>(
            url,
            cancellationToken);

        return result ?? new PagedResult<KnowledgeDocumentDto>();
    }

    public async Task<IReadOnlyList<KnowledgeSourceDto>> GetSourcesAsync(CancellationToken cancellationToken = default)
    {
        var url = $"{ApiEndpoints.Knowledge.Sources}";

        var result = await httpClient.GetFromJsonAsync<IReadOnlyList<KnowledgeSourceDto>>(
            url,
            cancellationToken);

        return result ?? [];
    }

    public async Task<bool> IsApiAvailableAsync(
    CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await httpClient.GetAsync(
                ApiEndpoints.Health,
                cancellationToken);

            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }
}
