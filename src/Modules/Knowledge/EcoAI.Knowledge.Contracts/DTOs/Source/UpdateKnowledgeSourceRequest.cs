using EcoAI.Knowledge.Domain.Enums;


namespace EcoAI.Knowledge.Contracts.DTOs.Source;

public sealed record UpdateKnowledgeSourceRequest(
 string Name,
 string BaseUrl,
 KnowledgeSourceType Type);
