

using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

internal sealed class UltrafineParticleSamplingPointRequirementRepository(KnowledgeDbContext context)
    : DocumentDataRepository<UltrafineParticleSamplingPointRequirement>(context), IUltrafineParticleSamplingPointRequirementRepository;
