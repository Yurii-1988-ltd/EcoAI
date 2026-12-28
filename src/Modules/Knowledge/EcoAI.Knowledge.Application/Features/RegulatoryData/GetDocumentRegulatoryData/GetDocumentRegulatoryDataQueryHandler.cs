using EcoAI.Knowledge.Application.DTOs;

namespace EcoAI.Knowledge.Application.Features.RegulatoryData.GetDocumentRegulatoryData;

/// <summary>
/// Handles retrieval of all regulatory data extracted from a knowledge document.
/// </summary>
internal sealed class GetDocumentRegulatoryDataQueryHandler(
    IRegulatoryStandardRepository regulatoryStandardRepository,
    ISamplingPointRequirementRepository samplingPointRequirementRepository,
    ISamplingPointRuleRepository samplingPointRuleRepository,
    IAverageExposureSamplingPointRequirementRepository averageExposureRepository,
    ICriticalLevelSamplingPointRequirementRepository criticalLevelRepository,
    IUltrafineParticleSamplingPointRequirementRepository ultrafineParticleRepository)
    : IQueryHandler<GetDocumentRegulatoryDataQuery, DocumentRegulatoryDataDto>
{
    public async Task<Result<DocumentRegulatoryDataDto>> Handle(
        GetDocumentRegulatoryDataQuery request,
        CancellationToken cancellationToken)
    {
        if (request.DocumentId == Guid.Empty)
        {
            return Result.Failure<DocumentRegulatoryDataDto>(
                Error.EmptyGuid());
        }

        var regulatoryStandards = await regulatoryStandardRepository
            .GetByDocumentIdAsync(request.DocumentId, cancellationToken);

        var samplingPointRequirements = await samplingPointRequirementRepository
            .GetByDocumentIdAsync(request.DocumentId, cancellationToken);

        var samplingPointRules = await samplingPointRuleRepository
            .GetByDocumentIdAsync(request.DocumentId, cancellationToken);

        var averageExposureRequirements = await averageExposureRepository
            .GetByDocumentIdAsync(request.DocumentId, cancellationToken);

        var criticalLevelRequirements = await criticalLevelRepository
            .GetByDocumentIdAsync(request.DocumentId, cancellationToken);

        var ultrafineParticleRequirements = await ultrafineParticleRepository
            .GetByDocumentIdAsync(request.DocumentId, cancellationToken);

        var dto = new DocumentRegulatoryDataDto(
            request.DocumentId,
            regulatoryStandards.ToDto(),
            samplingPointRequirements.ToDto(),
            samplingPointRules.ToDto(),
            averageExposureRequirements.ToDto(),
            criticalLevelRequirements.ToDto(),
            ultrafineParticleRequirements.ToDto());

        return Result.Success(dto);
    }
}