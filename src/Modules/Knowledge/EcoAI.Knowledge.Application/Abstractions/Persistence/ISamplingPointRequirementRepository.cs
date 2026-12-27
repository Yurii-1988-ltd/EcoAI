using EcoAI.Knowledge.Domain.Entities;

namespace EcoAI.Knowledge.Application.Abstractions.Persistence;

/// <summary>
/// Defines persistence operations for sampling point requirements.
/// </summary>
public interface ISamplingPointRequirementRepository : IDocumentDataRepository<SamplingPointRequirement>;
