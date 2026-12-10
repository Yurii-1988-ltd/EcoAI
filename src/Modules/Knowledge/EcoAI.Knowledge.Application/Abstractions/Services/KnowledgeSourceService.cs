

using EcoAI.Domain;
using EcoAI.Knowledge.Application.Abstractions.Persistence;
using EcoAI.Knowledge.Domain.Entities;
using EcoAI.Knowledge.Domain.Enums;
using EcoAI.Knowledge.Domain.Errors;

namespace EcoAI.Knowledge.Application.Abstractions.Services;

public sealed class KnowledgeSourceService(IKnowledgeSourceRepository repository, IKnowledgeUnitOfWork unitOfWork) : IKnowledgeSourceService
{
    public async Task<Result<KnowledgeSource>> CreateAsync(string name, string baseUrl, KnowledgeSourceType type, CancellationToken cancellationToken = default)
    {
        var resullt = KnowledgeSource.Create(name, baseUrl, type);
        if (resullt.IsFailure)
        
            return resullt.Error;
        await repository.AddAsync(resullt.Value, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<KnowledgeSource>.Success(resullt.Value);

    }

    public async Task<Result> DeactivateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var source = await repository.GetByIdAsync(id, cancellationToken);

        if (source is null)
            return KnowledgeErrors.Sources.NotFound;

        source.Deactivate();

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(); ;
    }

    public async Task<IReadOnlyList<KnowledgeSource>> GetAllAsync(CancellationToken cancellationToken = default)
   => await repository.GetAllAsync(cancellationToken);

    public async Task<Result<KnowledgeSource>> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var knowledgeSource = await repository.GetByIdAsync(id, cancellationToken);
        if (knowledgeSource is null)
          return KnowledgeErrors.Sources.NotFound;
      
        return Result<KnowledgeSource>.Success(knowledgeSource);
    }

    public async Task<Result> UpdateAsync(Guid id, string name, string baseUrl, KnowledgeSourceType type, CancellationToken cancellationToken = default)
    {
        var source = await repository.GetByIdAsync(id, cancellationToken);

        if (source is null)
            return KnowledgeErrors.Sources.NotFound;

        var result = source.Update(name, baseUrl, type);

        if (result.IsFailure)
            return result;

        repository.Update(source);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
