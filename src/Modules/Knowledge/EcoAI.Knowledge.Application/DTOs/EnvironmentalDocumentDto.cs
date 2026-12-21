using EcoAI.Knowledge.Domain.Services.Classification;

namespace EcoAI.Knowledge.Application.Features.GetEnvironmentalDocuments;

public sealed record EnvironmentalDocumentDto(
    Guid Id,
    string Title,
    bool IsEnvironmental,
    IReadOnlyCollection<EnvironmentalCategory> Categories,
    IReadOnlyCollection<string> MatchedKeywords);