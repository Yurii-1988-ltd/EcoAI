using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Infrastrucre.Persistence.Repositories;

/// <summary>
/// Provides persistence operations for regulatory standards.
/// </summary>
internal sealed class RegulatoryStandardRepository(
    KnowledgeDbContext context)
    : DocumentDataRepository<RegulatoryStandard>(context),
      IRegulatoryStandardRepository;