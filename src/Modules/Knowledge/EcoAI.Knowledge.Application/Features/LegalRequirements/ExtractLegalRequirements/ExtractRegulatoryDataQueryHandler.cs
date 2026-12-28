

namespace EcoAI.Knowledge.Application.Features.LegalRequirements.ExtractLegalRequirements;

/// <summary>
/// Handles extraction and persistence of legal requirements.
/// </summary>
internal sealed class ExtractLegalRequirementsQueryHandler(
    IKnowledgeDocumentRepository documentRepository,
    ILegalRequirementExtractor legalRequirementExtractor,
    ILegalRequirementRepository legalRequirementRepository,
    IKnowledgeUnitOfWork unitOfWork)
    : IQueryHandler<
        ExtractLegalRequirementsQuery,
        IReadOnlyCollection<ExtractedLegalRequirement>>
{
    public async Task<Result<IReadOnlyCollection<ExtractedLegalRequirement>>> Handle(
        ExtractLegalRequirementsQuery request,
        CancellationToken cancellationToken)
    {
        var document = await documentRepository.GetByIdAsync(
            request.DocumentId,
            cancellationToken);

        if (document is null)
        {
            return Result.Failure<IReadOnlyCollection<ExtractedLegalRequirement>>(
                KnowledgeErrors.Documents.NotFound);
        }

        if (string.IsNullOrWhiteSpace(document.Content))
        {
            return Result.Failure<IReadOnlyCollection<ExtractedLegalRequirement>>(
                KnowledgeErrors.Documents.EmptyDocumentContent);
        }

        var requirements = await legalRequirementExtractor.ExtractAsync(
                         document.Content,
                         document.Title,
                         cancellationToken);

        var entities = LegalRequirementMapper.Map(
            requirements,
            document.Id,
            DateTime.UtcNow);

        if (entities.IsFailure)
        {
            return Result.Failure<IReadOnlyCollection<ExtractedLegalRequirement>>(
                entities.Error);
        }

        await legalRequirementRepository.DeleteByDocumentIdAsync(
            document.Id,
            cancellationToken);

        legalRequirementRepository.AddRange(entities.Value);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(requirements);
    }
}