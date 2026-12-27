using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Application.Abstractions.Persistence;

/// <summary>
/// Defines persistence operations for sampling point rules.
/// </summary>
public interface ISamplingPointRuleRepository : IDocumentDataRepository<SamplingPointRule>;
