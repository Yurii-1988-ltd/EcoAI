

using EcoAI.Domain;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Knowledge.Domain.Enums;

namespace EcoAI.Knowledge.Application.Abstractions.Services;

public interface IKnowledgeSourceService
{
    Task<Result<KnowledgeSource>> CreateAsync(
        string name,
        string baseUrl,
        KnowledgeSourceType type,
        CancellationToken cancellationToken = default);

    Task<Result<KnowledgeSource>> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KnowledgeSource>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Result> UpdateAsync(
        Guid id,
        string name,
        string baseUrl,
        KnowledgeSourceType type,
        CancellationToken cancellationToken = default);
    Task<Result> DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default);
}
