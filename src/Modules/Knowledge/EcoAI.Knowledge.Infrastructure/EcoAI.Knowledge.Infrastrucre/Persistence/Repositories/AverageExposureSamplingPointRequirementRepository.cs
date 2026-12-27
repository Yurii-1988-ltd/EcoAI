

using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories
{
    internal sealed class AverageExposureSamplingPointRequirementRepository(KnowledgeDbContext context) : DocumentDataRepository<AverageExposureSamplingPointRequirement>(context),IAverageExposureSamplingPointRequirementRepository
    {
    }
}
