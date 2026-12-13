

using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Application.Abstractions.Persistence;

internal sealed class KnowledgeUnitOfWork(
    KnowledgeDbContext context) : IKnowledgeUnitOfWork
{
    public async Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {


        return await context.SaveChangesAsync(cancellationToken);
    }
}
