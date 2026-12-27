using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

/// <summary>
/// Provides persistence operations for sampling point rules.
/// </summary>
internal sealed class SamplingPointRuleRepository(
    KnowledgeDbContext context)
    : DocumentDataRepository<SamplingPointRule>(context), ISamplingPointRuleRepository;
