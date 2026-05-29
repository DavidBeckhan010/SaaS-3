using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Domain.Events;

public sealed record UserCreatedEvent(
    Guid UserId,
    string Name,
    string Email,
    DateTime OccurredAt
) : IDomainEvent
{
    public UserCreatedEvent(Guid userId, string name, string email)
        : this(userId, name, email, DateTime.UtcNow) { }
}
