

using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

internal sealed class CriticalLevelSamplingPointRequirementRepository(KnowledgeDbContext context) : DocumentDataRepository<CriticalLevelSamplingPointRequirement>(context), ICriticalLevelSamplingPointRequirementRepository;

