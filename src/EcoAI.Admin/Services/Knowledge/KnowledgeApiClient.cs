
using System.Net.Http.Json;
using EcoAI.Admin.Constants;
using EcoAI.Admin.Contracts;
using EcoAI.Shared.Pagination;

namespace EcoAI.Admin.Services.Knowledge;

internal sealed class KnowledgeApiClient(HttpClient httpClient)
    : IKnowledgeApiClient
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
    public async Task<DocumentRegulatoryDataDto?> GetDocumentRegulatoryDataAsync(
    Guid documentId,
    CancellationToken cancellationToken = default)
    {
        var response = await httpClient.GetAsync(
            ApiEndpoints.Knowledge.DocumentRegulatoryData(documentId),
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync(cancellationToken);

        Console.WriteLine($"Regulatory data response: {json.Length} characters");

        var result = System.Text.Json.JsonSerializer.Deserialize<DocumentRegulatoryDataDto>(
            json,
            new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        Console.WriteLine(
            $"Regulatory standards count: {result?.RegulatoryStandards?.Count ?? -1}");

        return result;
    }

    public async Task<IReadOnlyList<KnowledgeSourceDto>> GetSourcesAsync(
        CancellationToken cancellationToken = default)
    {
        var result = await httpClient.GetFromJsonAsync<IReadOnlyList<KnowledgeSourceDto>>(
            ApiEndpoints.Knowledge.Sources,
            cancellationToken);

        return result ?? [];
    }

    public async Task CreateSourceAsync(
        string name,
        string baseUrl,
        int type,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync(
            ApiEndpoints.Knowledge.Sources,
            new
            {
                Name = name,
                BaseUrl = baseUrl,
                Type = type
            },
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }

    public async Task DeactivateSourceAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync(
            $"{ApiEndpoints.Knowledge.Sources}/{id}",
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }


    public async Task<int> ImportSourceAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsync(
            $"{ApiEndpoints.Knowledge.Sources}/{id}/import",
            null,
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(
                cancellationToken);

            throw new HttpRequestException(
                $"Помилка імпорту ({(int)response.StatusCode}): {errorContent}",
                null,
                response.StatusCode);
        }

        return await response.Content.ReadFromJsonAsync<int>(
            cancellationToken);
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
