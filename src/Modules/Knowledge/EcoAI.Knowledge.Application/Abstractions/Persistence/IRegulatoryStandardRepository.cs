using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Application.Abstractions.Persistence;

/// <summary>
/// Defines persistence operations for regulatory standards.
/// </summary>
public interface IRegulatoryStandardRepository : IDocumentDataRepository<RegulatoryStandard>;
