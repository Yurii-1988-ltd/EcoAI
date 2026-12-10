

using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

internal sealed class KnowledgeDocumentRepository(
    KnowledgeDbContext context)
    : IKnowledgeDocumentRepository 
{
    public async Task<KnowledgeDocument?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await context.Documents
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task AddAsync(
        KnowledgeDocument document,
        CancellationToken cancellationToken = default)
    {
        await context.Documents.AddAsync(document, cancellationToken);
    }

    public void Update(KnowledgeDocument document)
    {
        context.Documents.Update(document);
    }

    public void Remove(KnowledgeDocument document)
    {
        context.Documents.Remove(document);
    }
}
