

using EcoAI.Domain;

namespace EcoAI.Knowledge.Domain.Events;

public sealed record DocumentCreatedDomainEvent(
    Guid DocumentId,
    string Title) : IDomainEvent
{
    public Guid Id { get; } = Guid.NewGuid();

    public DateTime OccurredOnUtc { get; } = DateTime.UtcNow;
}
