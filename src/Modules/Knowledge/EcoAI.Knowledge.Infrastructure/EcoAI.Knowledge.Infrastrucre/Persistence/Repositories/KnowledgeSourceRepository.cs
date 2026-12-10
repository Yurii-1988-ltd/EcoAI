using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Knowledge.Infrastrucre.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EcoAI.Knowledge.Infrastructure.Persistence.Repositories;

internal sealed class KnowledgeSourceRepository(KnowledgeDbContext context)
    : IKnowledgeSourceRepository
{
    public async Task AddAsync(
        KnowledgeSource source,
        CancellationToken cancellationToken = default)
    {
        await context.Sources.AddAsync(source, cancellationToken);
    }

    public async Task<IReadOnlyList<KnowledgeSource>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await context.Sources
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<KnowledgeSource?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await context.Sources
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public void Update(KnowledgeSource source)
    {
        context.Sources.Update(source);
    }

    public void Remove(KnowledgeSource source)
    {
        context.Sources.Remove(source);
    }
}