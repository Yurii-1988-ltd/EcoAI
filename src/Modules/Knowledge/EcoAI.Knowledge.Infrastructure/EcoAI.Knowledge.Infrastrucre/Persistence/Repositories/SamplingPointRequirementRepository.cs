using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

/// <summary>
/// Provides persistence operations for sampling point requirements.
/// </summary>
internal sealed class SamplingPointRequirementRepository(
    KnowledgeDbContext context)
    : DocumentDataRepository<SamplingPointRequirement>(context), ISamplingPointRequirementRepository;
