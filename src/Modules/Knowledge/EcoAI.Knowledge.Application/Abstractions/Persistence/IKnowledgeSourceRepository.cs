
using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Application.Abstractions.Persistence;

public interface IKnowledgeSourceRepository
{
    Task<KnowledgeSource?> GetByIdAsync(
       Guid id,
       CancellationToken cancellationToken = default);

    Task<IReadOnlyList<KnowledgeSource>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(
        KnowledgeSource source,
        CancellationToken cancellationToken = default);

    void Update(KnowledgeSource source);

    void Remove(KnowledgeSource source);
}
